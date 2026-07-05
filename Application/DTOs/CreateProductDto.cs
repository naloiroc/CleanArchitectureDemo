namespace Application.DTOs;

public sealed record CreateProductDto(string Name, decimal Price, int Stock);
