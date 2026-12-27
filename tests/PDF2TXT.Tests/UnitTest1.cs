
using PDF2TXT.Domain.Entities;

namespace PDF2TXT.Tests;

public class InventoryDomainTests
{
    [Theory]
    [InlineData(-15, 15)]
    [InlineData(8, 8)]
    [InlineData(0, 0)]
    public void Quantity_ConvierteDiferenciaAValorAbsoluto(
        int difference,
        int expected)
    {
        var item = new InventoryItem(
            "07501234567890", difference);

        Assert.Equal(expected, item.Quantity);
        Assert.Equal(difference, item.Difference);
    }

    [Fact]
    public void Barcode_ConservaCerosIniciales()
    {
        var item = new InventoryItem(
            "001234567890", -3);

        Assert.Equal("001234567890", item.Barcode);
    }

    [Fact]
    public void Barcode_RechazaCaracteresInvalidos()
    {
        Assert.Throws<ArgumentException>(() =>
            new InventoryItem("ABC123", -5));
    }

    [Fact]
    public void Document_ContabilizaSusArticulos()
    {
        var document = new InventoryDocument(
            "9260", "100.pdf");

        document.AddItem(
            new InventoryItem("7501234567890", -5));

        document.AddItem(
            new InventoryItem("7501234567891", 3));

        Assert.Equal("9260", document.Folio);
        Assert.Equal(2, document.TotalItems);
    }
}
