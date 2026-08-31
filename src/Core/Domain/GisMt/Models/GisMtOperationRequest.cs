using System.Text.Json.Serialization;

namespace Domain.GisMt.Models;

/// <summary>
/// Задание на операцию ГИС МТ от Central.
/// </summary>
public class GisMtOperationRequest
{
    [JsonPropertyName("inn")]
    public string Inn { get; set; } = string.Empty;

    [JsonPropertyName("token")]
    public string Token { get; set; } = string.Empty;

    [JsonPropertyName("callbackUrl")]
    public string CallbackUrl { get; set; } = string.Empty;

    [JsonPropertyName("productGroups")]
    public List<string> ProductGroups { get; set; } = [];

    [JsonPropertyName("dateFrom")]
    public DateTime? DateFrom { get; set; }

    [JsonPropertyName("dateTo")]
    public DateTime? DateTo { get; set; }
}
