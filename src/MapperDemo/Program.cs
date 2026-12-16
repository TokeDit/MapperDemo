using MapperDemo.Mapping;
using MapperDemo.Models;

// Demo: the same mapping done with reflection (runtime) and with the source generator (compile time).

var product = new Product
{
    Id = 42,
    Name = "Mechanical keyboard",
    Price = 899.95m,
    Stock = 12,
    Description = "75% layout, hot-swappable switches",
    CostPrice = 410m,
};

// 1. Source generator: ToProductDto() was written by the generator when the project was built.
//    Press F12 on it in Visual Studio/Rider to open the generated file.
ProductDto generated = product.ToProductDto();

// 2. Reflection: the properties are found and copied while the program runs.
ProductDto reflected = ReflectionMapper.Map<ProductDto>(product);

PrintHeader("Product -> ProductDto");
PrintDto("Generated ", generated);
PrintDto("Reflection", reflected);

// 3. The mistake in ProductSummaryDto: "Title" doesn't exist on Product.
//    Reflection silently leaves it empty; the generator already warned about it (MAP001) at build time.
PrintHeader("Product -> ProductSummaryDto (Title has no match on Product)");
ProductSummaryDto summaryGenerated = product.ToProductSummaryDto();
ProductSummaryDto summaryReflected = ReflectionMapper.Map<ProductSummaryDto>(product);
Console.WriteLine($"Generated : Id={summaryGenerated.Id}, Title=\"{summaryGenerated.Title}\", Price={summaryGenerated.Price}");
Console.WriteLine($"Reflection: Id={summaryReflected.Id}, Title=\"{summaryReflected.Title}\", Price={summaryReflected.Price}");
Console.WriteLine("Both leave Title empty, but only the generator told you so (see warning MAP001 in the build output).");

// 4. The same generator works for any class marked with [MapTo]
PrintHeader("Customer -> CustomerDto");
var customer = new Customer { Id = 7, Name = "Ada", Email = "ada@example.com", PasswordHash = "x9f..." };
CustomerDto customerDto = customer.ToCustomerDto();
Console.WriteLine($"Id={customerDto.Id}, Name={customerDto.Name}, Email={customerDto.Email} (PasswordHash is never copied)");

// Prints a section title with an underline, to make the console output easy to read
static void PrintHeader(string title)
{
    Console.WriteLine();
    Console.WriteLine(title);
    Console.WriteLine(new string('-', title.Length));
}

// Prints all properties of a ProductDto on one line, labelled with how it was created
static void PrintDto(string label, ProductDto dto) =>
    Console.WriteLine($"{label}: Id={dto.Id}, Name={dto.Name}, Price={dto.Price}, Stock={dto.Stock}, Description={dto.Description}");
