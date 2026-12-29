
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
                    string message =
                        $"{document.FileName}: documento vacio.";

                    result.AddError(message);

                    result.AddFileResult(
                        new InventoryFileResult(
                            filePath,
                            document.Folio,
                            0,
                            InventoryFileStatus.Error,
                            message));

                    continue;
                }

                if (processedFolios.TryGetValue(
                    document.Folio,
                    out var existingDocument))
                {
                    if (_duplicateDetector.AreEquivalent(
                        existingDocument, document))
                    {
                        string message =
                            $"{document.FileName}: " +
                            $"folio {document.Folio} duplicado.";

                        result.AddDuplicate(message);

                        result.AddFileResult(
                            new InventoryFileResult(
                                filePath,
                                document.Folio,
                                document.TotalItems,
                                InventoryFileStatus.Duplicate,
                                message));

                        continue;
                    }

                    string conflictMessage =
                        $"{document.FileName}: conflicto en " +
                        $"folio {document.Folio}. " +
                        "Los registros son diferentes.";

                    result.AddError(conflictMessage);

                    result.AddFileResult(
                        new InventoryFileResult(
                            filePath,
                            document.Folio,
                            document.TotalItems,
                            InventoryFileStatus.Error,
                            conflictMessage));

                    continue;
                }

                processedFolios.Add(
                    document.Folio, document);

                result.AddDocument(document);

                result.AddFileResult(
                    new InventoryFileResult(
                        filePath,
                        document.Folio,
                        document.TotalItems,
                        InventoryFileStatus.Accepted));
            }
            catch (Exception ex)
            {
                string message =
                    $"{Path.GetFileName(filePath)}: " +
                    ex.Message;

                result.AddError(message);

                result.AddFileResult(
                    new InventoryFileResult(
                        filePath,
                        null,
                        0,
                        InventoryFileStatus.Error,
                        message));
            }
        }

        return result;
    }
}
