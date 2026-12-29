
using System.Text;
using PDF2TXT.Application.Interfaces;
using PDF2TXT.Application.Models;
using PDF2TXT.Application.Services;
using PDF2TXT.Domain.Entities;
using PDF2TXT.Infrastructure.Export;
using Xunit;

namespace PDF2TXT.Tests;

public sealed class TxtInventoryExporterTests : IDisposable
{
    private readonly TxtInventoryExporter _exporter = new();

    private readonly string _directory = Path.Combine(
        Path.GetTempPath(),
        "PDF2TXT.Tests",
        Guid.NewGuid().ToString("N"));

    private readonly DateTimeOffset _timestamp = new(
        2026, 12, 28, 13, 39, 26,
        TimeSpan.FromHours(-6));

    private sealed class FakeParser : IInventoryParser
    {
        public InventoryDocument Parse(string filePath)
        {
            var document = new InventoryDocument(
                "100", filePath);

            document.AddItem(
                new InventoryItem("7501234567890", -5));

            document.AddItem(
                new InventoryItem("001234567890", 2));

            return document;
        }
    }

    private static BatchResult CreateBatch()
    {
        var processor = new InventoryBatchProcessor(
            new FakeParser(),
            new DuplicateDetector());

        return processor.Process(
            new[] { "prueba.pdf" });
    }

    private string OutputPath =>
        Path.Combine(_directory, "inventario.txt");

    [Fact]
    public void Export_CreatesFile()
    {
        _exporter.Export(
            CreateBatch(), OutputPath, _timestamp);

        Assert.True(File.Exists(OutputPath));
    }

    [Fact]
    public void Export_GeneratesExactFormat()
    {
        _exporter.Export(
            CreateBatch(), OutputPath, _timestamp);

        var lines = File.ReadAllLines(OutputPath);

        Assert.Equal(2, lines.Length);

        Assert.Equal(
            "7434,1120,1,1,7501234567890,5,2026/12/28,13:39:26",
            lines[0]);

        Assert.Equal(
            "7434,1120,1,1,001234567890,2,2026/12/28,13:39:26",
            lines[1]);
    }

    [Fact]
    public void Export_EachLineHasEightFields()
    {
        _exporter.Export(
            CreateBatch(), OutputPath, _timestamp);

        foreach (var line in File.ReadAllLines(OutputPath))
        {
            Assert.Equal(8, line.Split(',').Length);
        }
    }

    [Fact]
    public void Export_UsesUtf8WithoutBom()
    {
        _exporter.Export(
            CreateBatch(), OutputPath, _timestamp);

        byte[] bytes = File.ReadAllBytes(OutputPath);

        byte[] bom = { 0xEF, 0xBB, 0xBF };

        Assert.False(bytes.Take(3).SequenceEqual(bom));
    }

    [Fact]
    public void Export_UsesWindowsLineEndings()
    {
        _exporter.Export(
            CreateBatch(), OutputPath, _timestamp);

        string content = File.ReadAllText(
            OutputPath, Encoding.UTF8);

        Assert.EndsWith("\r\n", content);

        Assert.DoesNotContain(
            "\n", content.Replace("\r\n", ""));
    }

    [Fact]
    public void Export_EmptyBatchIsRejected()
    {
        var batch = new BatchResult();

        Assert.Throws<InvalidOperationException>(() =>
            _exporter.Export(
                batch, OutputPath, _timestamp));

        Assert.False(File.Exists(OutputPath));
    }

    [Fact]
    public void Export_DoesNotOverwriteExistingFile()
    {
        Directory.CreateDirectory(_directory);

        File.WriteAllText(OutputPath, "Contenido original");

        Assert.Throws<IOException>(() =>
            _exporter.Export(
                CreateBatch(), OutputPath, _timestamp));

        Assert.Equal(
            "Contenido original",
            File.ReadAllText(OutputPath));
    }


    [Fact]
    public void Export_DoesNotLeaveTemporaryFiles()
    {
        _exporter.Export(
            CreateBatch(), OutputPath, _timestamp);

        Assert.Empty(
            Directory.GetFiles(_directory, "*.tmp"));

        Assert.Single(
            Directory.GetFiles(_directory, "*.txt"));
    }

    [Fact]
    public void Export_ConflictingBatchIsRejected()
    {
        var processor = new InventoryBatchProcessor(
            new FakeParser(),
            new DuplicateDetector());

        var batch = processor.Process(
            new[] { "valido.pdf" });

        // Simular un lote con error de lectura.
        var invalidProcessor = new InventoryBatchProcessor(
            new FailingParser(),
            new DuplicateDetector());

        var invalidBatch = invalidProcessor.Process(
            new[] { "invalido.pdf" });

        Assert.True(batch.CanExport);
        Assert.False(invalidBatch.CanExport);

        Assert.Throws<InvalidOperationException>(() =>
            _exporter.Export(
                invalidBatch, OutputPath, _timestamp));

        Assert.False(File.Exists(OutputPath));
    }

    private sealed class FailingParser : IInventoryParser
    {
        public InventoryDocument Parse(string filePath)
        {
            throw new InvalidDataException(
                "Error simulado de lectura.");
        }
    }


    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }
}
