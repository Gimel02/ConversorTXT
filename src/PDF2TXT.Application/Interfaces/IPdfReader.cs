
namespace PDF2TXT.Application.Interfaces;

public interface IPdfReader
{
    IReadOnlyList<string> ReadPages(string filePath);
}
