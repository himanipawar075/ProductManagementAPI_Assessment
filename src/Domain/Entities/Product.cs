using Domain.Common;

namespace Domain.Entities;

/// <summary>
/// Represents a product that can be sold or stocked.
/// Maps to the [dbo].[Product] table described in the assessment.
/// </summary>
public class Product : AuditableEntity
{
    public string ProductName { get; set; } = string.Empty;

    /// <summary>
    /// Stock/inventory lines associated with this product.
    /// </summary>
    public ICollection<Item> Items { get; set; } = new List<Item>();
}
