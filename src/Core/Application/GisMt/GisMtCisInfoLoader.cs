using CSharpFunctionalExtensions;
using Domain.GisMt;
using Domain.GisMt.Interfaces;
using Domain.GisMt.Models;
using Microsoft.Extensions.DependencyInjection;
using Shared.Attributes;

namespace Application.GisMt;

/// <summary>
/// Загрузка сведений о КИ из cises/info без сохранения.
/// </summary>
[AutoRegisterService(ServiceLifetime.Scoped)]
public class GisMtCisInfoLoader(IGisMtCisesClient cisesClient) : IGisMtCisInfoLoader
{
    public const int BatchSize = 1000;

    /// <summary>
    /// Запрашивает cises/info пачками и возвращает DTO марок.
    /// </summary>
    public async Task<Result<List<GisMtMarkDto>>> LoadMarks(
        string token,
        string productGroup,
        IReadOnlyList<string> cises,
        string organisationInn,
        string sourceDocumentId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var marks = new List<GisMtMarkDto>();

            foreach (var batch in cises.Chunk(BatchSize))
            {
                var loaded = await LoadBatch(
                    token,
                    productGroup,
                    batch.ToList(),
                    organisationInn,
                    sourceDocumentId,
                    cancellationToken);

                if (loaded.IsFailure)
                    return loaded;

                marks.AddRange(loaded.Value);
            }

            return Result.Success(marks);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            return Result.Failure<List<GisMtMarkDto>>(ex.Message);
        }
    }

    private async Task<Result<List<GisMtMarkDto>>> LoadBatch(
        string token,
        string productGroup,
        List<string> cises,
        string organisationInn,
        string sourceDocumentId,
        CancellationToken cancellationToken)
    {
        var cisInfo = await cisesClient.CisesInfo(token, cises, productGroup, cancellationToken);
        if (cisInfo.IsFailure)
            return Result.Failure<List<GisMtMarkDto>>(cisInfo.Error);

        var loadedAt = DateTime.UtcNow;
        var entities = new List<GisMtMarkDto>();

        foreach (var responseItem in cisInfo.Value)
        {
            if (responseItem.CisInfo is null || !string.IsNullOrEmpty(responseItem.ErrorCode))
                continue;

            entities.Add(GisMtMarkMapper.FromCisInfo(
                responseItem.CisInfo,
                organisationInn,
                sourceDocumentId,
                loadedAt));
        }

        return Result.Success(
            entities
                .GroupBy(e => e.Id)
                .Select(g => g.Last())
                .ToList());
    }
}
