
using PDF2TXT.Domain.Entities;

namespace PDF2TXT.Application.Models;

public sealed class BatchResult
{
    private readonly List<InventoryDocument> _documents = new();
    private readonly List<string> _duplicates = new();
    private readonly List<string> _errors = new();

    private readonly List<InventoryFileResult> _fileResults = new();

    public IReadOnlyList<InventoryDocument> Documents
        => _documents.AsReadOnly();

    public IReadOnlyList<string> Duplicates
        => _duplicates.AsReadOnly();

    public IReadOnlyList<string> Errors
        => _errors.AsReadOnly();

    public IReadOnlyList<InventoryFileResult> FileResults
        => _fileResults.AsReadOnly();

    public int TotalDocuments => _documents.Count;

    public int TotalDuplicates => _duplicates.Count;

    public int TotalErrors => _errors.Count;

    public int TotalItems =>
        _documents.Sum(document => document.TotalItems);

    public bool CanExport =>
        TotalErrors == 0 && TotalItems > 0;

    internal void AddDocument(InventoryDocument document)
    {
        _documents.Add(document);
    }

    internal void AddDuplicate(string message)
    {
        _duplicates.Add(message);
    }

    internal void AddError(string message)
    {
        _errors.Add(message);
    }

    internal void AddFileResult(InventoryFileResult result)
    {
        _fileResults.Add(result);
    }
}
