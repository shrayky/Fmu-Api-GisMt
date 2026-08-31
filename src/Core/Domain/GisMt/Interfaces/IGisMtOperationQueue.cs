using Domain.GisMt.Models;

namespace Domain.GisMt.Interfaces;

/// <summary>
/// Очередь заданий операций ГИС МТ.
/// </summary>
public interface IGisMtOperationQueue
{
    /// <summary>
    /// Ставит задание в очередь.
    /// </summary>
    ValueTask Enqueue(GisMtOperationJob job, CancellationToken cancellationToken = default);

    /// <summary>
    /// Читает задания по мере поступления.
    /// </summary>
    IAsyncEnumerable<GisMtOperationJob> ReadAllAsync(CancellationToken cancellationToken);
}
