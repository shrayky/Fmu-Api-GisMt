using CSharpFunctionalExtensions;
using Domain.GisMt.Models;

namespace Domain.GisMt.Interfaces;

/// <summary>
/// Отправка результатов операций в fmu-api-central.
/// </summary>
public interface IGisMtCallbackClient
{
    /// <summary>
    /// Передаёт пакет данных на callbackUrl.
    /// </summary>
    Task<Result> Send(string callbackUrl, GisMtCallbackPayload payload, CancellationToken cancellationToken = default);
}
