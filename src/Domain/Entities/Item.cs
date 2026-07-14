using Domain.Common;

namespace Domain.Entities;

/// <summary>
/// Represents an inventory line for a product.
/// Maps to the [dbo].[Item] table described in the assessment.
/// </summary>
public class Item : BaseEntity
{
    public int ProductId { get; set; }

    public int Quantity { get; set; }

    /// <summary>
    /// The product this item belongs to.
    /// </summary>
    public Product? Product { get; set; }
}
