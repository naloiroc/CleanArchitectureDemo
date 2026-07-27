namespace Application.DTOs.Product;

/// <summary>Payload for updating an existing product.</summary>
/// <param name="Name">The product's display name.</param>
/// <param name="Price">The unit price of the product. Must be greater than zero.</param>
/// <param name="Stock">The current stock quantity. Must be zero or greater.</param>
public sealed record UpdateProductDto(string Name, decimal Price, int Stock);
