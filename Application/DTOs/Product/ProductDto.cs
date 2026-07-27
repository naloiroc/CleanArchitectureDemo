namespace Application.DTOs.Product;

/// <summary>Represents a product returned by the API.</summary>
/// <param name="Id">The product's unique identifier.</param>
/// <param name="Name">The product's display name.</param>
/// <param name="Price">The unit price of the product.</param>
/// <param name="Stock">The current stock quantity.</param>
/// <param name="CreatedAt">The point in time the product was created.</param>
public sealed record ProductDto(int Id, string Name, decimal Price, int Stock, DateTimeOffset CreatedAt);
