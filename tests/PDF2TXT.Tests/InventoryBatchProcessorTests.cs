
using PDF2TXT.Application.Interfaces;
using PDF2TXT.Application.Services;
using PDF2TXT.Domain.Entities;
using Xunit;

namespace PDF2TXT.Tests;

public class InventoryBatchProcessorTests
{
    private sealed class FakeParser : IInventoryParser
    {
        private readonly Dictionary<string, InventoryDocument>
            _documents = new();

        public void Add(
            string path,
            string folio,
            int difference)
        {
            var document = new InventoryDocument(
                folio, path);

            document.AddItem(
                new InventoryItem(
                    "7501234567890", difference));

            _documents.Add(path, document);
        }

        public InventoryDocument Parse(string filePath)
        {
            if (!_documents.TryGetValue(
                filePath, out var document))
            {
                throw new InvalidDataException(
                    "Documento invalido.");
            }

            return document;
        }
    }

    [Fact]
    public void UniqueDocuments_AreAccepted()
    {
        var parser = new FakeParser();

        parser.Add("a.pdf", "100", -5);
        parser.Add("b.pdf", "200", -3);

        var processor = new InventoryBatchProcessor(
            parser, new DuplicateDetector());

        var result = processor.Process(
            new[] { "a.pdf", "b.pdf" });

        Assert.Equal(2, result.TotalDocuments);
        Assert.Equal(2, result.TotalItems);
        Assert.Equal(0, result.TotalErrors);
        Assert.True(result.CanExport);
    }

    [Fact]
    public void IdenticalDuplicates_AreSkipped()
    {
        var parser = new FakeParser();

        parser.Add("a.pdf", "100", -5);
        parser.Add("b.pdf", "100", -5);

        var processor = new InventoryBatchProcessor(
            parser, new DuplicateDetector());

        var result = processor.Process(
            new[] { "a.pdf", "b.pdf" });

        Assert.Equal(1, result.TotalDocuments);
        Assert.Equal(1, result.TotalDuplicates);
        Assert.Equal(1, result.TotalItems);
        Assert.True(result.CanExport);
    }

    [Fact]
    public void ConflictingFolios_BlockExport()
    {
        var parser = new FakeParser();

        parser.Add("a.pdf", "100", -5);
        parser.Add("b.pdf", "100", -8);

        var processor = new InventoryBatchProcessor(
            parser, new DuplicateDetector());

        var result = processor.Process(
            new[] { "a.pdf", "b.pdf" });

        Assert.Equal(1, result.TotalErrors);
        Assert.False(result.CanExport);
    }

    [Fact]
    public void InvalidDocument_BlocksExport()
    {
        var parser = new FakeParser();

        parser.Add("a.pdf", "100", -5);

        var processor = new InventoryBatchProcessor(
            parser, new DuplicateDetector());

        var result = processor.Process(
            new[] { "a.pdf", "invalido.pdf" });

        Assert.Equal(1, result.TotalDocuments);
        Assert.Equal(1, result.TotalErrors);
        Assert.False(result.CanExport);
    }

    [Fact]
    public void EmptyBatch_BlocksExport()
    {
        var processor = new InventoryBatchProcessor(
            new FakeParser(),
            new DuplicateDetector());

        var result = processor.Process(
            Array.Empty<string>());

        Assert.Equal(0, result.TotalItems);
        Assert.False(result.CanExport);
    }
}
