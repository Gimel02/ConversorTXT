
using PDF2TXT.Application.Models;

namespace PDF2TXT.Application.Interfaces;

public interface IInventoryExporter
{
    void Export(
        BatchResult batch,
        string outputPath,
        DateTimeOffset timestamp);
}
