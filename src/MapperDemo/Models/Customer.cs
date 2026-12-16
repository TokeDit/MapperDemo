namespace MapperDemo.Models;

/// <summary>
/// A second entity, showing that the same generator works for any class:
/// adding [MapTo] is all it takes to get a ToCustomerDto() method.
/// </summary>
[MapTo(typeof(CustomerDto))]
public partial class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";

    // Stored as a hash and never exposed, so CustomerDto has no such property
    public string PasswordHash { get; set; } = "";
}

/// <summary>The customer data that is safe to send to clients.</summary>
public class CustomerDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
}
