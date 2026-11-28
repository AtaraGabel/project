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

    public List<Sale> ReadAll()
    {
        return DataSource.Sales.OfType<Sale>().ToList();
    }

    public void Update(Sale item)
    {
        int index = DataSource.Sales.FindIndex(s => s?.Id == item.Id);

        if (index == -1)
            throw new InvalidOperationException("Sale does not exist.");

        DataSource.Sales[index] = item;
    }

    public void Delete(int id)
    {
        int index = DataSource.Sales.FindIndex(s => s?.Id == id);

        if (index == -1)
            throw new InvalidOperationException("Sale does not exist.");

        DataSource.Sales.RemoveAt(index);
    }
}