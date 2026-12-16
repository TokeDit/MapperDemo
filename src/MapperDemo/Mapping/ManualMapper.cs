using MapperDemo.Models;

namespace MapperDemo.Mapping;

/// <summary>
/// Hand-written mapping, used as the baseline in the benchmark.
/// The generated ToProductDto() should perform the same, because it is the same code.
/// </summary>
public static class ManualMapper
{
    /// <summary>Copies a Product into a new ProductDto, property by property.</summary>
    /// <param name="p">The product to copy.</param>
    /// <returns>A new ProductDto with the same values.</returns>
    public static ProductDto ToDto(Product p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        Price = p.Price,
        Stock = p.Stock,
        Description = p.Description,
    };
}
