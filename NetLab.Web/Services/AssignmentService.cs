using Microsoft.EntityFrameworkCore;
using NetLab.Data;
using NetLab.Web.Data;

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
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Error while attempting to start the job. OrderId: {OrderId}", orderId);
            throw;
        }
    }

    public async Task<DiagnosticPageDataDto?> GetDiagnosticDataAsync(Guid orderId)
    {
        using var context = await _dbFactory.CreateDbContextAsync();
        
        return await context.Orders
            .AsNoTracking()
            .Where(o => o.Id == orderId)
            .Select(o => new DiagnosticPageDataDto(
                o.Id,
                $"{o.Device.DeviceModel.Manufacturer.Name} {o.Device.DeviceModel.Name}",
                o.Device.Serial,
                o.CustomerIssue,
                o.DiagnosticStatusId,
                o.OrderStatusId
            ))
            .FirstOrDefaultAsync();
    }

    public async Task CompleteDiagnosticAsync(Guid orderId, DiagnosticModel model)
    {
        using var context = await _dbFactory.CreateDbContextAsync();
        using var transaction = await context.Database.BeginTransactionAsync();
        try
        {
            var order = await context.Orders.Include(o => o.Issues).FirstOrDefaultAsync(o => o.Id == orderId)
                ?? throw new Exception("Order not found");

            if (order.DiagnosticStatusId != DiagnosticStatus.InProcess.Id)
                throw new InvalidOperationException("This order is not currently undergoing diagnostics.");

            var issueStatus = await context.IssueStatuses.FirstOrDefaultAsync(s => s.Name == "Pending") 
                              ?? new IssueStatus { Id = Guid.NewGuid(), Name = "Pending" };
            if (context.Entry(issueStatus).State == EntityState.Detached) context.IssueStatuses.Add(issueStatus);

            decimal totalAmount = 0;

            if (model.Issues.Any())
            {
                foreach (var issueVm in model.Issues)
                {
                    var issue = new Issue
                    {
                        Id = Guid.NewGuid(),
                        OrderId = orderId,
                        Description = issueVm.Description,
                        IssueStatusId = issueStatus.Id
                    };

                    foreach (var opVm in issueVm.Operations)
                    {
                        var opType = await context.OperationTypes.FirstOrDefaultAsync(t => t.Name == opVm.OperationTypeName);
                        if (opType == null)
                        {
                            opType = new OperationType { Id = Guid.NewGuid(), Name = opVm.OperationTypeName };
                            context.OperationTypes.Add(opType);
                        }

                        var operation = new Operation
                        {
                            Id = Guid.NewGuid(),
                            IssueId = issue.Id,
                            OperationTypeId = opType.Id,
                            Price = opVm.Price,
                            Note = opVm.Note
                        };
                        context.Operations.Add(operation);
                        totalAmount += opVm.Price;
                    }
                    context.Issues.Add(issue);
                }

                order.DiagnosticStatusId = DiagnosticStatus.IssuesFound.Id;
                order.OrderStatusId = OrderStatus.AwaitingResponse.Id;
                order.TotalAmount = totalAmount;
            }
            else
            {
                order.DiagnosticStatusId = DiagnosticStatus.NoIssuesFound.Id;
                order.OrderStatusId = OrderStatus.ReadyForPickup.Id;
            }

            var assignment = await context.MasterAssignments
                .Where(a => a.OrderId == orderId && a.MasterAssignmentTypeId == MasterAssignmentType.Diagnostic.Id && a.RelievedAt == null)
                .FirstOrDefaultAsync();

            if (assignment != null) assignment.RelievedAt = DateTime.UtcNow;

            await context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task ProcessCustomerDecisionAsync(Guid orderId, bool isApproved)
    {
        using var context = await _dbFactory.CreateDbContextAsync();
        
        var order = await context.Orders.FirstOrDefaultAsync(o => o.Id == orderId)
            ?? throw new Exception("Order not found.");

        if (order.OrderStatusId != OrderStatus.AwaitingResponse.Id)
            throw new InvalidOperationException("This order is not awaiting a customer response.");

        if (isApproved)
        {
            order.OrderStatusId = OrderStatus.InProcess.Id;
            order.RepairStatusId = RepairStatus.Pending.Id;
        }
        else
        {
            order.OrderStatusId = OrderStatus.ReadyForPickup.Id;
            order.RepairStatusId = RepairStatus.Declined.Id;
        }

        await context.SaveChangesAsync();
    }
}