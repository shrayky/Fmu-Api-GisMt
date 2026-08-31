namespace Domain.GisMt.Models;

/// <summary>
/// Задание в очереди операций ГИС МТ.
/// </summary>
public sealed record GisMtOperationJob(
    GisMtOperationKind Kind,
    string Inn,
    string Token,
    string CallbackUrl,
    IReadOnlyList<string> ProductGroups,
    DateTime? DateFrom,
    DateTime? DateTo);
