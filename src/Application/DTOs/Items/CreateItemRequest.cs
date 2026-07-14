namespace Application.DTOs.Items;

/// <summary>Payload for adding an inventory item to a product.</summary>
public class CreateItemRequest
{
    public int Quantity { get; set; }
}
