
using PDF2TXT.Domain.Entities;

namespace PDF2TXT.Application.Services;

public sealed class DuplicateDetector
{
    public bool AreEquivalent(
        InventoryDocument first,
        InventoryDocument second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);

        if (first.Folio != second.Folio)
            return false;

        if (first.TotalItems != second.TotalItems)
            return false;

        var firstItems = first.Items
            .Select(item => (item.Barcode, item.Difference))
            .OrderBy(item => item.Barcode, StringComparer.Ordinal)
            .ThenBy(item => item.Difference);

        var secondItems = second.Items
            .Select(item => (item.Barcode, item.Difference))
            .OrderBy(item => item.Barcode, StringComparer.Ordinal)
            .ThenBy(item => item.Difference);

        return firstItems.SequenceEqual(secondItems);
    }
}
