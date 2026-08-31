using CSharpFunctionalExtensions;
using Domain.GisMt.Interfaces;
using Domain.GisMt.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Shared.Attributes;

namespace Application.GisMt;

/// <summary>
/// Загрузка товарных групп организации из ГИС МТ.
/// </summary>
[AutoRegisterService(ServiceLifetime.Scoped)]
public class GisMtProductGroupsService(
    ILogger<GisMtProductGroupsService> logger,
    IGisMtParticipantsClient participantsClient,
    IGisMtCallbackClient callbackClient) : IGisMtProductGroupsService
{
    /// <summary>
    /// Загружает товарные группы и отправляет их в Central.
    /// </summary>
    public async Task<Result> Refresh(GisMtOperationJob job, CancellationToken cancellationToken = default)
    {
        try
        {
            var groups = await LoadGroups(job.Token, job.Inn, cancellationToken);
            if (groups.IsFailure)
            {
                await callbackClient.Send(
                    job.CallbackUrl,
                    GisMtCallbackFactory.ProductGroups(job.Inn, [], true, [groups.Error]),
                    cancellationToken);
                return Result.Failure(groups.Error);
            }

            var send = await callbackClient.Send(
                job.CallbackUrl,
                GisMtCallbackFactory.ProductGroups(job.Inn, groups.Value, true),
                cancellationToken);

            return send.IsFailure ? Result.Failure(send.Error) : Result.Success();
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка обновления товарных групп для {Inn}", job.Inn);
            await callbackClient.Send(
                job.CallbackUrl,
                GisMtCallbackFactory.ProductGroups(job.Inn, [], true, [ex.Message]),
                cancellationToken);
            return Result.Failure(ex.Message);
        }
    }

    /// <summary>
    /// Загружает товарные группы без callback.
    /// </summary>
    public async Task<Result<IReadOnlyList<string>>> LoadGroups(
        string token,
        string inn,
        CancellationToken cancellationToken = default)
    {
        var participants = await participantsClient.ParticipantsInfo(token, inn, cancellationToken);
        if (participants.IsFailure)
            return Result.Failure<IReadOnlyList<string>>(participants.Error);

        var groups = participants.Value
            .SelectMany(p => p.ProductGroups)
            .Where(g => !string.IsNullOrWhiteSpace(g))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (groups.Count == 0)
            return Result.Failure<IReadOnlyList<string>>($"Для ИНН {inn} не найдены товарные группы");

        logger.LogInformation("Для {Inn} получены товарные группы: {Groups}", inn, string.Join(", ", groups));
        return Result.Success<IReadOnlyList<string>>(groups);
    }
}
