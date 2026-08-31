using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using CSharpFunctionalExtensions;
using CentralCallback;
using Domain.GisMt.Interfaces;
using Domain.GisMt.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Shared.Attributes;

namespace CentralCallback.Services;

/// <summary>
/// Отправка результатов операций ГИС МТ в fmu-api-central.
/// </summary>
[AutoRegisterService(ServiceLifetime.Scoped)]
public class CentralCallbackClient(
    ILogger<CentralCallbackClient> logger,
    IHttpClientFactory httpClientFactory) : IGisMtCallbackClient
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    /// <summary>
    /// Передаёт пакет данных на callbackUrl.
    /// </summary>
    public async Task<Result> Send(
        string callbackUrl,
        GisMtCallbackPayload payload,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(callbackUrl))
                return Result.Failure("Не задан callbackUrl");

            using var client = httpClientFactory.CreateClient(CentralCallbackRegistrationExtension.HttpClientName);
            using var response = await client.PostAsJsonAsync(callbackUrl, payload, JsonOptions, cancellationToken);

            if (response.IsSuccessStatusCode)
                return Result.Success();

            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            return Result.Failure($"callback HTTP {(int)response.StatusCode}: {body}");
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка callback в Central: {Url}", callbackUrl);
            return Result.Failure(ex.Message);
        }
    }
}
