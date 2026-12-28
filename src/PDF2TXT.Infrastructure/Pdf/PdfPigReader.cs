
using PDF2TXT.Application.Interfaces;
using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;

namespace PDF2TXT.Infrastructure.Pdf;

public sealed class PdfPigReader : IPdfReader
{
    public IReadOnlyList<string> ReadPages(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException(
                "No se encontró el archivo PDF.",
                filePath);
        }

        var pages = new List<string>();

        using var document = PdfDocument.Open(filePath);

        foreach (var page in document.GetPages())
        {
            string text = ContentOrderTextExtractor.GetText(page);

            pages.Add(text);
        }

        return pages.AsReadOnly();
    }
}
