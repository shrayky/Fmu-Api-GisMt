using CSharpFunctionalExtensions;
using Domain.GisMt.Models;

namespace Domain.GisMt.Interfaces;

/// <summary>
/// Загрузка остатка марок из ГИС МТ.
/// </summary>
public interface IGisMtStockLoadService
{
    /// <summary>
    /// Загружает марки со статусом INTRODUCED и отправляет пачками в Central.
    /// </summary>
    Task<Result> Load(GisMtOperationJob job, CancellationToken cancellationToken = default);
}
