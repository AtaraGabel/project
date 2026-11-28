namespace DO;

public record Product
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public ProductCategory Category { get; init; }
    public double Price { get; init; }
    public int QuantityInStock { get; init; }

    public Product()
        : this(0, string.Empty, default, 0, 0)
    {
    }

    public Product(
        int id,
        string name,
        ProductCategory category,
        double price,
        int quantityInStock)
    {
        Id = id;
        Name = name;
        Category = category;
        Price = price;
        QuantityInStock = quantityInStock;
    }
}