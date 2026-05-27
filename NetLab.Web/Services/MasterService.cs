using Microsoft.EntityFrameworkCore;
using NetLab.Data;
using NetLab.Web.Data;

namespace NetLab.Web.Services;

public class MasterService(AppDbContext context, ILogger<MasterService> logger)
{
    private readonly AppDbContext _context = context;
    private readonly ILogger<MasterService> _logger = logger;

    public async Task<List<MasterLookupResult>> SearchMastersAsync(string query)
    {
        if (string.IsNullOrWhiteSpace(query)) return [];

        _logger.LogDebug("Getting masters...");

        return await _context.Masters
            .AsNoTracking()
            .Where(m => m.FirstName.Contains(query) || m.LastName.Contains(query))
            .Take(5)
            .Select(m => new MasterLookupResult(m.Id, $"{m.LastName} {m.FirstName}"))
            .ToListAsync();
    }

    public async Task<List<OrderQueueItemDto>> GetOrderQueueAsync()
    {
        return (await _context.Orders
            .AsNoTracking()
            .Where(o =>
                (o.OrderStatusId == OrderStatus.Issued.Id && o.DiagnosticStatusId == DiagnosticStatus.Pending.Id) ||
                (o.OrderStatusId == OrderStatus.InProcess.Id && o.DiagnosticStatusId == DiagnosticStatus.InProcess.Id) ||
                (o.OrderStatusId == OrderStatus.InProcess.Id && o.RepairStatusId == RepairStatus.Pending.Id) ||
                (o.OrderStatusId == OrderStatus.InProcess.Id && o.RepairStatusId == RepairStatus.InProcess.Id))
            .Select(o => new
            {
                Order = o,
                ActiveAssignment = o.MasterAssignments
                .OrderByDescending(a => a.StartedAt)
                .FirstOrDefault()
            })
            .Select(x => new OrderQueueItemDto(
                x.Order.Id,
                x.Order.DiagnosticStatusId == DiagnosticStatus.Pending.Id || x.Order.DiagnosticStatusId == DiagnosticStatus.InProcess.Id
                    ? MasterAssignmentType.Diagnostic.Id
                    : MasterAssignmentType.Repair.Id,
                x.Order.Customer.Phone,
                $"{x.Order.Customer.LastName} {x.Order.Customer.FirstName}",
                $"{x.Order.Device.DeviceModel.Manufacturer.Name} {x.Order.Device.DeviceModel.Name}",
                x.Order.Device.Serial,
                x.Order.CustomerIssue,
                x.Order.IssuedAt,
                x.Order.DiagnosticStatusId == DiagnosticStatus.InProcess.Id || x.Order.RepairStatusId == RepairStatus.InProcess.Id,
                x.ActiveAssignment != null ? $"{x.ActiveAssignment.Master.LastName} {x.ActiveAssignment.Master.FirstName}" : null
            ))
            .ToListAsync())
            .OrderBy(q => q.IssuedAt)
            .ToList();
    }

    public async Task StartWorkAsync(Guid orderId, Guid masterId, int assignmentTypeId)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.Id == orderId) ?? throw new Exception("Order not found.");

            if (assignmentTypeId == MasterAssignmentType.Diagnostic.Id)
            {
                if (order.OrderStatusId != OrderStatus.Issued.Id || order.DiagnosticStatusId != DiagnosticStatus.Pending.Id)
                {
                    throw new InvalidOperationException("This order has already been taken for diagnostics by another technician.");
                }

                order.OrderStatusId = OrderStatus.InProcess.Id;
                order.DiagnosticStatusId = DiagnosticStatus.InProcess.Id;
            }
            else if (assignmentTypeId == MasterAssignmentType.Repair.Id)
            {
                if (order.OrderStatusId != OrderStatus.InProcess.Id || order.RepairStatusId != RepairStatus.Pending.Id)
                {
                    throw new InvalidOperationException("This order has already been taken for repair by another technician.");
                }

                order.RepairStatusId = RepairStatus.InProcess.Id;
            }
            else
            {
                throw new ArgumentException($"Invalid assignment type ID: {assignmentTypeId}");
            }

            DateTime utcNow = DateTime.UtcNow;
            order.StartedAt = utcNow;

            var assignment = new MasterAssignment
            {
                Id = Guid.NewGuid(),
                OrderId = orderId,
                MasterId = masterId,
                MasterAssignmentTypeId = assignmentTypeId,
                AssignedAt = utcNow,
                StartedAt = utcNow
            };

            _context.MasterAssignments.Add(assignment);
            await _context.SaveChangesAsync();

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}