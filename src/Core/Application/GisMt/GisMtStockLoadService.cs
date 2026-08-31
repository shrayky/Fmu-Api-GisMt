using CSharpFunctionalExtensions;
using Domain.GisMt;
using Domain.GisMt.Interfaces;
using Domain.GisMt.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Shared.Attributes;

namespace Application.GisMt;

/// <summary>
/// Загрузка остатка марок из ГИС МТ.
/// </summary>
[AutoRegisterService(ServiceLifetime.Scoped)]
public class GisMtStockLoadService(
    ILogger<GisMtStockLoadService> logger,
    IGisMtCisesClient cisesClient,
    IGisMtProductGroupsService productGroupsService,
    IGisMtCisInfoLoader cisInfoLoader,
    IGisMtCallbackClient callbackClient) : IGisMtStockLoadService
{
    private const int SearchPageSize = 1000;
    private const string IntroducedStatus = "INTRODUCED";
    private const string StockSourceId = "stock";

    /// <summary>
    /// Загружает марки со статусом INTRODUCED и отправляет пачками в Central.
    /// </summary>
    public async Task<Result> Load(GisMtOperationJob job, CancellationToken cancellationToken = default)
    {
        var errors = new List<string>();
        var marksSaved = 0;

        try
        {
            var groups = await ResolveProductGroups(job, cancellationToken);
            if (groups.IsFailure)
            {
                await SendFinal(job, 0, [groups.Error], cancellationToken);
                return Result.Failure(groups.Error);
            }

            foreach (var productGroup in groups.Value)
            {
                if (cancellationToken.IsCancellationRequested)
                    break;

                var loadGroup = await LoadForProductGroup(job, productGroup, cancellationToken);
                marksSaved += loadGroup.MarksSaved;
                errors.AddRange(loadGroup.Errors);

                if (loadGroup.CallbackFailed)
                {
                    await SendFinal(job, marksSaved, errors, cancellationToken);
                    return Result.Failure(loadGroup.Errors[0]);
                }
            }

            await SendFinal(job, marksSaved, errors, cancellationToken);
            return errors.Count == 0
                ? Result.Success()
                : Result.Failure(string.Join("; ", errors));
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка загрузки остатка марок для {Inn}", job.Inn);
            errors.Add(ex.Message);
            await SendFinal(job, marksSaved, errors, cancellationToken);
            return Result.Failure(ex.Message);
        }
    }

    private async Task<Result<IReadOnlyList<string>>> ResolveProductGroups(
        GisMtOperationJob job,
        CancellationToken cancellationToken)
    {
        if (job.ProductGroups.Count > 0)
            return Result.Success(job.ProductGroups);

        var loaded = await productGroupsService.LoadGroups(job.Token, job.Inn, cancellationToken);
        if (loaded.IsFailure)
            return loaded;

        var send = await callbackClient.Send(
            job.CallbackUrl,
            GisMtCallbackFactory.ProductGroups(job.Inn, loaded.Value, false),
            cancellationToken);

        if (send.IsFailure)
            return Result.Failure<IReadOnlyList<string>>(send.Error);

        return loaded;
    }

    private async Task<(int MarksSaved, List<string> Errors, bool CallbackFailed)> LoadForProductGroup(
        GisMtOperationJob job,
        string productGroup,
        CancellationToken cancellationToken)
    {
        var errors = new List<string>();
        var marksSaved = 0;
        string? lastEmissionDate = null;
        string? lastSgtin = null;
        var isLastPage = false;

        while (!isLastPage && !cancellationToken.IsCancellationRequested)
        {
            var request = new CisSearchRequest
            {
                Filter = new CisSearchFilter
                {
                    States = [new CisSearchState { Status = IntroducedStatus }],
                    ProductGroups = [productGroup]
                },
                Pagination = new CisSearchPagination
                {
                    PerPage = SearchPageSize,
                    LastEmissionDate = lastEmissionDate,
                    Sgtin = lastSgtin,
                    Direction = 0
                }
            };

            var search = await cisesClient.SearchCises(job.Token, request, cancellationToken);
            if (search.IsFailure)
            {
                errors.Add($"cises/search pg={productGroup}: {search.Error}");
                break;
            }

            var page = search.Value;
            isLastPage = page.IsLastPage || page.Result.Count == 0;

            var cises = page.Result
                .Select(x => x.Cis ?? x.Sgtin)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x!)
                .Distinct()
                .ToList();

            if (cises.Count > 0)
            {
                var marks = await cisInfoLoader.LoadMarks(
                    job.Token,
                    productGroup,
                    cises,
                    job.Inn,
                    StockSourceId,
                    cancellationToken);

                if (marks.IsFailure)
                {
                    errors.Add(marks.Error);
                }
                else if (marks.Value.Count > 0)
                {
                    var send = await callbackClient.Send(
                        job.CallbackUrl,
                        GisMtCallbackFactory.Marks(job.Inn, GisMtCallbackOperations.Stock, marks.Value, false),
                        cancellationToken);

                    if (send.IsFailure)
                    {
                        errors.Add(send.Error);
                        return (marksSaved, errors, true);
                    }

                    marksSaved += marks.Value.Count;
                }
            }

            if (page.Result.Count > 0)
            {
                var last = page.Result[^1];
                lastEmissionDate = last.EmissionDate?.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.fff'Z'");
                lastSgtin = last.Sgtin ?? last.Cis;
            }
        }

        return (marksSaved, errors, false);
    }

    private Task<Result> SendFinal(
        GisMtOperationJob job,
        int marksSaved,
        IReadOnlyList<string> errors,
        CancellationToken cancellationToken)
        => callbackClient.Send(
            job.CallbackUrl,
            GisMtCallbackFactory.Final(job.Inn, GisMtCallbackOperations.Stock, marksSaved, 0, errors),
            cancellationToken);
}
