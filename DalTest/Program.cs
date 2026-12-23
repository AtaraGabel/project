using DalApi;
using DO;
using Tools;
using System.Reflection;

namespace DalTest;

internal class Program
{
    private static readonly IDal s_dal = new Dal.DalList();
    private static void Main(string[] args)
    {
        try
        {
            Initialization.Initialize(s_dal);

            int choice;
            do
            {
                choice = PrintMainMenu();

                switch (choice)
                {
                    case 1:
                        EntityMenu("Customer", s_dal.Customer, AskCustomer);
                        break;
                    case 2:
                        EntityMenu("Product", s_dal.Product, AskProduct);
                        break;
                    case 3:
                        EntityMenu("Sale", s_dal.Sale, AskSale);
                        break;
                    case 0:
                        Console.WriteLine("יציאה מהתוכנית.");
                        break;
                    default:
                        Console.WriteLine("בחירה לא תקינה.");
                        break;
                }

            } while (choice != 0);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"שגיאה: {ex.Message}");

            LogManager.WriteToLog(
                MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
                MethodBase.GetCurrentMethod()!.Name,
                ex.Message);
        }

    }
    public static int PrintMainMenu()
    {
        Console.WriteLine("\n--- תפריט ראשי ---");
        Console.WriteLine("1. לקוחות (Customer)");
        Console.WriteLine("2. מוצרים (Product)");
        Console.WriteLine("3. מבצעים (Sale)");
        Console.WriteLine("0. יציאה");
        Console.Write("בחר אפשרות: ");
        int.TryParse(Console.ReadLine(), out int choice);
        return choice;
    }

    public static int PrintSubMenu(string item)
    {
        Console.WriteLine($"\n--- תפריט {item} ---");
        Console.WriteLine("1. הוספה (Create)");
        Console.WriteLine("2. קריאת פריט לפי מזהה (Read)");
        Console.WriteLine("3. קריאת כל הפריטים (ReadAll)");
        Console.WriteLine("4. עדכון (Update)");
        Console.WriteLine("5. מחיקה (Delete)");
        Console.WriteLine("0. חזרה לתפריט הראשי");
        Console.Write("בחר פעולה: ");
        int.TryParse(Console.ReadLine(), out int choice);
        return choice;
    }
    private static void EntityMenu<T>(
            string item,
            ICrud<T> crud,
            Func<int, T> askItem)
    {
        int choice;
        do
        {
            choice = PrintSubMenu(item);

            switch (choice)
            {
                case 1:
                    Create(crud, askItem);
                    break;
                case 2:
                    Read(crud);
                    break;
                case 3:
                    ReadAll(crud);
                    break;
                case 4:
                    Update(crud, askItem);
                    break;
                case 5:
                    Delete(crud);
                    break;
                case 0:
                    break;
                default:
                    Console.WriteLine("בחירה לא תקינה.");
                    break;
            }
        } while (choice != 0);
    }
    private static Customer AskCustomer(int id = 0)
    {
        if (id == 0)
        {
            Console.Write("מזהה לקוח: ");
            int.TryParse(Console.ReadLine(), out id);
        }

        Console.Write("שם לקוח: ");
        string name = Console.ReadLine() ?? string.Empty;

        Console.Write("כתובת: ");
        string address = Console.ReadLine() ?? string.Empty;

        Console.Write("טלפון: ");
        string phone = Console.ReadLine() ?? string.Empty;

        return new Customer
        {
            Id = id,
            Name = name,
            Address = address,
            Phone = phone
        };
    }

    private static Product AskProduct(int id = 0)
    {
        if (id == 0)
        {
            Console.Write("מזהה מוצר: ");
            int.TryParse(Console.ReadLine(), out id);
        }

        Console.Write("שם מוצר: ");
        string name = Console.ReadLine() ?? string.Empty;

        Console.WriteLine("קטגוריות אפשריות:");
        foreach (ProductCategory category in Enum.GetValues<ProductCategory>())
        {
            Console.WriteLine($"{(int)category}. {category}");
        }

        Console.Write("בחרי קטגוריה: ");
        int.TryParse(Console.ReadLine(), out int categoryChoice);
        ProductCategory selectedCategory = (ProductCategory)categoryChoice;

        Console.Write("מחיר: ");
        double.TryParse(Console.ReadLine(), out double price);

        Console.Write("כמות במלאי: ");
        int.TryParse(Console.ReadLine(), out int quantity);

        return new Product
        {
            Id = id,
            Name = name,
            Category = selectedCategory,
            Price = price,
            QuantityInStock = quantity
        };
    }

    private static Sale AskSale(int id = 0)
    {
        if (id == 0)
        {
            Console.Write("מזהה מבצע: ");
            int.TryParse(Console.ReadLine(), out id);
        }

        Console.Write("מזהה מוצר: ");
        int.TryParse(Console.ReadLine(), out int productId);

        Console.Write("כמות מינימלית למבצע: ");
        int.TryParse(Console.ReadLine(), out int requiredQuantity);

        Console.Write("מחיר כולל: ");
        double.TryParse(Console.ReadLine(), out double totalPrice);

        Console.Write("האם המבצע מיועד רק לחברי מועדון? (true/false): ");
        bool.TryParse(Console.ReadLine(), out bool isClubOnly);

        Console.Write("תאריך התחלה: ");
        DateTime.TryParse(Console.ReadLine(), out DateTime startDate);

        Console.Write("תאריך סיום: ");
        DateTime.TryParse(Console.ReadLine(), out DateTime endDate);

        return new Sale
        {
            Id = id,
            ProductId = productId,
            RequiredQuantity = requiredQuantity,
            TotalPrice = totalPrice,
            IsClubOnly = isClubOnly,
            StartDate = startDate,
            EndDate = endDate
        };
    }
    private static void Read<T>(ICrud<T> crud)
    {
        try
        {
            Console.Write("מזהה: ");
            int.TryParse(Console.ReadLine(), out int id);
            T? item = crud.Read(id);
            Console.WriteLine(item is not null ? item.ToString() : "לא נמצא פריט.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);

            LogManager.WriteToLog(
                MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
                MethodBase.GetCurrentMethod()!.Name,
                ex.Message);
        }
    }
    private static void Create<T>(ICrud<T> crud, Func<int, T> askItem)
    {
        try
        {
            T item = askItem(0);
            int id = crud.Create(item);
            Console.WriteLine($"הפריט נוסף בהצלחה. מזהה: {id}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"שגיאה: {ex.Message}");

            LogManager.WriteToLog(
                MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
                MethodBase.GetCurrentMethod()!.Name,
                ex.Message);
        }
    }

    private static void Update<T>(ICrud<T> crud, Func<int, T> askItem)
    {
        try
        {
            Console.Write("הכניסי מזהה לעדכון: ");
            int.TryParse(Console.ReadLine(), out int id);

            T item = askItem(id);
            crud.Update(item);

            Console.WriteLine("הפריט עודכן בהצלחה.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"שגיאה: {ex.Message}");

            LogManager.WriteToLog(
                MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
                MethodBase.GetCurrentMethod()!.Name,
                ex.Message);
        }
    }
    private static void ReadAll<T>(ICrud<T> crud)
    {
        try
        {
            foreach (T item in crud.ReadAll())
                Console.WriteLine(item);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            LogManager.WriteToLog(
                MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
                MethodBase.GetCurrentMethod()!.Name,
                ex.Message);
        }
    }

    private static void Delete<T>(ICrud<T> crud)
    {
        try
        {
            Console.Write("מזהה למחיקה: ");
            int.TryParse(Console.ReadLine(), out int id);
            crud.Delete(id);
            Console.WriteLine("הפריט נמחק.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);

            LogManager.WriteToLog(
                MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
                MethodBase.GetCurrentMethod()!.Name,
                ex.Message);
        }
    }
}
