
using PDF2TXT.Infrastructure.Pdf;

var parser = new InventoryPdfParser();

string samplesPath = Path.Combine(
    Directory.GetCurrentDirectory(),
    "data", "samples");

var files = Directory.GetFiles(samplesPath, "*.pdf")
    .OrderBy(f => f);

int total = 0;
int successful = 0;
int failed = 0;

Console.WriteLine("DIAGNOSTICO DEL PARSER ESPACIAL V1");

foreach (var file in files)
{
    Console.WriteLine(new string('=', 60));
    Console.WriteLine($"Archivo: {Path.GetFileName(file)}");

    try
    {
        var inventory = parser.Parse(file);

        Console.WriteLine($"Folio: {inventory.Folio}");
        Console.WriteLine($"Registros: {inventory.TotalItems}");

        foreach (var item in inventory.Items)
        {
            Console.WriteLine(
                $"{item.Barcode} | " +
                $"Dif: {item.Difference} | " +
                $"Cantidad: {item.Quantity}");
        }

        total += inventory.TotalItems;
        successful++;

        Console.WriteLine("RESULTADO: OK");
    }
    catch (Exception ex)
    {
        failed++;
        Console.WriteLine($"ERROR: {ex.Message}");
    }
}

Console.WriteLine(new string('=', 60));
Console.WriteLine($"Documentos correctos: {successful}");
Console.WriteLine($"Documentos con errores: {failed}");
Console.WriteLine($"Total de registros: {total}");

Environment.ExitCode = failed == 0 ? 0 : 1;
