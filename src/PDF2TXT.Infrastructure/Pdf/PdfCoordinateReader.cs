
using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.WordExtractor;
using System.Globalization;

namespace PDF2TXT.Infrastructure.Pdf;

public sealed class PdfCoordinateReader
{
    public IReadOnlyList<string> ReadCoordinates(string filePath)
    {
        var result = new List<string>();

        using var document = PdfDocument.Open(filePath);

        foreach (var page in document.GetPages())
        {
            result.Add($"--- PAGINA {page.Number} ---");
            result.Add("X1\tY1\tX2\tY2\tTEXTO");

            var words = page
                .GetWords(NearestNeighbourWordExtractor.Instance)
                .OrderByDescending(w => w.BoundingBox.Bottom)
                .ThenBy(w => w.BoundingBox.Left);

            foreach (var word in words)
            {
                var box = word.BoundingBox;

                result.Add(FormattableString.Invariant(
                    $"{box.Left:F2}\t{box.Bottom:F2}\t{box.Right:F2}\t{box.Top:F2}\t{word.Text}"));
            }
        }

        return result.AsReadOnly();
    }
}
