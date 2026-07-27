using Application.DTOs.Product;
using Domain.Entities;

namespace Application.Mappings;

public static class ProductMappings
{
    public static ProductDto ToDto(this Domain.Entities.Product product) =>
        new(product.Id, product.Name, product.Price, product.Stock, product.CreatedAt);

    public static Domain.Entities.Product ToEntity(this CreateProductDto dto) =>
        new()
        {
            Name = dto.Name,
            Price = dto.Price,
            Stock = dto.Stock,
            CreatedAt = DateTimeOffset.UtcNow,
        };
}
