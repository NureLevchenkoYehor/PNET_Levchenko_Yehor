using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace NetLab.Data;

public static class DbInitializer
{
    public static void Seed(AppDbContext context)
    {
        if (!context.Manufacturers.Any()) return;

        var deviceTypes = context.DeviceTypes.ToList();
        if (deviceTypes.IsNullOrEmpty())
        {
            deviceTypes =
            [
                new() { Name = "Laptop" },
                new() { Name = "Smartphone" },
                new() { Name = "Tablet" }
            ];

            context.DeviceTypes.AddRange(deviceTypes);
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

        if (!context.Devices.Any())
        {
            context.Devices.AddRange([
                new() { Serial = "SN1488XYZ", DeviceModelId = deviceModels[0].Id }, // iPhone 15
                new() { Serial = "SN1488ABC", DeviceModelId = deviceModels[3].Id }, // IdeaPad 3
                new() { Serial = "SN9999ASUS", DeviceModelId = deviceModels[1].Id } // ROG Strix
            ]);
            context.SaveChanges();
        }

        if (!context.Customers.Any())
        {
            context.Customers.AddRange([
                new() { Phone = "+380991112233", FirstName = "Олексій", LastName = "Шевцов" },

                new() { Phone = "+380994442233", FirstName = "Олексій", LastName = "Сидоренко" },

                new() { Phone = "+380506097035", FirstName = "Єгор", LastName = "Левченко" }
            ]);
            context.SaveChanges();
        }

        if (!context.Masters.Any())
        {
            context.Masters.AddRange([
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
            ]);
            context.SaveChanges();
        }
    }
}