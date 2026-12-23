using DalApi;
using DO;
using Tools;

namespace Dal;

internal class ProductImplementation : IProduct
{
    /// <summary>
    /// מוסיפה מוצר חדש לאוסף המוצרים ומתעדת את התחלת וסיום הפעולה בלוג
    /// </summary>
    /// <param name="item">אובייקט המוצר להוספה</param>
    /// <returns>מזהה המוצר</returns>
    /// <exception cref="DalAlreadyExistsException">אם כבר קיים מוצר עם אותו מזהה</exception>
    public int Create(Product item)
    {
        LogManager.WriteToLog("DalList", "Create", "התחילה יצירת מוצר");

        if (DataSource.Products.Any(p => p?.Id == item.Id))
            throw new DalAlreadyExistsException("Product already exists.");

        DataSource.Products.Add(item);

        LogManager.WriteToLog("DalList", "Create", "הסתיימה יצירת המוצר");
        return item.Id;
    }

    /// <summary>
    /// מאתרת מוצר לפי מזהה ייחודי באוסף המוצרים
    /// </summary>
    /// <param name="id">המזהה הייחודי של המוצר לחיפוש</param>
    /// <returns>אובייקט המוצר המתאים אם נמצא</returns>
    public Product? Read(int id)
    {
        LogManager.WriteToLog("DalList", "Read", "התחילה קריאת מוצר לפי מזהה");

        Product? result = DataSource.Products.FirstOrDefault(p => p?.Id == id);

        LogManager.WriteToLog("DalList", "Read", "הסתיימה קריאת מוצר לפי מזהה");
        return result;
    }

    public Product? Read(Func<Product, bool> filter)
    {
        LogManager.WriteToLog("DalList", "Read", "התחילה קריאת מוצר לפי תנאי");

        Product? result = DataSource.Products.FirstOrDefault(filter);

        LogManager.WriteToLog("DalList", "Read", "הסתיימה קריאת מוצר לפי תנאי");
        return result;
    }

    /// <summary>
    /// שולפת רשימת מוצרים מתוך מקור הנתונים, עם אפשרות לסינון לפי תנאי
    /// </summary>
    /// <param name="filter">תנאי סינון לשליפה</param>
    /// <returns>רשימה של כל המוצרים שעמדו בתנאי</returns>
    public List<Product> ReadAll(Func<Product, bool>? filter = null)
    {
        LogManager.WriteToLog("DalList", "ReadAll", "התחילה קריאת רשימת מוצרים");

        var products = DataSource.Products.OfType<Product>();

        if (filter != null)
            products = products.Where(p => filter(p));

        List<Product> result = products.ToList();

        LogManager.WriteToLog("DalList", "ReadAll", "הסתיימה קריאת רשימת מוצרים");
        return result;
    }

    /// <summary>
    /// מעדכנת פרטי מוצר קיים בנתונים החדשים ומתעדת את תהליך העדכון בלוג
    /// </summary>
    /// <param name="item">אובייקט המוצר המעודכן</param>
    /// <exception cref="DalDoesNotExistException">כאשר לא קיים מוצר עם המזהה המבוקש במערכת</exception>
    public void Update(Product item)
    {
        LogManager.WriteToLog("DalList", "Update", "התחיל עדכון פרטי מוצר");

        if (!DataSource.Products.Any(p => p?.Id == item.Id))
            throw new DalDoesNotExistException("Product does not exist.");

        DataSource.Products = DataSource.Products
            .Select(p => p?.Id == item.Id ? item : p)
            .ToList();

        LogManager.WriteToLog("DalList", "Update", "הסתיים עדכון פרטי מוצר");
    }

    /// <summary>
    /// מוחקת מוצר מאוסף המוצרים לפי המזהה שלו
    /// </summary>
    /// <param name="id">המזהה הייחודי של המוצר למחיקה</param>
    /// <exception cref="DalDoesNotExistException">כאשר לא קיים מוצר עם המזהה המבוקש במערכת</exception>
    public void Delete(int id)
    {
        LogManager.WriteToLog("DalList", "Delete", "התחילה מחיקת מוצר");

        if (!DataSource.Products.Any(p => p?.Id == id))
            throw new DalDoesNotExistException("Product does not exist.");

        DataSource.Products = DataSource.Products
            .Where(p => p?.Id != id)
            .ToList();

        LogManager.WriteToLog("DalList", "Delete", "הסתיימה מחיקת המוצר");
    }
}