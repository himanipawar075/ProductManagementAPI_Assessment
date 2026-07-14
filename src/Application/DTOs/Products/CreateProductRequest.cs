namespace Application.DTOs.Products;

/// <summary>Payload for creating a new product.</summary>
public class CreateProductRequest
{
    public string ProductName { get; set; } = string.Empty;
}
