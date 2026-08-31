using System.Text.Json.Serialization;

namespace Domain.GisMt.Models;

/// <summary>
/// Марка остатка для передачи в Central.
/// </summary>
public class GisMtMarkDto
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("sGtin")]
    public string SGtin { get; set; } = string.Empty;

    [JsonPropertyName("cis")]
    public string Cis { get; set; } = string.Empty;

    [JsonPropertyName("gtin")]
    public string Gtin { get; set; } = string.Empty;

    [JsonPropertyName("ownerInn")]
    public string OwnerInn { get; set; } = string.Empty;

    [JsonPropertyName("ownerName")]
    public string OwnerName { get; set; } = string.Empty;

    [JsonPropertyName("producerInn")]
    public string ProducerInn { get; set; } = string.Empty;

    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("sold")]
    public bool Sold { get; set; }

    [JsonPropertyName("expireDate")]
    public DateTime? ExpireDate { get; set; }

    [JsonPropertyName("productGroup")]
    public string ProductGroup { get; set; } = string.Empty;

    [JsonPropertyName("productGroupId")]
    public int ProductGroupId { get; set; }

    [JsonPropertyName("sourceDocumentId")]
    public string SourceDocumentId { get; set; } = string.Empty;

    [JsonPropertyName("organisationInn")]
    public string OrganisationInn { get; set; } = string.Empty;

    [JsonPropertyName("infoLoadedAt")]
    public DateTime InfoLoadedAt { get; set; }
}
