using Domain.GisMt;
using Domain.GisMt.Models;

namespace Application.GisMt;

/// <summary>
/// Сборка пакетов callback для Central.
/// </summary>
internal static class GisMtCallbackFactory
{
    public static GisMtCallbackPayload ProductGroups(
        string inn,
        IReadOnlyList<string> groups,
        bool isFinal,
        IReadOnlyList<string>? errors = null)
        => new()
        {
            Operation = GisMtCallbackOperations.ProductGroups,
            Inn = inn,
            IsFinal = isFinal,
            ProductGroups = groups.ToList(),
            Errors = errors?.ToList() ?? []
        };

    public static GisMtCallbackPayload Marks(
        string inn,
        string operation,
        IReadOnlyList<GisMtMarkDto> marks,
        bool isFinal)
        => new()
        {
            Operation = operation,
            Inn = inn,
            IsFinal = isFinal,
            Marks = marks.ToList()
        };

    public static GisMtCallbackPayload Document(
        string inn,
        GisMtDocumentDto document,
        IReadOnlyList<GisMtMarkDto> marks)
        => new()
        {
            Operation = GisMtCallbackOperations.Documents,
            Inn = inn,
            IsFinal = false,
            Document = document,
            Marks = marks.ToList()
        };
    
    public static GisMtCallbackPayload Final(
        string inn,
        string operation,
        int marksSaved,
        int documentsLoaded,
        IReadOnlyList<string> errors)
        => new()
        {
            Operation = operation,
            Inn = inn,
            IsFinal = true,
            MarksSaved = marksSaved,
            DocumentsLoaded = documentsLoaded,
            Errors = errors.ToList()
        };
}
