using Domain.GisMt;
using Domain.GisMt.Interfaces;
using Domain.GisMt.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Shared.Attributes;

namespace Application.GisMt;

/// <summary>
/// Выбор и запуск операции ГИС МТ по заданию.
/// </summary>
[AutoRegisterService(ServiceLifetime.Scoped)]
public class GisMtOperationDispatcher(
    ILogger<GisMtOperationDispatcher> logger,
    IGisMtProductGroupsService productGroupsService,
    IGisMtStockLoadService stockLoadService,
    IGisMtDocumentsSyncService documentsSyncService,
    IGisMtCallbackClient callbackClient) : IGisMtOperationDispatcher
{
    /// <summary>
    /// Запускает операцию по виду задания.
    /// </summary>
    public async Task Execute(GisMtOperationJob job, CancellationToken cancellationToken)
    {
        try
        {
            var result = job.Kind switch
            {
                GisMtOperationKind.ProductGroups => await productGroupsService.Refresh(job, cancellationToken),
                GisMtOperationKind.Stock => await stockLoadService.Load(job, cancellationToken),
                GisMtOperationKind.Documents => await documentsSyncService.Sync(job, cancellationToken),
                _ => throw new ArgumentOutOfRangeException(nameof(job.Kind), job.Kind, "Неизвестная операция ГИС МТ")
            };

            if (result.IsFailure)
                logger.LogWarning("Операция {Kind} для {Inn} завершилась ошибкой: {Error}", job.Kind, job.Inn, result.Error);
            else
                logger.LogInformation("Операция {Kind} для {Inn} выполнена", job.Kind, job.Inn);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Необработанная ошибка операции {Kind} для {Inn}", job.Kind, job.Inn);
            await callbackClient.Send(
                job.CallbackUrl,
                GisMtCallbackFactory.Final(job.Inn, OperationName(job.Kind), 0, 0, [ex.Message]),
                cancellationToken);
        }
    }

    private static string OperationName(GisMtOperationKind kind) => kind switch
    {
        GisMtOperationKind.ProductGroups => GisMtCallbackOperations.ProductGroups,
        GisMtOperationKind.Stock => GisMtCallbackOperations.Stock,
        GisMtOperationKind.Documents => GisMtCallbackOperations.Documents,
        _ => kind.ToString()
    };
}
