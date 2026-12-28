
using PDF2TXT.Application.Interfaces;
using PDF2TXT.Application.Models;
using PDF2TXT.Domain.Entities;

namespace PDF2TXT.Application.Services;

public sealed class InventoryBatchProcessor
{
    private readonly IInventoryParser _parser;
    private readonly DuplicateDetector _duplicateDetector;

    public InventoryBatchProcessor(
        IInventoryParser parser,
        DuplicateDetector duplicateDetector)
    {
        ArgumentNullException.ThrowIfNull(parser);
        ArgumentNullException.ThrowIfNull(duplicateDetector);

        _parser = parser;
        _duplicateDetector = duplicateDetector;
    }

    public BatchResult Process(IEnumerable<string> filePaths)
    {
        ArgumentNullException.ThrowIfNull(filePaths);

        var result = new BatchResult();

        var processedFolios =
            new Dictionary<string, InventoryDocument>(
                StringComparer.Ordinal);

        foreach (var filePath in filePaths)
        {
            try
            {
                var document = _parser.Parse(filePath);

                if (document.TotalItems == 0)
                {
                    result.AddError(
                        $"{document.FileName}: documento vacio.");

                    continue;
                }

                if (processedFolios.TryGetValue(
                    document.Folio,
                    out var existingDocument))
                {
                    if (_duplicateDetector.AreEquivalent(
                        existingDocument, document))
                    {
                        result.AddDuplicate(
                            $"{document.FileName}: " +
                            $"folio {document.Folio} duplicado.");

                        continue;
                    }

                    result.AddError(
                        $"{document.FileName}: conflicto en " +
                        $"folio {document.Folio}. " +
                        "Los registros son diferentes.");

                    continue;
                }

                processedFolios.Add(
                    document.Folio, document);

                result.AddDocument(document);
            }
            catch (Exception ex)
            {
                result.AddError(
                    $"{Path.GetFileName(filePath)}: " +
                    ex.Message);
            }
        }

        return result;
    }
}
