using Domain.GisMt.Models;

namespace Domain.GisMt.Interfaces;

/// <summary>
/// Выполнение задания операции ГИС МТ.
/// </summary>
public interface IGisMtOperationDispatcher
{
    /// <summary>
    /// Запускает операцию по виду задания.
    /// </summary>
    Task Execute(GisMtOperationJob job, CancellationToken cancellationToken);
}
