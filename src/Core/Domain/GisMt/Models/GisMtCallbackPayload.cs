using System.Text.Json.Serialization;

namespace Domain.GisMt.Models;

/// <summary>
/// Пакет результата операции ГИС МТ для Central.
/// </summary>
public class GisMtCallbackPayload
{
    [JsonPropertyName("operation")]
    public string Operation { get; set; } = string.Empty;

    [JsonPropertyName("inn")]
    public string Inn { get; set; } = string.Empty;

    [JsonPropertyName("isFinal")]
    public bool IsFinal { get; set; }

    [JsonPropertyName("productGroups")]
    public List<string>? ProductGroups { get; set; }

    [JsonPropertyName("document")]
    public GisMtDocumentDto? Document { get; set; }

    [JsonPropertyName("marks")]
    public List<GisMtMarkDto>? Marks { get; set; }

    [JsonPropertyName("marksSaved")]
    public int? MarksSaved { get; set; }

    [JsonPropertyName("documentsLoaded")]
    public int? DocumentsLoaded { get; set; }

    [JsonPropertyName("errors")]
    public List<string> Errors { get; set; } = [];
}
