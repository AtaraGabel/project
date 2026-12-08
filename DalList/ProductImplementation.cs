using DalApi;
using DO;

namespace Dal;

internal class ProductImplementation : IProduct
{
    public int Create(Product item)
    {
        if (DataSource.Products.Any(p => p?.Id == item.Id))
            throw new DalAlreadyExistsException("Product already exists.");

        DataSource.Products.Add(item);
        return item.Id;
    }

    public Product? Read(int id)
    {
        return DataSource.Products.FirstOrDefault(p => p?.Id == id);
    }
    public Product? Read(Func<Product, bool> filter)
    {
        return DataSource.Products.FirstOrDefault(filter);
    }
   

    public List<Product> ReadAll(Func<Product, bool>? filter = null)
    {
        var products = DataSource.Products.OfType<Product>();

        if (filter != null)
            products = products.Where(p => filter(p));

        return products.ToList();
    }

    public void Update(Product item)
    {
        if (!DataSource.Products.Any(p => p?.Id == item.Id))
            throw new DalDoesNotExistException("Product does not exist.");

        DataSource.Products = DataSource.Products
            .Select(p => p?.Id == item.Id ? item : p)
            .ToList();
    }

    public void Delete(int id)
    {
        if (!DataSource.Products.Any(p => p?.Id == id))
            throw new DalDoesNotExistException("Product does not exist.");

        DataSource.Products = DataSource.Products
            .Where(p => p?.Id != id)
            .ToList();
    }
}