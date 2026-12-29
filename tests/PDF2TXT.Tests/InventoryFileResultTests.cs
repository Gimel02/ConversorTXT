
using System;
using System.IO;
using PDF2TXT.Application.Interfaces;
using PDF2TXT.Application.Models;
using PDF2TXT.Application.Services;
using PDF2TXT.Domain.Entities;
using Xunit;

namespace PDF2TXT.Tests;

public sealed class InventoryFileResultTests
{
    [Fact]
    public void AcceptedFile_ReturnsStructuredResult()
    {
        var processor = CreateProcessor();

        var result = processor.Process(
            new[] { "original.pdf" });

        var file = Assert.Single(result.FileResults);

        Assert.Equal("original.pdf", file.FilePath);
        Assert.Equal("100", file.Folio);
        Assert.Equal(1, file.RecordCount);
        Assert.Equal(InventoryFileStatus.Accepted, file.Status);
        Assert.Null(file.Message);
        Assert.True(result.CanExport);
    }

    [Fact]
    public void DuplicateFile_ReturnsStructuredResult()
    {
        var processor = CreateProcessor();

        var result = processor.Process(
            new[] { "original.pdf", "duplicate.pdf" });

        Assert.Equal(2, result.FileResults.Count);

        var file = result.FileResults[1];

        Assert.Equal("duplicate.pdf", file.FilePath);
        Assert.Equal("100", file.Folio);
        Assert.Equal(1, file.RecordCount);
        Assert.Equal(InventoryFileStatus.Duplicate, file.Status);
        Assert.NotNull(file.Message);

        Assert.Equal(1, result.TotalItems);
        Assert.Equal(1, result.TotalDuplicates);
        Assert.True(result.CanExport);
    }

    [Fact]
    public void InvalidFile_ReturnsStructuredError()
    {
        var processor = CreateProcessor();

        var result = processor.Process(
            new[] { "invalid.pdf" });

        var file = Assert.Single(result.FileResults);

        Assert.Equal("invalid.pdf", file.FilePath);
        Assert.Equal(InventoryFileStatus.Error, file.Status);
        Assert.Null(file.Folio);
        Assert.NotNull(file.Message);
        Assert.False(result.CanExport);
    }

    [Fact]
    public void ConflictingFile_BlocksExport()
    {
        var processor = CreateProcessor();

        var result = processor.Process(
            new[] { "original.pdf", "conflict.pdf" });

        var file = result.FileResults[1];

        Assert.Equal("100", file.Folio);
        Assert.Equal(InventoryFileStatus.Error, file.Status);
        Assert.NotNull(file.Message);
        Assert.False(result.CanExport);
    }

    [Fact]
    public void SameFileName_DifferentPaths_AreIdentifiable()
    {
        var processor = CreateProcessor();

        string first = Path.Combine("folder1", "inventory.pdf");
        string second = Path.Combine("folder2", "inventory.pdf");

        var result = processor.Process(
            new[] { first, second });

        Assert.Equal(2, result.FileResults.Count);

        Assert.Equal(first, result.FileResults[0].FilePath);
        Assert.Equal(second, result.FileResults[1].FilePath);

        Assert.Equal(
            InventoryFileStatus.Accepted,
            result.FileResults[0].Status);

        Assert.Equal(
            InventoryFileStatus.Duplicate,
            result.FileResults[1].Status);
    }

    private static InventoryBatchProcessor CreateProcessor()
    {
        return new InventoryBatchProcessor(
            new FakeParser(),
            new DuplicateDetector());
    }

    private sealed class FakeParser : IInventoryParser
    {
        public InventoryDocument Parse(string filePath)
        {
            string fileName = Path.GetFileName(filePath);

            if (fileName == "invalid.pdf")
            {
                throw new InvalidDataException(
                    "PDF invalido.");
            }

            var document = new InventoryDocument(
                "100", fileName);

            int difference = fileName == "conflict.pdf"
                ? -10
                : -5;

            document.AddItem(
                new InventoryItem(
                    "7501234567890",
                    difference));

            return document;
        }
    }
}
