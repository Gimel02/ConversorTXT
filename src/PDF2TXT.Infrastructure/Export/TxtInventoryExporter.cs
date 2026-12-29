
using System.Globalization;
using System.Text;
using PDF2TXT.Application.Interfaces;
using PDF2TXT.Application.Models;

namespace PDF2TXT.Infrastructure.Export;

public sealed class TxtInventoryExporter : IInventoryExporter
{
    public void Export(
        BatchResult batch,
        string outputPath,
        DateTimeOffset timestamp)
    {
        ArgumentNullException.ThrowIfNull(batch);
        ArgumentException.ThrowIfNullOrWhiteSpace(outputPath);

        if (!batch.CanExport)
        {
            throw new InvalidOperationException(
                "El lote contiene errores o no tiene registros.");
        }

        string date = timestamp.ToString(
            "yyyy/MM/dd",
            CultureInfo.InvariantCulture);

        string time = timestamp.ToString(
            "HH:mm:ss",
            CultureInfo.InvariantCulture);

        var lines = new List<string>();

        foreach (var document in batch.Documents)
        {
            foreach (var item in document.Items)
            {
                string quantity = item.Quantity.ToString(
                    CultureInfo.InvariantCulture);

                string line =
                    $"7434,1120,1,1,{item.Barcode}," +
                    $"{quantity},{date},{time}";

                lines.Add(line);
            }
        }

        
        string fullPath = Path.GetFullPath(outputPath);

        string directory = Path.GetDirectoryName(fullPath)!;

        Directory.CreateDirectory(directory);

        if (File.Exists(fullPath))
        {
            throw new IOException(
                "El archivo de destino ya existe.");
        }

        string tempPath = Path.Combine(
            directory,
            $".{Guid.NewGuid():N}.tmp");

        try
        {
            using (var stream = new FileStream(
                tempPath,
                FileMode.CreateNew,
                FileAccess.Write))
            {
                using (var writer = new StreamWriter(
                    stream,
                    new UTF8Encoding(false),
                    bufferSize: 4096,
                    leaveOpen: true))
                {
                    writer.NewLine = "\r\n";

                    foreach (var line in lines)
                    {
                        writer.WriteLine(line);
                    }

                    writer.Flush();
                }

                stream.Flush(flushToDisk: true);
            }

            File.Move(
                tempPath,
                fullPath,
                overwrite: false);
        }
        finally
        {
            if (File.Exists(tempPath))
            {
                File.Delete(tempPath);
            }
        }

    }
}
