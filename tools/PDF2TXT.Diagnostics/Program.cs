using PDF2TXT.Infrastructure.Export;
using PDF2TXT.Infrastructure.Pdf;
using PDF2TXT.Application.Services;

var timestamp = DateTimeOffset.Now;

var parser = new InventoryPdfParser();
var detector = new DuplicateDetector();

var processor = new InventoryBatchProcessor(
    parser, detector);

string samplesPath = Path.Combine(
    Directory.GetCurrentDirectory(),
    "data", "samples");

var files = Directory.GetFiles(samplesPath, "*.pdf")
    .OrderBy(file => file)
    .ToArray();

Console.WriteLine("DIAGNOSTICO DE PROCESAMIENTO POR LOTES");
Console.WriteLine($"Archivos recibidos: {files.Length}");

var result = processor.Process(files);

Console.WriteLine(new string('=', 60));
Console.WriteLine("DOCUMENTOS ACEPTADOS");

foreach (var document in result.Documents)
{
    Console.WriteLine(
        $"{document.FileName} | " +
        $"Folio: {document.Folio} | " +
        $"Registros: {document.TotalItems}");
}

Console.WriteLine(new string('=', 60));
Console.WriteLine("DUPLICADOS");

foreach (var duplicate in result.Duplicates)
{
    Console.WriteLine(duplicate);
}

Console.WriteLine(new string('=', 60));
Console.WriteLine("ERRORES");

foreach (var error in result.Errors)
{
    Console.WriteLine(error);
}

Console.WriteLine(new string('=', 60));
Console.WriteLine($"Documentos unicos: {result.TotalDocuments}");
Console.WriteLine($"Duplicados omitidos: {result.TotalDuplicates}");
Console.WriteLine($"Errores: {result.TotalErrors}");
Console.WriteLine($"Total de registros: {result.TotalItems}");
Console.WriteLine($"Puede exportar: {result.CanExport}");


if (!result.CanExport)
{
    Console.WriteLine("EXPORTACION BLOQUEADA");
    Environment.ExitCode = 1;
    return;
}

try
{
    var exporter = new TxtInventoryExporter();

    
    string outputPath = Path.Combine(
        Directory.GetCurrentDirectory(),
        "output",
        $"Inventario_{timestamp:yyyyMMdd_HHmmss}.txt");

    exporter.Export(result, outputPath, timestamp);

    Console.WriteLine(new string('=', 60));
    Console.WriteLine("EXPORTACION EXITOSA");
    Console.WriteLine($"Archivo: {outputPath}");
    Console.WriteLine($"Registros: {result.TotalItems}");

    Environment.ExitCode = 0;
}
catch (Exception ex)
{
    Console.WriteLine($"ERROR DE EXPORTACION: {ex.Message}");
    Environment.ExitCode = 1;
}

