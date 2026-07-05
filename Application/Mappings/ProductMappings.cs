using Application.DTOs;
using Domain.Entities;

namespace Application.Mappings;

public static class ProductMappings
{
    public static ProductDto ToDto(this Product product) =>
        new(product.Id, product.Name, product.Price, product.Stock, product.CreatedAt);

    public static Product ToEntity(this CreateProductDto dto) =>
        new()
        {
            Name = dto.Name,
            Price = dto.Price,
            Stock = dto.Stock,
            CreatedAt = DateTimeOffset.UtcNow,
        };
}
