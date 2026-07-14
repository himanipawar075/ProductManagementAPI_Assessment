namespace Application.DTOs.Items;

/// <summary>Inventory item representation returned to API clients.</summary>
public class ItemDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}
