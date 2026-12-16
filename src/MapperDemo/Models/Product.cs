namespace MapperDemo.Models;

/// <summary>
/// The internal product entity, as it would come from a database.
///
/// The two [MapTo] attributes ask the source generator to write two methods:
/// ToProductDto() and ToProductSummaryDto(). The class must be partial,
/// so the generated methods can be added to it from a separate file.
/// </summary>
[MapTo(typeof(ProductDto))]
[MapTo(typeof(ProductSummaryDto))]
public partial class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public string Description { get; set; } = "";

    // Internal data that must never reach the API. It isn't on any DTO, so it is never copied.
    public decimal CostPrice { get; set; }
}
