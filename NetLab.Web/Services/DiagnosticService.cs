using Microsoft.EntityFrameworkCore;
using NetLab.Data;
using NetLab.Web.Data;

namespace NetLab.Web.Services;

public class DiagnosticService(IDbContextFactory<AppDbContext> dbFactory, ILogger<DiagnosticService> logger)
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory = dbFactory;
    private readonly ILogger<DiagnosticService> _logger = logger;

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
                o.OrderStatusId,
                o.Issues.Select(i => new DbIssueDto(
                    i.Id,
                    i.Description,
                    context.Operations
                        .Where(op => op.IssueId == i.Id)
                        .Select(op => new DbOperationDto(
                            op.Id,
                            op.OperationTypeId,
                            op.OperationType.Name,
                            op.Price,
                            op.Note
                        )).ToList()
                )).ToList()
            ))
            .FirstOrDefaultAsync();
    }

    public async Task<Guid> AddIssueAsync(Guid orderId, string description)
    {
        using var context = await _dbFactory.CreateDbContextAsync();

        var issueStatus = await context.IssueStatuses.FirstOrDefaultAsync(s => s.Name == "Pending")
                          ?? new IssueStatus { Id = Guid.NewGuid(), Name = "Pending" };
        if (context.Entry(issueStatus).State == EntityState.Detached) context.IssueStatuses.Add(issueStatus);

        var issue = new Issue
        {
            Id = Guid.NewGuid(),
            OrderId = orderId,
            Description = description,
            IssueStatusId = issueStatus.Id
        };

        context.Issues.Add(issue);
        await context.SaveChangesAsync();
        return issue.Id;
    }

    public async Task RemoveIssueAsync(Guid issueId)
    {
        using var context = await _dbFactory.CreateDbContextAsync();

        var operations = await context.Operations.Where(op => op.IssueId == issueId).ToListAsync();
        context.Operations.RemoveRange(operations);

        var issue = await context.Issues.FirstOrDefaultAsync(i => i.Id == issueId);
        if (issue != null) context.Issues.Remove(issue);

        await context.SaveChangesAsync();
    }

    public async Task AddOperationAsync(Guid issueId, string opTypeName, decimal price, string note)
    {
        using var context = await _dbFactory.CreateDbContextAsync();

        var opType = await context.OperationTypes.FirstOrDefaultAsync(t => t.Name == opTypeName);
        if (opType == null)
        {
            opType = new OperationType { Id = Guid.NewGuid(), Name = opTypeName };
            context.OperationTypes.Add(opType);
        }

        var operation = new Operation
        {
            Id = Guid.NewGuid(),
            IssueId = issueId,
            OperationTypeId = opType.Id,
            Price = price,
            Note = note
        };

        context.Operations.Add(operation);
        await context.SaveChangesAsync();
    }

    public async Task RemoveOperationAsync(Guid operationId)
    {
        using var context = await _dbFactory.CreateDbContextAsync();

        var operation = await context.Operations.FirstOrDefaultAsync(op => op.Id == operationId);
        if (operation != null) context.Operations.Remove(operation);

        await context.SaveChangesAsync();
    }

    public async Task FinalizeDiagnosticStepAsync(Guid orderId)
    {
        using var context = await _dbFactory.CreateDbContextAsync();

        var order = await context.Orders
            .Include(o => o.Issues)
            .FirstOrDefaultAsync(o => o.Id == orderId) ?? throw new Exception("Order not found");

        var activeIssues = await context.Issues
        .Include(i => i.Operations)
        .Where(i => i.OrderId == orderId)
        .ToListAsync();

        if (activeIssues.Count > 0)
        {
            bool hasEmptyIssues = activeIssues.Any(i => i.Operations.Count == 0);
            if (hasEmptyIssues)
            {
                throw new InvalidOperationException(
                    "The diagnosis cannot be completed. Each recorded issue must have at least one assigned operation or part.");
            }

            var issueIds = activeIssues.Select(i => i.Id).ToList();
            decimal totalAmount = await context.Operations
                .Where(op => issueIds.Contains(op.IssueId))
                .SumAsync(op => op.Price);

            order.DiagnosticStatusId = DiagnosticStatus.IssuesFound.Id;
            order.OrderStatusId = OrderStatus.AwaitingResponse.Id;
            order.TotalAmount = totalAmount;
        }
        else
        {
            order.DiagnosticStatusId = DiagnosticStatus.NoIssuesFound.Id;
            order.OrderStatusId = OrderStatus.ReadyForPickup.Id;
            order.TotalAmount = 0;
        }

        await context.SaveChangesAsync();
    }

    public async Task<bool> ProcessCustomerDecisionAsync(Guid orderId, bool isApproved, Guid? targetMasterId = null)
    {
        using var context = await _dbFactory.CreateDbContextAsync();

        var order = await context.Orders.FirstOrDefaultAsync(o => o.Id == orderId)
            ?? throw new Exception("Order not found.");

        if (order.OrderStatusId != OrderStatus.AwaitingResponse.Id)
            throw new InvalidOperationException("This order is not awaiting a customer response.");

        bool shouldRedirectToRepair = false;

        if (isApproved)
        {
            order.OrderStatusId = OrderStatus.InProcess.Id;

            if (targetMasterId.HasValue)
            {
                order.RepairStatusId = RepairStatus.InProcess.Id;

                var repairAssignment = new MasterAssignment
                {
                    Id = Guid.NewGuid(),
                    OrderId = orderId,
                    MasterId = targetMasterId.Value,
                    MasterAssignmentTypeId = MasterAssignmentType.Repair.Id,
                    AssignedAt = DateTime.UtcNow,
                    StartedAt = DateTime.UtcNow
                };
                context.MasterAssignments.Add(repairAssignment);
                shouldRedirectToRepair = true;
            }
            else
            {
                order.RepairStatusId = RepairStatus.Pending.Id;
            }
        }
        else
        {
            order.OrderStatusId = OrderStatus.ReadyForPickup.Id;
            order.RepairStatusId = RepairStatus.Declined.Id;
        }

        var diagnosticAssignment = await context.MasterAssignments
            .Where(a => a.OrderId == orderId && a.MasterAssignmentTypeId == MasterAssignmentType.Diagnostic.Id && a.RelievedAt == null)
            .FirstOrDefaultAsync();

        if (diagnosticAssignment != null) diagnosticAssignment.RelievedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();
        return shouldRedirectToRepair;
    }

    public async Task UpdateOperationAsync(Guid operationId, decimal price, string note)
    {
        using var context = await _dbFactory.CreateDbContextAsync();

        var operation = await context.Operations.FirstOrDefaultAsync(op => op.Id == operationId);
        if (operation != null)
        {
            operation.Price = price;
            operation.Note = note;

            await context.SaveChangesAsync();
        }
    }
}