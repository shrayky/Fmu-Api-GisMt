using CSharpFunctionalExtensions;
using Domain.GisMt.Models;

namespace Domain.GisMt.Interfaces;

/// <summary>
/// Синхронизация входящих документов УПД/УКД из ГИС МТ.
/// </summary>
public interface IGisMtDocumentsSyncService
{
    /// <summary>
    /// Загружает входящие документы за период и отправляет их в Central.
    /// </summary>
    Task<Result> Sync(GisMtOperationJob job, CancellationToken cancellationToken = default);
}
