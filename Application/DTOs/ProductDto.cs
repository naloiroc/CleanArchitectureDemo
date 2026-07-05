namespace Application.DTOs;

public sealed record ProductDto(int Id, string Name, decimal Price, int Stock, DateTimeOffset CreatedAt);
