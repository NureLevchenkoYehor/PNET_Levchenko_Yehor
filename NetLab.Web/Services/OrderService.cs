using Microsoft.EntityFrameworkCore;
using NetLab.Data;
using NetLab.Web.Data;

namespace NetLab.Web.Services;

public class OrderService(AppDbContext context)
{
    private readonly AppDbContext _context = context;

    public async Task<Guid> RegisterOrderAsync(OrderRegistrationDto dto)
    {
        // 1. Шукаємо клієнта в базі за номером телефону
        var customer = await _context.Customers
            .FirstOrDefaultAsync(c => c.Phone == dto.CustomerPhone);

        // 2. Якщо клієнта не існує — створюємо новий об'єкт
        if (customer == null)
        {
            customer = new Customer
            {
                Id = Guid.NewGuid(),
                Phone = dto.CustomerPhone,
                FirstName = dto.CustomerFirstName,
                LastName = dto.CustomerLastName
            };

            // Додаємо в контекст для трекінгу. Зміни в БД ще не застосовуються.
            _context.Customers.Add(customer);
        }

        // 3. Логіка для DeviceType (Пошук або створення на льоту)
        var deviceType = await _context.DeviceTypes
            .FirstOrDefaultAsync(t => t.Name == dto.DeviceTypeName);

        if (deviceType == null)
        {
            deviceType = new DeviceType
            {
                Id = Guid.NewGuid(),
                Name = dto.DeviceTypeName
            };
            _context.DeviceTypes.Add(deviceType);
        }

        // 4. Логіка для Manufacturer (Пошук або створення на льоту)
        var manufacturer = await _context.Manufacturers
            .FirstOrDefaultAsync(m => m.Name == dto.ManufacturerName);

        if (manufacturer == null)
        {
            manufacturer = new Manufacturer
            {
                Id = Guid.NewGuid(),
                Name = dto.ManufacturerName
            };
            _context.Manufacturers.Add(manufacturer);
        }

        // 5. Логіка для Model
        // Модель вважається унікальною в межах конкретного типу пристрою та виробника
        var deviceModel = await _context.DeviceModels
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
            _context.DeviceModels.Add(deviceModel);
        }

        // TODO: Крок 3 — Збірка сутності Order та виклик SaveChangesAsync()
        // 6. Логіка для фізичного пристрою (Device)
        // Перевіряємо, чи існує вже пристрій з таким серійним номером для цієї моделі
        var device = await _context.Devices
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
            _context.Devices.Add(device);
        }

        // 7. Створення сутності Замовлення (Order)
        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerIssue = dto.CustomerIssue,
            IssuedAt = DateTime.UtcNow,
            Customer = customer,
            Device = device,

            // Встановлюємо початкові статуси через цілочисельні ID наших Smart Enums
            OrderStatusId = OrderStatus.Issued.Id,
            DiagnosticStatusId = DiagnosticStatus.Pending.Id,
            RepairStatusId = RepairStatus.Pending.Id
        };

        _context.Orders.Add(order);

        // 8. Фінальний єдиний пуш в базу даних
        // EF Core сам побудує правильний порядок INSERT-запитів на основі Foreign Keys
        await _context.SaveChangesAsync();

        return order.Id;
    }
}