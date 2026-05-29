using Microsoft.EntityFrameworkCore;
using NetLab.Data;

namespace NetLab.Web.Services;

public class AssignmentService(IDbContextFactory<AppDbContext> dbFactory, ILogger<AssignmentService> logger)
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory = dbFactory;
    private readonly ILogger<AssignmentService> _logger = logger;

    public async Task StartJobAsync(Guid orderId, Guid masterId, int assignmentTypeId)
    {
        using var context = await _dbFactory.CreateDbContextAsync();
        using var transaction = await context.Database.BeginTransactionAsync();
        try
        {
            var order = await context.Orders
                .FirstOrDefaultAsync(o => o.Id == orderId) ?? throw new Exception("Order not found.");

            if (assignmentTypeId == MasterAssignmentType.Diagnostic.Id)
            {
                if (order.OrderStatusId != OrderStatus.Issued.Id || order.DiagnosticStatusId != DiagnosticStatus.Pending.Id)
                    throw new InvalidOperationException("This order has already been taken for diagnostics by another master.");

                order.OrderStatusId = OrderStatus.InProcess.Id;
                order.DiagnosticStatusId = DiagnosticStatus.InProcess.Id;
            }
            else if (assignmentTypeId == MasterAssignmentType.Repair.Id)
            {
                if (order.OrderStatusId != OrderStatus.InProcess.Id || order.RepairStatusId != RepairStatus.Pending.Id)
                    throw new InvalidOperationException("This order has already been taken for repair by another master.");

                order.RepairStatusId = RepairStatus.InProcess.Id;
            }
            else
            {
                throw new ArgumentException($"Invalid assignment type ID: {assignmentTypeId}");
            }

            DateTime utcNow = DateTime.UtcNow;
            order.StartedAt ??= utcNow;

            var assignment = new MasterAssignment
            {
                Id = Guid.NewGuid(),
                OrderId = orderId,
                MasterId = masterId,
                MasterAssignmentTypeId = assignmentTypeId,
                AssignedAt = utcNow,
                StartedAt = utcNow
            };

            context.MasterAssignments.Add(assignment);
            await context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is Microsoft.Data.SqlClient.SqlException sqlEx && sqlEx.Number == 50002)
        {
            await transaction.RollbackAsync();
            throw new InvalidOperationException("This order is already assigned to another master for this task type.");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Error while attempting to start the job. OrderId: {OrderId}", orderId);
            throw;
        }
    }
}