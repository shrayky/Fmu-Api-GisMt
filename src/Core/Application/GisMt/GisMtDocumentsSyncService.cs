using CSharpFunctionalExtensions;
using Domain.GisMt;
using Domain.GisMt.Interfaces;
using Domain.GisMt.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Shared.Attributes;

namespace Application.GisMt;

/// <summary>
/// Синхронизация входящих документов УПД/УКД из ГИС МТ.
/// </summary>
[AutoRegisterService(ServiceLifetime.Scoped)]
public class GisMtDocumentsSyncService(
    ILogger<GisMtDocumentsSyncService> logger,
    IGisMtDocumentsClient documentsClient,
    IGisMtProductGroupsService productGroupsService,
    IGisMtCisInfoLoader cisInfoLoader,
    IGisMtCallbackClient callbackClient) : IGisMtDocumentsSyncService
{
    /// <summary>
    /// Загружает входящие документы за период и отправляет их в Central.
    /// </summary>
    public async Task<Result> Sync(GisMtOperationJob job, CancellationToken cancellationToken = default)
    {
        var errors = new List<string>();
        var documentsLoaded = 0;
        var marksSaved = 0;

        try
        {
            var periodEnd = job.DateTo?.ToUniversalTime() ?? DateTime.UtcNow;
            var periodStart = job.DateFrom?.ToUniversalTime() ?? periodEnd.Date;

            var groups = await ResolveProductGroups(job, cancellationToken);
            if (groups.IsFailure)
            {
                await SendFinal(job, 0, 0, [groups.Error], cancellationToken);
                return Result.Failure(groups.Error);
            }

            foreach (var productGroup in groups.Value)
            {
                if (cancellationToken.IsCancellationRequested)
                    break;

                var syncGroup = await SyncProductGroup(
                    job,
                    productGroup,
                    periodStart,
                    periodEnd,
                    cancellationToken);

                documentsLoaded += syncGroup.DocumentsLoaded;
                marksSaved += syncGroup.MarksSaved;
                errors.AddRange(syncGroup.Errors);

                if (syncGroup.CallbackFailed)
                {
                    await SendFinal(job, marksSaved, documentsLoaded, errors, cancellationToken);
                    return Result.Failure(syncGroup.Errors[0]);
                }
            }

            await SendFinal(job, marksSaved, documentsLoaded, errors, cancellationToken);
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
            logger.LogError(ex, "Ошибка синхронизации входящих документов ГИС МТ для {Inn}", job.Inn);
            errors.Add(ex.Message);
            await SendFinal(job, marksSaved, documentsLoaded, errors, cancellationToken);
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

    private async Task<(int DocumentsLoaded, int MarksSaved, List<string> Errors, bool CallbackFailed)> SyncProductGroup(
        GisMtOperationJob job,
        string productGroup,
        DateTime periodStart,
        DateTime periodEnd,
        CancellationToken cancellationToken)
    {
        var errors = new List<string>();
        var documentsLoaded = 0;
        var marksSaved = 0;
        string? did = null;
        string? orderedColumnValue = null;
        var hasNext = true;

        while (hasNext && !cancellationToken.IsCancellationRequested)
        {
            var listResult = await documentsClient.DocumentList(
                job.Token,
                productGroup,
                job.Inn,
                periodStart,
                periodEnd,
                GisMtDocumentTypes.UpdUkd,
                did,
                orderedColumnValue,
                cancellationToken);

            if (listResult.IsFailure)
            {
                errors.Add($"doc/list pg={productGroup}: {listResult.Error}");
                break;
            }

            var page = listResult.Value;
            var incoming = page.Results.Where(x => x.Input).ToList();

            foreach (var item in incoming)
            {
                if (cancellationToken.IsCancellationRequested)
                    break;

                var process = await ProcessDocument(job, productGroup, item, cancellationToken);
                if (process.IsFailure)
                {
                    errors.Add($"{item.Number}: {process.Error}");
                    if (process.Error.StartsWith("callback:", StringComparison.Ordinal))
                        return (documentsLoaded, marksSaved, errors, true);

                    continue;
                }

                documentsLoaded++;
                marksSaved += process.Value;
            }

            hasNext = page.NextPage && page.Results.Count > 0;
            if (hasNext)
            {
                var last = page.Results[^1];
                did = last.Number;
                orderedColumnValue = (last.DocDate ?? last.ReceivedAt ?? periodStart)
                    .ToUniversalTime()
                    .ToString("yyyy-MM-ddTHH:mm:ss.fff'Z'");
            }
        }

        return (documentsLoaded, marksSaved, errors, false);
    }

    private async Task<Result<int>> ProcessDocument(
        GisMtOperationJob job,
        string productGroup,
        GisMtDocListItem item,
        CancellationToken cancellationToken)
    {
        var infoResult = await documentsClient.DocumentInfo(
            job.Token,
            item.Number,
            productGroup,
            cancellationToken);

        if (infoResult.IsFailure)
            return Result.Failure<int>(infoResult.Error);

        var cises = GisMtCisExtractor.Extract(infoResult.Value);
        var marks = await cisInfoLoader.LoadMarks(
            job.Token,
            productGroup,
            cises,
            job.Inn,
            item.Number,
            cancellationToken);

        if (marks.IsFailure)
            return Result.Failure<int>(marks.Error);

        var document = new GisMtDocumentDto
        {
            Number = item.Number,
            DocDate = item.DocDate ?? DateTime.UtcNow,
            Type = item.Type,
            Status = item.Status,
            SenderInn = item.SenderInn ?? string.Empty,
            ReceiverInn = item.ReceiverInn ?? job.Inn,
            ProductGroup = string.IsNullOrWhiteSpace(item.ProductGroup) ? productGroup : item.ProductGroup,
            OrganisationInn = job.Inn,
            MarksCount = marks.Value.Count
        };

        var send = await callbackClient.Send(
            job.CallbackUrl,
            GisMtCallbackFactory.Document(job.Inn, document, marks.Value),
            cancellationToken);

        if (send.IsFailure)
            return Result.Failure<int>($"callback: {send.Error}");

        return Result.Success(marks.Value.Count);
    }

    private Task<Result> SendFinal(
        GisMtOperationJob job,
        int marksSaved,
        int documentsLoaded,
        IReadOnlyList<string> errors,
        CancellationToken cancellationToken)
        => callbackClient.Send(
            job.CallbackUrl,
            GisMtCallbackFactory.Final(
                job.Inn,
                GisMtCallbackOperations.Documents,
                marksSaved,
                documentsLoaded,
                errors),
            cancellationToken);
}
