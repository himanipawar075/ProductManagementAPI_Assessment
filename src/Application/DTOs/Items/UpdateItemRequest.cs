namespace Application.DTOs.Items;

/// <summary>Payload for updating an inventory item's quantity.</summary>
public class UpdateItemRequest
{
    public int Quantity { get; set; }
}
