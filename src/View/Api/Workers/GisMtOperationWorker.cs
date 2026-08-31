using Domain.GisMt.Interfaces;

namespace Api.Workers;

/// <summary>
/// Фоновый разбор очереди операций ГИС МТ.
/// </summary>
public class GisMtOperationWorker(
    ILogger<GisMtOperationWorker> logger,
    IGisMtOperationQueue queue,
    IServiceScopeFactory scopeFactory) : BackgroundService
{
    /// <summary>
    /// Читает задания из очереди и выполняет их.
    /// </summary>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var job in queue.ReadAllAsync(stoppingToken))
        {
            try
            {
                using var scope = scopeFactory.CreateScope();
                var dispatcher = scope.ServiceProvider.GetRequiredService<IGisMtOperationDispatcher>();
                await dispatcher.Execute(job, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ошибка выполнения операции {Kind} для {Inn}", job.Kind, job.Inn);
            }
        }
    }
}
