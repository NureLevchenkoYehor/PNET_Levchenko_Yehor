using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace NetLab.Web.Services;

public class MasterSession(ProtectedLocalStorage localStorage, ILogger<MasterService> logger)
{
    private readonly ProtectedLocalStorage _localStorage = localStorage;
    private readonly ILogger<MasterService> _logger = logger;

    public Guid? MasterId { get; private set; }
    public string MasterName { get; private set; } = string.Empty;
    public bool IsMasterSelected => MasterId.HasValue;

    // Метод для відновлення сесії (викликатиметься при старті сторінки)
    public async Task InitializeAsync()
    {
        try
        {
            var idResult = await _localStorage.GetAsync<Guid>("master_id");
            var nameResult = await _localStorage.GetAsync<string>("master_name");

            if (idResult.Success && nameResult.Success)
            {
                MasterId = idResult.Value;
                MasterName = nameResult.Value ?? string.Empty;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "");
        }
    }

    public async Task LogInAsync(Guid id, string name)
    {
        MasterId = id;
        MasterName = name;

        await _localStorage.SetAsync("master_id", id);
        await _localStorage.SetAsync("master_name", name);
    }

    public async Task LogOutAsync()
    {
        MasterId = null;
        MasterName = string.Empty;

        await _localStorage.DeleteAsync("master_id");
        await _localStorage.DeleteAsync("master_name");
    }
}