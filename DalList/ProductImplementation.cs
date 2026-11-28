using DalApi;
using DO;

namespace Dal;

internal class ProductImplementation : IProduct
{
    public int Create(Product item)
    {
        if (DataSource.Products.Any(p => p?.Id == item.Id))
            throw new InvalidOperationException("Product already exists.");

        DataSource.Products.Add(item);
        return item.Id;
    }

    public Product? Read(int id)
    {
        return DataSource.Products.FirstOrDefault(p => p?.Id == id);
    }

    public List<Product> ReadAll()
    {
        return DataSource.Products.OfType<Product>().ToList();
    }

    public void Update(Product item)
    {
        int index = DataSource.Products.FindIndex(p => p?.Id == item.Id);

        if (index == -1)
            throw new InvalidOperationException("Product does not exist.");

        DataSource.Products[index] = item;
    }

    public void Delete(int id)
    {
        int index = DataSource.Products.FindIndex(p => p?.Id == id);

        if (index == -1)
            throw new InvalidOperationException("Product does not exist.");

        DataSource.Products.RemoveAt(index);
    }
}