namespace Application.DTOs.Products;

/// <summary>Payload for updating an existing product.</summary>
public class UpdateProductRequest
{
    public string ProductName { get; set; } = string.Empty;
}
