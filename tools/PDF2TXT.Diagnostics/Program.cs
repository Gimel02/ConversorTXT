
using PDF2TXT.Infrastructure.Pdf;

var reader = new PdfPigReader();

string samplesPath = Path.Combine(
    Directory.GetCurrentDirectory(),
    "data",
    "samples");

string outputPath = Path.Combine(
    Directory.GetCurrentDirectory(),
    "data",
    "diagnostics");

Directory.CreateDirectory(outputPath);

var files = Directory.GetFiles(samplesPath, "*.pdf");

foreach (var file in files)
{
    Console.WriteLine(new string('=', 60));
    Console.WriteLine($"Archivo: {Path.GetFileName(file)}");

    try
    {
        var pages = reader.ReadPages(file);

        Console.WriteLine($"Páginas: {pages.Count}");

        var content = new List<string>();

        for (int i = 0; i < pages.Count; i++)
        {
            content.Add($"--- PÁGINA {i + 1} ---");
            content.Add(pages[i]);

            Console.WriteLine(
                $"Página {i + 1}: {pages[i].Length} caracteres");
        }

        string destination = Path.Combine(
            outputPath,
            Path.GetFileNameWithoutExtension(file) + ".txt");

        File.WriteAllLines(destination, content);

        Console.WriteLine("Extracción completada.");
        Console.WriteLine($"Resultado: {destination}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"ERROR: {ex.Message}");
    }
}

Console.WriteLine("\nDiagnóstico finalizado.");
