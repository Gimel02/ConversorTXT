
namespace PDF2TXT.Application.Models;

public sealed record InventoryFileResult(
    string FilePath,
    string? Folio,
    int RecordCount,
    InventoryFileStatus Status,
    string? Message = null
);
