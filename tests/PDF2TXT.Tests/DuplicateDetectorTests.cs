
using PDF2TXT.Application.Services;
using PDF2TXT.Domain.Entities;
using Xunit;

namespace PDF2TXT.Tests;

public class DuplicateDetectorTests
{
    private readonly DuplicateDetector _detector = new();

    private static InventoryDocument CreateDocument(
        string folio,
        params (string Barcode, int Difference)[] items)
    {
        var document = new InventoryDocument(
            folio, "prueba.pdf");

        foreach (var item in items)
        {
            document.AddItem(
                new InventoryItem(
                    item.Barcode,
                    item.Difference));
        }

        return document;
    }

    [Fact]
    public void IdenticalDocuments_AreEquivalent()
    {
        var first = CreateDocument("9121",
            ("7501234567890", -5));

        var second = CreateDocument("9121",
            ("7501234567890", -5));

        Assert.True(
            _detector.AreEquivalent(first, second));
    }

    [Fact]
    public void DifferentFolios_AreNotEquivalent()
    {
        var first = CreateDocument("9121",
            ("7501234567890", -5));

        var second = CreateDocument("9351",
            ("7501234567890", -5));

        Assert.False(
            _detector.AreEquivalent(first, second));
    }

    [Fact]
    public void DifferentQuantities_AreNotEquivalent()
    {
        var first = CreateDocument("9121",
            ("7501234567890", -5));

        var second = CreateDocument("9121",
            ("7501234567890", -8));

        Assert.False(
            _detector.AreEquivalent(first, second));
    }

    [Fact]
    public void DifferentSigns_AreNotEquivalent()
    {
        var first = CreateDocument("9121",
            ("7501234567890", -5));

        var second = CreateDocument("9121",
            ("7501234567890", 5));

        Assert.False(
            _detector.AreEquivalent(first, second));
    }

    [Fact]
    public void DifferentOrder_AreEquivalent()
    {
        var first = CreateDocument("9121",
            ("7501234567890", -5),
            ("7501234567891", -2));

        var second = CreateDocument("9121",
            ("7501234567891", -2),
            ("7501234567890", -5));

        Assert.True(
            _detector.AreEquivalent(first, second));
    }

    [Fact]
    public void DifferentItemCounts_AreNotEquivalent()
    {
        var first = CreateDocument("9121",
            ("7501234567890", -5));

        var second = CreateDocument("9121",
            ("7501234567890", -5),
            ("7501234567891", -2));

        Assert.False(
            _detector.AreEquivalent(first, second));
    }
}
