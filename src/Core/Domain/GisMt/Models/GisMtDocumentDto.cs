using System.Text.Json.Serialization;

namespace Domain.GisMt.Models;

/// <summary>
/// Входящий документ ГИС МТ для передачи в Central.
/// </summary>
public class GisMtDocumentDto
{
    [JsonPropertyName("number")]
    public string Number { get; set; } = string.Empty;

    [JsonPropertyName("docDate")]
    public DateTime DocDate { get; set; }

    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("senderInn")]
    public string SenderInn { get; set; } = string.Empty;

    [JsonPropertyName("receiverInn")]
    public string ReceiverInn { get; set; } = string.Empty;

    [JsonPropertyName("productGroup")]
    public string ProductGroup { get; set; } = string.Empty;

    [JsonPropertyName("organisationInn")]
    public string OrganisationInn { get; set; } = string.Empty;

    [JsonPropertyName("marksCount")]
    public int MarksCount { get; set; }
}
