using Microsoft.EntityFrameworkCore;
using NetLab.Data;
using NetLab.Web.Data;

namespace NetLab.Web.Services;

public class RepairService(IDbContextFactory<AppDbContext> dbFactory, ILogger<RepairService> logger)
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory = dbFactory;
    private readonly ILogger<RepairService> _logger = logger;

    public async Task<RepairPageDataDto?> GetRepairDataAsync(Guid orderId)
    {
        using var context = await _dbFactory.CreateDbContextAsync();

        return await context.Orders
            .AsNoTracking()
            .Where(o => o.Id == orderId)
            .Select(o => new RepairPageDataDto(
                o.Id,
                $"{o.Device.DeviceModel.Manufacturer.Name} {o.Device.DeviceModel.Name}",
                o.Device.Serial,
                o.CustomerIssue,
                o.OrderStatusId,
                o.Issues.Select(i => new RepairIssueDto
                {
                    IssueId = i.Id,
                    Description = i.Description,
                    StatusName = i.IssueStatus.Name,
                    ClosedAt = i.ClosedAt,
                    Operations = context.Operations
                        .Where(op => op.IssueId == i.Id)
                        .Select(op => new RepairOperationDto
                        {
                            OperationId = op.Id,
                            OperationTypeName = op.OperationType.Name,
                            Price = op.Price,
                            Note = op.Note,
                            CompletedAt = op.CompletedAt
                        }).ToList()
                }).ToList()
            ))
            .FirstOrDefaultAsync();
    }

    public async Task ToggleOperationCompleteAsync(Guid operationId, bool isComplete)
    {
        using var context = await _dbFactory.CreateDbContextAsync();
        var operation = await context.Operations.FirstOrDefaultAsync(op => op.Id == operationId);
        if (operation != null)
        {
            operation.CompletedAt = isComplete ? DateTime.UtcNow : null;
            await context.SaveChangesAsync();
        }
    }

    public async Task IgnoreIssueAsync(Guid issueId)
    {
        using var context = await _dbFactory.CreateDbContextAsync();
        var issue = await context.Issues.Include(i => i.Operations).FirstOrDefaultAsync(i => i.Id == issueId);
        if (issue != null)
        {
            issue.IssueStatusId = IssueStatus.Ignored.Id;
            issue.ClosedAt = DateTime.UtcNow;

            foreach (var op in issue.Operations)
            {
                op.CompletedAt = null;
            }

            await context.SaveChangesAsync();
        }
    }

    public async Task CloseIssueWithOperationsAsync(Guid issueId)
    {
        using var context = await _dbFactory.CreateDbContextAsync();
        var issue = await context.Issues.Include(i => i.Operations).FirstOrDefaultAsync(i => i.Id == issueId);
        if (issue != null)
        {
            issue.IssueStatusId = IssueStatus.Completed.Id;
            issue.ClosedAt = DateTime.UtcNow;

            foreach (var op in issue.Operations)
            {
                op.CompletedAt ??= DateTime.UtcNow;
            }

            await context.SaveChangesAsync();
        }
    }

    public async Task FinalizeRepairOrderAsync(Guid orderId, bool forceCompleteAll)
    {
        using var context = await _dbFactory.CreateDbContextAsync();
        var order = await context.Orders.Include(o => o.Issues).ThenInclude(i => i.Operations).FirstOrDefaultAsync(o => o.Id == orderId)
            ?? throw new Exception("Order not found");

        DateTime utcNow = DateTime.UtcNow;

        if (forceCompleteAll)
        {
            foreach (var issue in order.Issues)
            {
                if (issue.ClosedAt == null || issue.IssueStatusId == IssueStatus.Pending.Id)
                {
                    issue.IssueStatusId = IssueStatus.Completed.Id;
                    issue.ClosedAt = utcNow;
                }

                foreach (var op in issue.Operations)
                {
                    op.CompletedAt ??= utcNow;
                }
            }
        }
        else
        {
            foreach (var issue in order.Issues.Where(i => i.ClosedAt == null))
            {
                int totalOps = issue.Operations.Count;
                int completedOps = issue.Operations.Count(op => op.CompletedAt != null);

                if (completedOps == totalOps && totalOps > 0)
                {
                    issue.IssueStatusId = IssueStatus.Completed.Id;
                    issue.ClosedAt = utcNow;
                }
                else if (completedOps > 0 && completedOps < totalOps)
                {
                    issue.IssueStatusId = IssueStatus.PartiallyCompleted.Id;
                    issue.ClosedAt = utcNow;
                }
            }
        }

        var allActiveIssueIds = order.Issues.Select(i => i.Id).ToList();
        order.TotalAmount = await context.Operations
            .Where(op => allActiveIssueIds.Contains(op.IssueId) && op.CompletedAt != null)
            .SumAsync(op => op.Price);

        order.OrderStatusId = OrderStatus.ReadyForPickup.Id;
        order.RepairStatusId = RepairStatus.Repaired.Id;

        var assignment = await context.MasterAssignments
            .Where(a => a.OrderId == orderId && a.MasterAssignmentTypeId == MasterAssignmentType.Repair.Id && a.RelievedAt == null)
            .FirstOrDefaultAsync();
        if (assignment != null) assignment.RelievedAt = utcNow;

        await context.SaveChangesAsync();
    }
}