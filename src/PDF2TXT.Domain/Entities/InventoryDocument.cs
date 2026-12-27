
namespace PDF2TXT.Domain.Entities;

public sealed class InventoryDocument
{
    private readonly List<InventoryItem> _items = new();

    public string Folio { get; }
    public string FileName { get; }

    public IReadOnlyList<InventoryItem> Items => _items.AsReadOnly();

    public int TotalItems => _items.Count;

    public InventoryDocument(string folio, string fileName)
    {
        if (string.IsNullOrWhiteSpace(folio))
            throw new ArgumentException(
                "El folio es obligatorio.",
                nameof(folio));

        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException(
                "El nombre del archivo es obligatorio.",
                nameof(fileName));

        Folio = folio;
        FileName = fileName;
    }

    public void AddItem(InventoryItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        _items.Add(item);
    }
}
