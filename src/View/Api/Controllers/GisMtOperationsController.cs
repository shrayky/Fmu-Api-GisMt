using Domain.GisMt;
using Domain.GisMt.Interfaces;
using Domain.GisMt.Models;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("api/gismt")]
[ApiController]
public class GisMtOperationsController(IGisMtOperationQueue queue) : ControllerBase
{
    /// <summary>
    /// Ставит в очередь загрузку товарных групп организации.
    /// </summary>
    [HttpPost("product-groups")]
    public Task<IActionResult> ProductGroups([FromBody] GisMtOperationRequest request, CancellationToken cancellationToken)
        => Enqueue(GisMtOperationKind.ProductGroups, request, cancellationToken);

    /// <summary>
    /// Ставит в очередь загрузку остатков марок.
    /// </summary>
    [HttpPost("stock")]
    public Task<IActionResult> Stock([FromBody] GisMtOperationRequest request, CancellationToken cancellationToken)
        => Enqueue(GisMtOperationKind.Stock, request, cancellationToken);

    /// <summary>
    /// Ставит в очередь синхронизацию входящих документов.
    /// </summary>
    [HttpPost("documents")]
    public Task<IActionResult> Documents([FromBody] GisMtOperationRequest request, CancellationToken cancellationToken)
        => Enqueue(GisMtOperationKind.Documents, request, cancellationToken);

    private async Task<IActionResult> Enqueue(
        GisMtOperationKind kind,
        GisMtOperationRequest request,
        CancellationToken cancellationToken)
    {
        var error = Validate(request);
        if (error is not null)
            return BadRequest(new { error });

        var job = new GisMtOperationJob(
            kind,
            request.Inn.Trim(),
            request.Token.Trim(),
            request.CallbackUrl.Trim(),
            request.ProductGroups
                .Where(g => !string.IsNullOrWhiteSpace(g))
                .Select(g => g.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList(),
            request.DateFrom,
            request.DateTo);

        await queue.Enqueue(job, cancellationToken);

        return Accepted(new { accepted = true, operation = OperationName(kind), inn = job.Inn });
    }

    private static string? Validate(GisMtOperationRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Inn))
            return "Параметр inn обязателен";

        if (string.IsNullOrWhiteSpace(request.Token))
            return "Параметр token обязателен";

        if (string.IsNullOrWhiteSpace(request.CallbackUrl))
            return "Параметр callbackUrl обязателен";

        if (!Uri.TryCreate(request.CallbackUrl, UriKind.Absolute, out var uri)
            || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            return "callbackUrl должен быть абсолютным http(s) адресом";

        return null;
    }

    private static string OperationName(GisMtOperationKind kind) => kind switch
    {
        GisMtOperationKind.ProductGroups => GisMtCallbackOperations.ProductGroups,
        GisMtOperationKind.Stock => GisMtCallbackOperations.Stock,
        GisMtOperationKind.Documents => GisMtCallbackOperations.Documents,
        _ => kind.ToString()
    };
}
