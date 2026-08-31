using CSharpFunctionalExtensions;
using Domain.GisMt.Models;

namespace Domain.GisMt.Interfaces;

/// <summary>
/// Загрузка сведений о КИ через cises/info.
/// </summary>
public interface IGisMtCisInfoLoader
{
    /// <summary>
    /// Запрашивает cises/info пачками и возвращает DTO марок.
    /// </summary>
    Task<Result<List<GisMtMarkDto>>> LoadMarks(
        string token,
        string productGroup,
        IReadOnlyList<string> cises,
        string organisationInn,
        string sourceDocumentId,
        CancellationToken cancellationToken = default);
}
