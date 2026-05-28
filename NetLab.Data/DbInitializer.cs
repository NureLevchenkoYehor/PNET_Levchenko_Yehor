using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace NetLab.Data;

public static class DbInitializer
{
    public static void Seed(AppDbContext context)
    {
        var deviceTypes = context.DeviceTypes.ToList();
        if (deviceTypes.IsNullOrEmpty())
        {
            deviceTypes =
            [
                new() { Name = "Laptop" },
                new() { Name = "Smartphone" },
                new() { Name = "Tablet" },
                new() { Name = "PC" }
            ];

            context.DeviceTypes.AddRange(deviceTypes);
            context.SaveChanges();
        }

        var operationTypes = context.OperationTypes.ToList();
        if (operationTypes.IsNullOrEmpty())
        {
            operationTypes =
            [
                new() { Name = "Screen Replacement" },
                new() { Name = "Thermal Paste Application" },
                new() { Name = "BGA Soldering" },
            ];

            context.OperationTypes.AddRange(operationTypes);
            context.SaveChanges();
        }

        var manufacturers = context.Manufacturers.ToList();
        if (manufacturers.IsNullOrEmpty())
        {
            manufacturers =
            [
                new() { Name = "Apple" },
                new() { Name = "Asus" },
                new() { Name = "Samsung" },
                new() { Name = "Lenovo" }
            ];

            context.Manufacturers.AddRange(manufacturers);
            context.SaveChanges();
        }

        var deviceModels = context.DeviceModels.ToList();
        if (deviceModels.IsNullOrEmpty())
        {
            deviceModels = [
                new() { Name = "iPhone 15", DeviceTypeId = deviceTypes[1].Id, ManufacturerId = manufacturers[0].Id },
                new() { Name = "ROG Strix G16", DeviceTypeId = deviceTypes[0].Id, ManufacturerId = manufacturers[1].Id },
                new() { Name = "Galaxy S24", DeviceTypeId = deviceTypes[1].Id, ManufacturerId = manufacturers[2].Id },
                new() { Name = "IdeaPad 3", DeviceTypeId = deviceTypes[0].Id, ManufacturerId = manufacturers[3].Id }
            ];
            context.DeviceModels.AddRange(deviceModels);
            context.SaveChanges();
        }

        var devices = context.Devices.ToList();
        if (devices.IsNullOrEmpty())
        {
            devices =
            [
                new() { Serial = "SN1488XYZ", DeviceModelId = deviceModels[0].Id },
                new() { Serial = "SN1488ABC", DeviceModelId = deviceModels[3].Id },
                new() { Serial = "SN9999ASUS", DeviceModelId = deviceModels[1].Id }
            ];

            context.Devices.AddRange(devices);
            context.SaveChanges();
        }

        var customers = context.Customers.ToList();
        if (customers.IsNullOrEmpty())
        {
            customers =
            [
                new() { Phone = "+380991112233", FirstName = "Alex", LastName = "Shevtsov" },
                new() { Phone = "+380994442233", FirstName = "Alex", LastName = "Sydorenko" },
                new() { Phone = "+380506097035", FirstName = "Yegor", LastName = "Levchenko" }
            ];

            context.Customers.AddRange(customers);
            context.SaveChanges();
        }

        var masters = context.Masters.ToList();
        if (masters.IsNullOrEmpty())
        {
            masters =
            [
                new()
                {
                    Id = Guid.NewGuid(),
                    FirstName = "Іван",
                    LastName = "Петренко",
                    Phone = "+380671112233",
                    Email = "ivan.master@netlab.com"
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    FirstName = "Сергій",
                    LastName = "Коваленко",
                    Phone = "+380674445566",
                    Email = "sergiy.tech@netlab.com"
                }
            ];

            context.Masters.AddRange(masters);
            context.SaveChanges();
        }

        var orders = context.Orders.ToList();
        if (orders.IsNullOrEmpty())
        {
            var firstOrder = new Order
            {
                Id = Guid.NewGuid(),
                CustomerIssue = "Device does not turn on after being dropped.",
                IssuedAt = DateTime.UtcNow.AddDays(-2),
                CustomerId = customers[0].Id,
                DeviceId = devices[0].Id,
                OrderStatusId = OrderStatus.InProcess.Id,
                DiagnosticStatusId = DiagnosticStatus.IssuesFound.Id,
                RepairStatusId = RepairStatus.Pending.Id,
                TotalAmount = 2500.00m
            };

            context.Orders.Add(firstOrder);
            context.SaveChanges();

            var diagnosticAssignment = new MasterAssignment
            {
                Id = Guid.NewGuid(),
                MasterId = masters[0].Id,
                OrderId = firstOrder.Id,
                MasterAssignmentTypeId = MasterAssignmentType.Diagnostic.Id,
                AssignedAt = DateTime.UtcNow.AddDays(-2),
                StartedAt = DateTime.UtcNow.AddDays(-2).AddHours(1),
                RelievedAt = DateTime.UtcNow.AddDays(-1)
            };

            var repairAssignment = new MasterAssignment
            {
                Id = Guid.NewGuid(),
                MasterId = masters[1].Id,
                OrderId = firstOrder.Id,
                MasterAssignmentTypeId = MasterAssignmentType.Repair.Id,
                AssignedAt = DateTime.UtcNow.AddDays(-1),
                StartedAt = DateTime.UtcNow.AddHours(-5)
            };

            context.MasterAssignments.AddRange(diagnosticAssignment, repairAssignment);
            context.SaveChanges();

            var issue = new Issue
            {
                Id = Guid.NewGuid(),
                OrderId = firstOrder.Id,
                Description = "Shattered display matrix and digitizer.",
                IssueStatusId = IssueStatus.Pending.Id
            };

            context.Issues.Add(issue);
            context.SaveChanges();

            var operation = new Operation
            {
                Id = Guid.NewGuid(),
                IssueId = issue.Id,
                OperationTypeId = operationTypes[0].Id, // Screen Replacement
                Price = 2500.00m,
                Note = "OEM display module installed."
            };

            context.Operations.Add(operation);
            context.SaveChanges();
        }
    }
}