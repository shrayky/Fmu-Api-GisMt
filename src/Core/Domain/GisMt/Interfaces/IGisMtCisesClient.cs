using CSharpFunctionalExtensions;
using Domain.GisMt.Models;

namespace Domain.GisMt.Interfaces;

/// <summary>
/// HTTP-клиент TrueAPI для сведений о КИ.
/// </summary>
public interface IGisMtCisesClient
{
    /// <summary>
    /// Получает общедоступную информацию о КИ.
    /// </summary>
    Task<Result<List<CisInfoResponseItem>>> CisesInfo(
        string token,
        IReadOnlyList<string> cises,
        string? productGroup,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Ищет КИ по фильтрам (остаток / статусы).
    /// </summary>
    Task<Result<CisSearchResponse>> SearchCises(
        string token,
        CisSearchRequest request,
        CancellationToken cancellationToken = default);
}
