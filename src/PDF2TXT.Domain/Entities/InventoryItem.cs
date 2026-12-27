
namespace PDF2TXT.Domain.Entities;

public sealed class InventoryItem
{
    public string Barcode { get; }
    public int Difference { get; }

    public int Quantity => Math.Abs(Difference);

    public InventoryItem(string barcode, int difference)
    {
        if (string.IsNullOrWhiteSpace(barcode) ||
            !barcode.All(char.IsAsciiDigit))
        {
            throw new ArgumentException(
                "El código de barras debe contener solo dígitos.",
                nameof(barcode));
        }

        if (difference == int.MinValue)
        {
            throw new ArgumentOutOfRangeException(
                nameof(difference),
                "La diferencia no se puede convertir a valor absoluto.");
        }

        Barcode = barcode;
        Difference = difference;
    }
}
