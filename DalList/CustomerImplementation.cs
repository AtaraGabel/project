using Tools;
using DalApi;
using DO;
namespace Dal;

internal class CustomerImplementation : ICustomer
{
    /// <summary>
    /// מוסיפה לקוח חדש לאוסף הלקוחות ומתעדת את התחלת וסיום הפעולה בלוג
    /// </summary>
    /// <param name="item">אובייקט הלקוח להוספה</param>
    /// <returns>מזהה הלקוח</returns>
    /// <exception cref="DalAlreadyExistsException"> אם כבר קיים לקוח עם אותו מזהה</exception>
    public int Create(Customer item)
    {
        LogManager.WriteToLog("DalList", "Create", "התחילה יצירת לקוח");
        if (DataSource.Customers.Any(c => c?.Id == item.Id))
            throw new DalAlreadyExistsException("Customer already exists.");

        DataSource.Customers.Add(item);
        LogManager.WriteToLog("DalList", "Create", "יצירת הלקוח הסתיימה");
        return item.Id;
    }
    /// <summary>
    /// מאתרת לקוח לפי מזהה ייחודי באוסף הלקוחות
    /// </summary>
    /// <param name="id">המזהה הייחודי של הלקוח לחיפוש</param>
    /// <returns>אובייקט הלקוח המתאים אם נמצא</returns>
    public Customer? Read(int id)
    {
        LogManager.WriteToLog("DalList", "Read", "התחילה קריאת לקוח לפי מזהה");
        Customer? result = DataSource.Customers.FirstOrDefault(c => c?.Id == id);

        LogManager.WriteToLog("DalList", "Read", "הסתיימה קריאת לקוח לפי מזהה");

        return result;
    }
    /// <summary>
    /// מאתרת את הלקוח הראשון באוסף שעומד בתנאי הסינון שסופק
    /// </summary>
    /// <param name="filter">פונקציית תנאי לבדיקת כל לקוח</param>
    /// <returns>הלקוח הראשון שמקיים את התנאי</returns>
    public Customer? Read(Func<Customer, bool> filter)
    {
        LogManager.WriteToLog("DalList", "Read", "התחילה קריאת לקוח לפי תנאי");
        Customer? answer = DataSource.Customers.FirstOrDefault(filter);
        LogManager.WriteToLog("DalList", "Read", "הסתיימה קריאת לקוח לפי תנאי");
        return answer;
    }
    /// <summary>
    ///  שולפת רשימת לקוחות ממקור הנתונים, עם אפשרות לסינון לפי תנאי
    /// </summary>
    /// <param name="filter">תנאי סינון לשליפה</param>
    /// <returns>רשימה של כל הלקוחות שעמדו בתנאי</returns>
    public List<Customer> ReadAll(Func<Customer, bool>? filter = null)
    {
        LogManager.WriteToLog("DalList", "ReadAll", "התחילה קריאת רשימת לקוחות");

        var customers = DataSource.Customers.OfType<Customer>();

        if (filter != null)
            customers = customers.Where(c => filter(c));

        List<Customer> result = customers.ToList();

        LogManager.WriteToLog("DalList", "ReadAll", "הסתיימה קריאת רשימת לקוחות");

        return result;
    }
    /// <summary>
    /// מעדכנת פרטי לקוח קיים בנתונים החדשים ומתעדת את תהליך העדכון בלוג
    /// </summary>
    /// <param name="item">אובייקט הלקוח המעודכן</param>
    /// <exception cref="DalDoesNotExistException">כאשר לא קיים לקוח עם המזהה המבוקש במערכת</exception>
    public void Update(Customer item)
    {
        LogManager.WriteToLog("DalList", "Update", "התחיל עדכון פרטי לקוח");
        if (!DataSource.Customers.Any(c => c?.Id == item.Id))
            throw new DalDoesNotExistException("Customer does not exist.");

        DataSource.Customers = DataSource.Customers
            .Select(c => c?.Id == item.Id ? item : c)
            .ToList();
         LogManager.WriteToLog("DalList", "Update", "הסתיים עדכון פרטי לקוח");
    }
    /// <summary>
    ///  מסירה לקוח מאוסף הלקוחות לפי המזהה שלו ומתעדת את המחיקה בלוג
    /// </summary>
    /// <param name="id">המזהה הייחודי של הלקוח למחיקה</param>
    /// <exception cref="DalDoesNotExistException">כאשר לא קיים לקוח עם המזהה המבוקש במערכת</exception>
    public void Delete(int id)
    {
        LogManager.WriteToLog("DalList", "Delete", "התחילה מחיקת לקוח");
        if (!DataSource.Customers.Any(c => c?.Id == id))
            throw new DalDoesNotExistException("Customer does not exist.");

        DataSource.Customers = DataSource.Customers
            .Where(c => c?.Id != id)
            .ToList();
        LogManager.WriteToLog("DalList", "Delete", "הסתיימה מחיקת לקוח");
    }
}