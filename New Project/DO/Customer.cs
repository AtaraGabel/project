namespace DO;

public record Customer
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Address { get; init; } = string.Empty;
    public string Phone { get; init; } = string.Empty;

    public Customer()
        : this(0, string.Empty, string.Empty, string.Empty)
    {
    }

    public Customer(
        int id,
        string name,
        string address,
        string phone)
    {
        Id = id;
        Name = name;
        Address = address;
        Phone = phone;
    }
}