
using PDF2TXT.Infrastructure.Pdf;

var reader = new PdfPigReader();
var coordinateReader = new PdfCoordinateReader();

string samplesPath = Path.Combine(
    Directory.GetCurrentDirectory(),
    "data", "samples");

string outputPath = Path.Combine(
    Directory.GetCurrentDirectory(),
    "data", "diagnostics");

Directory.CreateDirectory(outputPath);

var files = Directory.GetFiles(samplesPath, "*.pdf")
    .OrderBy(f => f);

foreach (var file in files)
{
    Console.WriteLine(new string('=', 60));
    Console.WriteLine($"Archivo: {Path.GetFileName(file)}");

    try
    {
        var pages = reader.ReadPages(file);
        var content = new List<string>();

        for (int i = 0; i < pages.Count; i++)
        {
            content.Add($"--- PÁGINA {i + 1} ---");
            content.Add(pages[i]);
        }

        string name = Path.GetFileNameWithoutExtension(file);

        File.WriteAllLines(
            Path.Combine(outputPath, name + ".txt"),
            content);

        var coordinates = coordinateReader.ReadCoordinates(file);

        File.WriteAllLines(
            Path.Combine(outputPath, name + "_coordinates.txt"),
            coordinates);

        Console.WriteLine($"Paginas: {pages.Count}");
        Console.WriteLine("Extraccion de texto: OK");
        Console.WriteLine("Extraccion de coordenadas: OK");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"ERROR: {ex.Message}");
    }
}

Console.WriteLine("\nDiagnostico finalizado.");
