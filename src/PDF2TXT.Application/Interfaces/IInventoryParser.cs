
using PDF2TXT.Domain.Entities;

namespace PDF2TXT.Application.Interfaces;

public interface IInventoryParser
{
    InventoryDocument Parse(string filePath);
}
