namespace DO;

public record Sale
{
    public int Id { get; init; }
    public int ProductId { get; init; }
    public int RequiredQuantity { get; init; }
    public double TotalPrice { get; init; }
    public bool IsClubOnly { get; init; }
    public DateTime StartDate { get; init; }
    public DateTime EndDate { get; init; }

    public Sale()
        : this(0, 0, 0, 0, false, DateTime.MinValue, DateTime.MinValue)
    {
    }

    public Sale(
        int id,
        int productId,
        int requiredQuantity,
        double totalPrice,
        bool isClubOnly,
        DateTime startDate,
        DateTime endDate)
    {
        Id = id;
        ProductId = productId;
        RequiredQuantity = requiredQuantity;
        TotalPrice = totalPrice;
        IsClubOnly = isClubOnly;
        StartDate = startDate;
        EndDate = endDate;
    }
}