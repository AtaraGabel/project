
using DalApi;
using DO;
using Tools;

namespace Dal;

internal class SaleImplementation : ISale
{
    /// <summary>
    /// יוצרת רשומת מבצע חדשה עם מזהה ומוסיפה אותה לאוסף המבצעים
    /// </summary>
    /// <param name="item">אובייקט המבצע ליצירה.</param>
    /// <returns>המזהה החדש שהוקצה למבצע.</returns>
    public int Create(Sale item)
    {
        LogManager.WriteToLog("DalList", "Create", "התחילה יצירת מבצע");

        int id = DataSource.Config.SaleId;
        Sale newSale = item with { Id = id };

        DataSource.Sales.Add(newSale);

        LogManager.WriteToLog("DalList", "Create", "הסתיימה יצירת המבצע");

        return id;
    }

    /// <summary>
    /// מאתרת את המבצע הראשון באוסף שעומד בתנאי הסינון
    /// </summary>
    public Sale? Read(Func<Sale, bool> filter)
    {
        LogManager.WriteToLog("DalList", "Read", "התחילה קריאת מבצע לפי תנאי");

        Sale? result = DataSource.Sales.FirstOrDefault(filter);

        LogManager.WriteToLog("DalList", "Read", "הסתיימה קריאת מבצע לפי תנאי");

        return result;
    }

    /// <summary>
    /// מאתרת מבצע לפי המזהה הייחודי שלו
    /// </summary>
    public Sale? Read(int id)
    {
        LogManager.WriteToLog("DalList", "Read", "התחילה קריאת מבצע לפי מזהה");

        Sale? result = DataSource.Sales.FirstOrDefault(s => s?.Id == id);

        LogManager.WriteToLog("DalList", "Read", "הסתיימה קריאת מבצע לפי מזהה");

        return result;
    }

    /// <summary>
    /// שולפת רשימת מבצעים ממקור הנתונים, עם אפשרות לסינון לפי תנאי
    /// </summary>
    public List<Sale> ReadAll(Func<Sale, bool>? filter = null)
    {
        LogManager.WriteToLog("DalList", "ReadAll", "התחילה קריאת רשימת מבצעים");

        var sales = DataSource.Sales.OfType<Sale>();

        if (filter != null)
            sales = sales.Where(s => filter(s));

        List<Sale> result = sales.ToList();

        LogManager.WriteToLog("DalList", "ReadAll", "הסתיימה קריאת רשימת מבצעים");

        return result;
    }

    /// <summary>
    /// מעדכנת פרטי מבצע קיים בנתונים המעודכנים
    /// </summary>
    public void Update(Sale item)
    {
        LogManager.WriteToLog("DalList", "Update", "התחיל עדכון פרטי מבצע");

        if (!DataSource.Sales.Any(s => s?.Id == item.Id))
            throw new DalDoesNotExistException("Sale does not exist.");

        DataSource.Sales = DataSource.Sales
            .Select(s => s?.Id == item.Id ? item : s)
            .ToList();

        LogManager.WriteToLog("DalList", "Update", "הסתיים עדכון פרטי מבצע");
    }

    /// <summary>
    /// מוחקת מבצע מאוסף המבצעים לפי המזהה שלו
    /// </summary>
    public void Delete(int id)
    {
        LogManager.WriteToLog("DalList", "Delete", "התחילה מחיקת מבצע");

        if (!DataSource.Sales.Any(s => s?.Id == id))
            throw new DalDoesNotExistException("Sale does not exist.");

        DataSource.Sales = DataSource.Sales
            .Where(s => s?.Id != id)
            .ToList();

        LogManager.WriteToLog("DalList", "Delete", "הסתיימה מחיקת מבצע");
    }
}
