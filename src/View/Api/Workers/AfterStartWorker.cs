using Domain.AppState.Interfaces;
using Domain.Configuration.Interfaces;

namespace Api.Workers;

public class AfterStartWorker(IServiceScopeFactory _scopeFactory, ILogger<AfterStartWorker> logger, IApplicationState applicationState) : BackgroundService
{
    private readonly ILogger<AfterStartWorker> _logger = logger;
    private readonly IApplicationState _applicationState = applicationState;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogWarning("Служба запущена");

        using var scope = _scopeFactory.CreateScope();
        var parametersService = scope.ServiceProvider.GetRequiredService<IParametersService>();
        await parametersService.Current();

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);

            CheckRestartApplication();
        }
    }
    
    private void CheckRestartApplication()
    {
        if (!_applicationState.NeedRestart())
            return;
        
        _logger.LogWarning("Будет произведен перезапуск приложения из-за изменения настроек.");
                
        Environment.Exit(0);
    }   
}
