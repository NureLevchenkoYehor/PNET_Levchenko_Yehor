using Microsoft.EntityFrameworkCore;
using NetLab.Data;
using NetLab.Web.Data;

namespace NetLab.Web.Services;

public class MasterService(AppDbContext context, ILogger<MasterService> logger)
{
    private readonly AppDbContext _context = context;
    private readonly ILogger<MasterService> _logger = logger;

    public async Task<List<MasterLookupResult>> SearchMastersAsync(string query)
    {
        if (string.IsNullOrWhiteSpace(query)) return [];

        _logger.LogDebug("Getting masters...");

        return await _context.Masters
            .AsNoTracking()
            .Where(m => m.FirstName.Contains(query) || m.LastName.Contains(query))
            .Take(5)
            .Select(m => new MasterLookupResult(m.Id, $"{m.LastName} {m.FirstName}"))
            .ToListAsync();
    }
}