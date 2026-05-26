using Microsoft.EntityFrameworkCore;
using NetLab.Data;
using NetLab.Web.Data;

namespace NetLab.Web.Services;

public class SearchService(AppDbContext context, ILogger<SearchService> logger)
{
    private readonly AppDbContext _context = context;
    private readonly ILogger<SearchService> _logger = logger;

    public async Task<List<CustomerSearchResult>> SearchCustomersByPhoneAsync(string phoneQuery)
    {
        _logger.LogInformation("SearchService: Отримано запит на пошук за номером: '{Query}'", phoneQuery);

        if (string.IsNullOrWhiteSpace(phoneQuery) || phoneQuery.Length < 3)
        {
            _logger.LogWarning("SearchService: Запит занадто короткий або пустий. Пошук скасовано.");
            return [];
        }

        try
        {
            _logger.LogInformation("SearchService: Виконуємо запит до БД через EF Core...");

            var results = await _context.Customers
                .AsNoTracking()
                .Where(c => c.Phone.Contains(phoneQuery))
                .Take(10)
                .Select(c => new CustomerSearchResult(c.Id, c.Phone, c.FirstName, c.LastName))
                .ToListAsync();

            _logger.LogInformation("SearchService: Запит до БД успішний. Фізично знайдено записів: {Count}", results.Count);
            return results;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "SearchService: Помилка під час виконання пошуку в базі даних.");
            throw;
        }
    }

    public async Task<List<DeviceSearchResult>> SearchDevicesBySerialAsync(string serialQuery)
    {
        _logger.LogInformation("SearchService: Запит на пошук пристроїв за серійником: '{Query}'", serialQuery);

        if (string.IsNullOrWhiteSpace(serialQuery) || serialQuery.Length < 3)
        {
            return [];
        }

        try
        {
            return await _context.Devices
                .AsNoTracking()
                .Include(d => d.DeviceModel)
                    .ThenInclude(m => m.DeviceType)
                .Include(d => d.DeviceModel)
                    .ThenInclude(m => m.Manufacturer)
                .Where(d => d.Serial.Contains(serialQuery))
                .Take(10)
                .Select(d => new DeviceSearchResult(
                    d.Id,
                    d.Serial,
                    d.DeviceModel.Name,
                    d.DeviceModel.DeviceType.Name,
                    d.DeviceModel.Manufacturer.Name
                ))
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "SearchService: Помилка під час пошуку пристроїв.");
            throw;
        }
    }

    public async Task<List<DeviceModelSearchResult>> SearchModelsAsync(string modelQuery)
    {
        _logger.LogInformation("SearchService: Пошук моделей за назвою: '{Query}'", modelQuery);

        if (string.IsNullOrWhiteSpace(modelQuery) || modelQuery.Length < 2)
        {
            return [];
        }

        return await _context.DeviceModels
            .AsNoTracking()
            .Include(m => m.Manufacturer)
            .Include(m => m.DeviceType)
            .Where(m => m.Name.Contains(modelQuery))
            .Take(10)
            .Select(m => new DeviceModelSearchResult(
                m.Id,
                m.Name,
                m.Manufacturer.Name,
                m.DeviceType.Name
            ))
            .ToListAsync();
    }

    public async Task<List<LookupSearchResult>> SearchDeviceTypesAsync(string typeQuery)
    {
        _logger.LogInformation("SearchService: Пошук типів пристроїв за назвою: '{Query}'", typeQuery);

        if (string.IsNullOrWhiteSpace(typeQuery) || typeQuery.Length < 2)
        {
            return [];
        }

        return await _context.DeviceTypes
            .AsNoTracking()
            .Where(t => t.Name.Contains(typeQuery))
            .Take(10)
            .Select(t => new LookupSearchResult(t.Id, t.Name))
            .ToListAsync();
    }

    public async Task<List<LookupSearchResult>> SearchManufacturersAsync(string manufacturerQuery)
    {
        _logger.LogInformation("SearchService: Пошук виробників за назвою: '{Query}'", manufacturerQuery);

        if (string.IsNullOrWhiteSpace(manufacturerQuery) || manufacturerQuery.Length < 2)
        {
            return [];
        }

        return await _context.Manufacturers
            .AsNoTracking()
            .Where(m => m.Name.Contains(manufacturerQuery))
            .Take(10)
            .Select(m => new LookupSearchResult(m.Id, m.Name))
            .ToListAsync();
    }
}