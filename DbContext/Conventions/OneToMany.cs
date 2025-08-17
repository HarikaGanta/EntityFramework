public class Customer
{
    public int Id { get; set; }                     // PK by convention
    public string Name { get; set; }

    // Navigation property: One customer has many orders
    public ICollection<Order> Orders { get; set; }  
}

public class Order
{
    public int Id { get; set; }                     // PK by convention
    public DateTime OrderDate { get; set; }

    public int CustomerId { get; set; }             // FK by convention
    public Customer Customer { get; set; }          // Navigation property
}
