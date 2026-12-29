
using System.Globalization;
using System.Text.RegularExpressions;
using PDF2TXT.Application.Interfaces;
using PDF2TXT.Domain.Entities;
using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.WordExtractor;

namespace PDF2TXT.Infrastructure.Pdf;

public sealed class InventoryPdfParser : IInventoryParser
{
    private const double RowTolerance = 1.0;

    private const double BarcodeMinX = 108;
    private const double BarcodeMaxX = 153;

    private const double SapMinX = 153;
    private const double SapMaxX = 185;

    private const double DifferenceMinX = 490;
    private const double DifferenceMaxX = 520;

    public InventoryDocument Parse(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException(
                "No se encontro el PDF.", filePath);
        }

        var textReader = new PdfPigReader();
        var pages = textReader.ReadPages(filePath);

        string fullText = string.Join("\n", pages);


        string[] requiredHeaders =
        {
            "CodBar",
            "Artículo",
            "Invent",
            "Dif."
        };

        foreach (string header in requiredHeaders)
        {
            if (!fullText.Contains(
                header,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException(
                    $"Formato de inventario no reconocido. " +
                    $"Encabezado faltante: {header}");
            }
        }


        var folioMatch = Regex.Match(
            fullText,
            @"Folio\s*:\s*(\d+)",
            RegexOptions.IgnoreCase);

        if (!folioMatch.Success)
        {
            throw new InvalidDataException(
                "No se encontro el folio del documento.");
        }

        var inventory = new InventoryDocument(
            folioMatch.Groups[1].Value,
            Path.GetFileName(filePath));

        using var document = PdfDocument.Open(filePath);

        foreach (var page in document.GetPages())
        {
            var words = page
                .GetWords(NearestNeighbourWordExtractor.Instance)
                .ToList();

            var sapWords = words
                .Where(w =>
                    w.BoundingBox.Left >= SapMinX &&
                    w.BoundingBox.Left < SapMaxX &&
                    Regex.IsMatch(w.Text, @"^100\d{6}$"))
                .OrderByDescending(w => w.BoundingBox.Bottom)
                .ToList();
            

            var barcodeWords = words
                .Where(w =>
                    w.BoundingBox.Left >= BarcodeMinX &&
                    w.BoundingBox.Left < BarcodeMaxX &&
                    Regex.IsMatch(w.Text, @"^[0-9]{5,14}$"))
                .ToList();

            if (barcodeWords.Count != sapWords.Count)
            {
                throw new InvalidDataException(
                    $"Pagina {page.Number}: " +
                    $"se encontraron {barcodeWords.Count} codigos " +
                    $"de barras y {sapWords.Count} articulos SAP. " +
                    "Posible omision de registros.");
            }

            foreach (var barcodeWord in barcodeWords)
            {
                var matchingSap = sapWords.Count(sap =>
                    Math.Abs(
                        sap.BoundingBox.Bottom -
                        barcodeWord.BoundingBox.Bottom)
                    <= RowTolerance);

                if (matchingSap != 1)
                {
                    throw new InvalidDataException(
                        $"Pagina {page.Number}: " +
                        $"el codigo {barcodeWord.Text} " +
                        $"tiene {matchingSap} articulos SAP asociados.");
                }
            }


            foreach (var sap in sapWords)
            {
                double rowY = sap.BoundingBox.Bottom;

                var barcodes = words.Where(w =>
                    Math.Abs(w.BoundingBox.Bottom - rowY)
                        <= RowTolerance &&
                    w.BoundingBox.Left >= BarcodeMinX &&
                    w.BoundingBox.Left < BarcodeMaxX &&
                    Regex.IsMatch(w.Text, @"^[0-9]{5,14}$"))
                    .ToList();

                var differences = words.Where(w =>
                    Math.Abs(w.BoundingBox.Bottom - rowY)
                        <= RowTolerance &&
                    w.BoundingBox.Left >= DifferenceMinX &&
                    w.BoundingBox.Right <= DifferenceMaxX &&
                    Regex.IsMatch(w.Text, @"^[+-]?\d+$"))
                    .ToList();

                if (barcodes.Count != 1 ||
                    differences.Count != 1)
                {
                    throw new InvalidDataException(
                        $"Pagina {page.Number}, SAP {sap.Text}: " +
                        $"codigos encontrados: {barcodes.Count}, " +
                        $"diferencias encontradas: {differences.Count}.");
                }

                string barcode = barcodes[0].Text;

                if (!int.TryParse(
                    differences[0].Text,
                    NumberStyles.Integer,
                    CultureInfo.InvariantCulture,
                    out int difference))
                {
                    throw new InvalidDataException(
                        $"Diferencia invalida para SAP {sap.Text}.");
                }

                inventory.AddItem(
                    new InventoryItem(barcode, difference));
            }
        }

        if (inventory.TotalItems == 0)
        {
            throw new InvalidDataException(
                "No se encontraron registros de inventario.");
        }

        return inventory;
    }
}
