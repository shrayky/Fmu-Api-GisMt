using CSharpFunctionalExtensions;
using Domain.GisMt.Models;

namespace Domain.GisMt.Interfaces;

/// <summary>
/// Загрузка товарных групп организации из ГИС МТ.
/// </summary>
public interface IGisMtProductGroupsService
{
    /// <summary>
    /// Загружает товарные группы и отправляет их в Central.
    /// </summary>
    Task<Result> Refresh(GisMtOperationJob job, CancellationToken cancellationToken = default);

    /// <summary>
    /// Загружает товарные группы без callback.
    /// </summary>
    Task<Result<IReadOnlyList<string>>> LoadGroups(string token, string inn, CancellationToken cancellationToken = default);
}
