
using System.Threading.Tasks;

namespace PDF2TXT.Desktop.Services;

public interface ISaveFileDialog
{
    Task<string?> SelectOutputPathAsync(
        string suggestedFileName);
}
