using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Architecture.WebApi.Providers.Hosting.Privileges;

public class PrivilegeHostService : IHostedService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<PrivilegeHostService> _logger;

    public PrivilegeHostService(IServiceScopeFactory scopeFactory,
        ILogger<PrivilegeHostService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var sync = scope.ServiceProvider.GetRequiredService<PrivilegeSyncService>();
            await sync.SyncAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            // decide: swallow (app still starts) or rethrow (fail fast)
            _logger.LogError(ex, "Privilege synchronization failed");
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
