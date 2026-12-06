using DalApi;
using DO;

namespace Dal;

internal class SaleImplementation : ISale
{
    public int Create(Sale item)
    {
        int id = DataSource.Config.SaleId;

        Sale newSale = item with { Id = id };

        DataSource.Sales.Add(newSale);

        return id;
    }

    public Sale? Read(int id)
    {
        return DataSource.Sales.FirstOrDefault(s => s?.Id == id);
    }

    public List<Sale> ReadAll(Func<Sale, bool>? filter = null)
    {
        var sales = DataSource.Sales.OfType<Sale>();

        if (filter != null)
            sales = sales.Where(s => filter(s));

        return sales.ToList();
    }

    public void Update(Sale item)
    {
        if (!DataSource.Sales.Any(s => s?.Id == item.Id))
            throw new InvalidOperationException("Sale does not exist.");

        DataSource.Sales = DataSource.Sales
            .Select(s => s?.Id == item.Id ? item : s)
            .ToList();
    }

    public void Delete(int id)
    {
        if (!DataSource.Sales.Any(s => s?.Id == id))
            throw new InvalidOperationException("Sale does not exist.");

        DataSource.Sales = DataSource.Sales
            .Where(s => s?.Id != id)
            .ToList();
    }
}