using DalApi;
using DO;
using Tools;

namespace Dal;

internal class ProductImplementation : IProduct
{
    public int Create(Product item)
    {
        LogManager.WriteToLog("DalList", "Create", "תחילת יצירת מוצר");

        if (DataSource.Products.Any(p => p?.Id == item.Id))
            throw new DalAlreadyExistsException("Product already exists.");

        DataSource.Products.Add(item);

        LogManager.WriteToLog("DalList", "Create", "סיום יצירת מוצר");

        return item.Id;
    }

    public Product? Read(int id)
    {
        LogManager.WriteToLog("DalList", "Read", "תחילת קריאת מוצר");

        var result = DataSource.Products.FirstOrDefault(p => p?.Id == id);

        LogManager.WriteToLog("DalList", "Read", "סיום קריאת מוצר");

        return result;
    }
    public Product? Read(Func<Product, bool> filter)
    {
        LogManager.WriteToLog("DalList", "Read", "תחילת קריאת מוצר לפי תנאי");

        var result = DataSource.Products
            .OfType<Product>()
            .FirstOrDefault(filter);

        LogManager.WriteToLog("DalList", "Read", "סיום קריאת מוצר לפי תנאי");

        return result;
    }

    public List<Product> ReadAll(Func<Product, bool>? filter = null)
    {
        LogManager.WriteToLog("DalList", "ReadAll", "תחילת קריאת כל המוצרים");

        var products = DataSource.Products.OfType<Product>();

        if (filter != null)
            products = products.Where(p => filter(p));

        var result = products.ToList();

        LogManager.WriteToLog("DalList", "ReadAll", "סיום קריאת כל המוצרים");

        return result;
    }

    public void Update(Product item)
    {
        LogManager.WriteToLog("DalList", "Update", "תחילת עדכון מוצר");

        if (!DataSource.Products.Any(p => p?.Id == item.Id))
            throw new DalDoesNotExistException("Product does not exist.");

        DataSource.Products = DataSource.Products
            .Select(p => p?.Id == item.Id ? item : p)
            .ToList();

        LogManager.WriteToLog("DalList", "Update", "סיום עדכון מוצר");
    }

    public void Delete(int id)
    {
        LogManager.WriteToLog("DalList", "Delete", "תחילת מחיקת מוצר");

        if (!DataSource.Products.Any(p => p?.Id == id))
            throw new DalDoesNotExistException("Product does not exist.");

        DataSource.Products = DataSource.Products
            .Where(p => p?.Id != id)
            .ToList();

        LogManager.WriteToLog("DalList", "Delete", "סיום מחיקת מוצר");
    }
}