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

        await context.Database.ExecuteSqlAsync(
            $"EXEC dbo.sp_FinalizeRepairOrder @OrderId = {orderId}, @ForceCompleteAll = {forceCompleteAll}");
    }
}