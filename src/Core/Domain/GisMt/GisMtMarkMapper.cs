using Domain.GisMt.Models;

namespace Domain.GisMt;

/// <summary>
/// Маппинг ответа cises/info в DTO марки для Central.
/// </summary>
public static class GisMtMarkMapper
{
    private static readonly HashSet<string> SoldStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "RETIRED",
        "WRITTEN_OFF"
    };

    /// <summary>
    /// Создаёт DTO марки из ответа TrueAPI.
    /// </summary>
    public static GisMtMarkDto FromCisInfo(
        CisInfoData info,
        string organisationInn,
        string sourceDocumentId,
        DateTime infoLoadedAtUtc)
    {
        var cis = !string.IsNullOrWhiteSpace(info.Cis) ? info.Cis! : info.RequestedCis ?? string.Empty;
        var gtin = info.Gtin ?? string.Empty;
        var sgtin = !string.IsNullOrWhiteSpace(info.PrintView)
            ? info.PrintView!
            : GisMtSgtinCalculator.Calculate(cis, gtin);

        return new GisMtMarkDto
        {
            Id = sgtin,
            SGtin = sgtin,
            Cis = cis,
            Gtin = gtin,
            OwnerInn = info.OwnerInn ?? string.Empty,
            OwnerName = info.OwnerName ?? string.Empty,
            ProducerInn = info.ProducerInn ?? string.Empty,
            Status = info.Status ?? string.Empty,
            Sold = IsSold(info),
            ExpireDate = ParseExpireDate(info),
            ProductGroup = info.ProductGroup ?? string.Empty,
            ProductGroupId = info.ProductGroupId,
            SourceDocumentId = sourceDocumentId,
            OrganisationInn = organisationInn,
            InfoLoadedAt = infoLoadedAtUtc
        };
    }

    /// <summary>
    /// Определяет признак продажи/выбытия по статусу КИ.
    /// </summary>
    public static bool IsSold(CisInfoData info)
    {
        if (info.MarkWithdraw)
            return true;

        if (string.IsNullOrWhiteSpace(info.Status))
            return false;

        return SoldStatuses.Contains(info.Status);
    }

    private static DateTime? ParseExpireDate(CisInfoData info)
    {
        if (info.ExpireDate.HasValue)
            return info.ExpireDate;

        if (string.IsNullOrWhiteSpace(info.ExpirationDate))
            return null;

        if (DateTime.TryParse(info.ExpirationDate, out var parsed))
            return DateTime.SpecifyKind(parsed, DateTimeKind.Utc);

        if (long.TryParse(info.ExpirationDate, out var unix) && unix > 0)
            return DateTimeOffset.FromUnixTimeSeconds(unix).UtcDateTime;

        return null;
    }
}
