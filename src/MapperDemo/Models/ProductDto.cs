namespace MapperDemo.Models;

/// <summary>The data sent to API clients. Every property has a match on Product.</summary>
public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public string Description { get; set; } = "";
}

/// <summary>
/// A short version for product lists.
///
/// INTENTIONAL MISTAKE for the demo: "Title" has no matching property on Product
/// (it is called "Name" there). The reflection mapper silently leaves Title empty,
/// while the source generator reports warning MAP001 when the project is built.
/// </summary>
public class ProductSummaryDto
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public decimal Price { get; set; }
}
