using Microsoft.EntityFrameworkCore;
using NetLab.Data;
using NetLab.Web.Data;

namespace NetLab.Web.Services;

public class OrderService(IDbContextFactory<AppDbContext> dbFactory)
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory = dbFactory;

    public async Task<Guid> RegisterOrderAsync(OrderRegistrationDto dto)
    {
        using var context = await _dbFactory.CreateDbContextAsync();

        var customer = await context.Customers
            .FirstOrDefaultAsync(c => c.Phone == dto.CustomerPhone);

        if (customer == null)
        {
            customer = new Customer
            {
                Id = Guid.NewGuid(),
                Phone = dto.CustomerPhone,
                FirstName = dto.CustomerFirstName,
                LastName = dto.CustomerLastName
            };

            context.Customers.Add(customer);
        }

        var deviceType = await context.DeviceTypes
            .FirstOrDefaultAsync(t => t.Name == dto.DeviceTypeName);

        if (deviceType == null)
        {
            deviceType = new DeviceType
            {
                Id = Guid.NewGuid(),
                Name = dto.DeviceTypeName
            };
            context.DeviceTypes.Add(deviceType);
        }

        var manufacturer = await context.Manufacturers
            .FirstOrDefaultAsync(m => m.Name == dto.ManufacturerName);

        if (manufacturer == null)
        {
            manufacturer = new Manufacturer
            {
                Id = Guid.NewGuid(),
                Name = dto.ManufacturerName
            };
            context.Manufacturers.Add(manufacturer);
        }

        var deviceModel = await context.DeviceModels
            .FirstOrDefaultAsync(m => m.Name == dto.ModelName &&
                                       m.DeviceTypeId == deviceType.Id &&
                                       m.ManufacturerId == manufacturer.Id);

        if (deviceModel == null)
        {
            deviceModel = new DeviceModel
            {
                Id = Guid.NewGuid(),
                Name = dto.ModelName,
                DeviceTypeId = deviceType.Id,
                ManufacturerId = manufacturer.Id
            };
            context.DeviceModels.Add(deviceModel);
        }

        var device = await context.Devices
            .FirstOrDefaultAsync(d => d.Serial == dto.Serial &&
                                       d.DeviceModelId == deviceModel.Id);

        if (device == null)
        {
            device = new Device
            {
                Id = Guid.NewGuid(),
                Serial = dto.Serial,
                DeviceModelId = deviceModel.Id
            };
            context.Devices.Add(device);
        }

        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerIssue = dto.CustomerIssue,
            IssuedAt = DateTime.UtcNow,
            Customer = customer,
            Device = device,

            OrderStatusId = OrderStatus.Issued.Id,
            DiagnosticStatusId = DiagnosticStatus.Pending.Id,
            RepairStatusId = RepairStatus.Pending.Id
        };

        context.Orders.Add(order);

        await context.SaveChangesAsync();

        return order.Id;
    }

    public async Task<List<ReceptionOrderQueueDto>> GetReceptionQueueAsync()
    {
        using var context = await _dbFactory.CreateDbContextAsync();

        return await context.Orders
            .AsNoTracking()
            .Where(o => o.OrderStatusId != OrderStatus.Finished.Id && o.OrderStatusId != OrderStatus.Abandoned.Id)
            .OrderByDescending(o => o.IssuedAt)
            .Select(o => new
            {
                Order = o,
                ActiveAssignment = o.MasterAssignments
                    .Where(a => a.RelievedAt == null)
                    .OrderByDescending(a => a.AssignedAt)
                    .Select(a => new
                    {
                        MasterName = a.Master.LastName + " " + a.Master.FirstName,
                        MasterPhone = a.Master.Phone
                    })
                    .FirstOrDefault()
            })
            .Select(x => new ReceptionOrderQueueDto(
                x.Order.Id,
                x.Order.Customer.LastName + " " + x.Order.Customer.FirstName,
                x.Order.Customer.Phone,
                x.Order.Device.DeviceModel.Manufacturer.Name + " " + x.Order.Device.DeviceModel.Name,
                x.Order.Device.Serial,
                x.Order.CustomerIssue,
                x.Order.OrderStatusId,
                x.Order.DiagnosticStatusId,
                x.Order.RepairStatusId,
                x.Order.IssuedAt,
                x.Order.TotalAmount,
                x.ActiveAssignment != null ? x.ActiveAssignment.MasterName : null,
                x.ActiveAssignment != null ? x.ActiveAssignment.MasterPhone : null
            ))
            .ToListAsync();
    }

    public async Task<List<MasterGeneralQueueDto>> GetMasterGeneralQueueAsync()
    {
        using var context = await _dbFactory.CreateDbContextAsync();

        return await context.Orders
            .AsNoTracking()
            .Where(o =>
                (o.OrderStatusId == OrderStatus.Issued.Id && o.DiagnosticStatusId == DiagnosticStatus.Pending.Id) ||
                (o.OrderStatusId == OrderStatus.InProcess.Id && o.DiagnosticStatusId == DiagnosticStatus.InProcess.Id) ||
                (o.OrderStatusId == OrderStatus.InProcess.Id && o.RepairStatusId == RepairStatus.Pending.Id) ||
                (o.OrderStatusId == OrderStatus.InProcess.Id && o.RepairStatusId == RepairStatus.InProcess.Id))
            .OrderBy(o => o.IssuedAt)
            .Select(o => new
            {
                Order = o,
                DeviceManufacturerName = o.Device.DeviceModel.Manufacturer.Name,
                DeviceModelName = o.Device.DeviceModel.Name,
                DeviceSerial = o.Device.Serial,
                ActiveAssignment = o.MasterAssignments
                    .Where(a => a.RelievedAt == null)
                    .OrderByDescending(a => a.AssignedAt)
                    .Select(a => new
                    {
                        MasterName = a.Master.LastName + " " + a.Master.FirstName
                    })
                    .FirstOrDefault()
            })
            .Select(x => new MasterGeneralQueueDto(
                x.Order.Id,
                x.Order.DiagnosticStatusId == DiagnosticStatus.Pending.Id || x.Order.DiagnosticStatusId == DiagnosticStatus.InProcess.Id
                    ? MasterAssignmentType.Diagnostic.Id
                    : MasterAssignmentType.Repair.Id,
                x.Order.DiagnosticStatusId == DiagnosticStatus.Pending.Id || x.Order.DiagnosticStatusId == DiagnosticStatus.InProcess.Id
                    ? "Diagnostic"
                    : "Repair",
                x.DeviceManufacturerName + " " + x.DeviceModelName,
                x.DeviceSerial,
                x.Order.CustomerIssue,
                x.Order.IssuedAt,
                x.ActiveAssignment != null ? x.ActiveAssignment.MasterName : null
            ))
            .ToListAsync();
    }

    public async Task<List<MasterPersonalQueueDto>> GetMasterPersonalQueueAsync(Guid masterId)
    {
        using var context = await _dbFactory.CreateDbContextAsync();

        return await context.MasterAssignments
            .AsNoTracking()
            .Where(a => a.MasterId == masterId && a.RelievedAt == null)
            .OrderByDescending(a => a.StartedAt ?? a.AssignedAt)
            .Select(a => new
            {
                Assignment = a,
                DeviceManufacturerName = a.Order.Device.DeviceModel.Manufacturer.Name,
                DeviceModelName = a.Order.Device.DeviceModel.Name,
                DeviceSerial = a.Order.Device.Serial,
                Issue = a.Order.CustomerIssue,
                CalculatedStartedAt = a.StartedAt ?? a.AssignedAt
            })
            .Select(x => new MasterPersonalQueueDto(
                x.Assignment.OrderId,
                x.Assignment.MasterAssignmentTypeId,
                x.Assignment.MasterAssignmentTypeId == MasterAssignmentType.Diagnostic.Id ? "Diagnostic" : "Repair",
                x.DeviceManufacturerName + " " + x.DeviceModelName,
                x.DeviceSerial,
                x.Issue,
                x.CalculatedStartedAt
            ))
            .ToListAsync();
    }

    public async Task<CheckoutPageDataDto?> GetCheckoutDataAsync(Guid orderId)
    {
        using var context = await _dbFactory.CreateDbContextAsync();

        return await context.Orders
            .AsNoTracking()
            .Where(o => o.Id == orderId)
            .Select(o => new CheckoutPageDataDto(
                o.Id,
                o.Customer.FirstName + " " + o.Customer.LastName,
                o.Customer.Phone,
                $"{o.Device.DeviceModel.Manufacturer.Name} {o.Device.DeviceModel.Name}",
                o.Device.Serial,
                o.TotalAmount,
                o.OrderStatusId,
                o.RepairStatus.Name,
                o.Issues.Select(i => new CheckoutIssueDto
                {
                    Description = i.Description,
                    Operations = context.Operations
                        .Where(op => op.IssueId == i.Id)
                        .Select(op => new CheckoutOperationDto
                        {
                            OperationTypeName = op.OperationType.Name,
                            Price = op.Price,
                            IsCompleted = op.CompletedAt != null
                        }).ToList()
                }).ToList()
            ))
            .FirstOrDefaultAsync();
    }

    public async Task ProcessPaymentAndCloseOrderAsync(Guid orderId)
    {
        using var context = await _dbFactory.CreateDbContextAsync();
        using var transaction = await context.Database.BeginTransactionAsync();

        try
        {
            var order = await context.Orders.FirstOrDefaultAsync(o => o.Id == orderId)
                ?? throw new Exception("Order not found.");

            if (order.OrderStatusId != OrderStatus.ReadyForPickup.Id)
            {
                throw new InvalidOperationException("Order is not ready for pickup.");
            }

            var payment = new Payment
            {
                Id = Guid.NewGuid(),
                OrderId = orderId,
                Amount = order.TotalAmount,
                PaidAt = DateTime.UtcNow
            };

            context.Payments.Add(payment);

            order.OrderStatusId = OrderStatus.Finished.Id;

            await context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}