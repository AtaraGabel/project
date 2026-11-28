using DalApi;
using DO;

namespace DalTest;

public static class Initialization
{
    private static IDal s_dal = null!;

    private static void createProducts()
    {
        s_dal.Product.Create(new Product(100001, "Sofa", ProductCategory.LivingRoom, 4500, 5));
        s_dal.Product.Create(new Product(100002, "Armchair", ProductCategory.LivingRoom, 1800, 8));
        s_dal.Product.Create(new Product(100003, "Coffee Table", ProductCategory.LivingRoom, 950, 12));
        s_dal.Product.Create(new Product(100004, "TV Cabinet", ProductCategory.LivingRoom, 2200, 4));

        s_dal.Product.Create(new Product(100005, "Double Bed", ProductCategory.Bedroom, 3200, 6));
        s_dal.Product.Create(new Product(100006, "Nightstand", ProductCategory.Bedroom, 550, 15));
        s_dal.Product.Create(new Product(100007, "Dresser", ProductCategory.Bedroom, 1700, 3));
        s_dal.Product.Create(new Product(100008, "Mattress", ProductCategory.Bedroom, 2100, 9));

        s_dal.Product.Create(new Product(100009, "Dining Table", ProductCategory.DiningRoom, 2800, 4));
        s_dal.Product.Create(new Product(100010, "Dining Chair", ProductCategory.DiningRoom, 450, 25));
        s_dal.Product.Create(new Product(100011, "Buffet", ProductCategory.DiningRoom, 1900, 7));
        s_dal.Product.Create(new Product(100012, "Bar Stool", ProductCategory.DiningRoom, 380, 10));

        s_dal.Product.Create(new Product(100013, "Office Desk", ProductCategory.Office, 1600, 8));
        s_dal.Product.Create(new Product(100014, "Office Chair", ProductCategory.Office, 850, 12));
        s_dal.Product.Create(new Product(100015, "Bookcase", ProductCategory.Office, 1100, 5));
        s_dal.Product.Create(new Product(100016, "Filing Cabinet", ProductCategory.Office, 1250, 2));

        s_dal.Product.Create(new Product(100017, "Wardrobe", ProductCategory.Storage, 2600, 4));
        s_dal.Product.Create(new Product(100018, "Storage Shelves", ProductCategory.Storage, 700, 14));
        s_dal.Product.Create(new Product(100019, "Shoe Cabinet", ProductCategory.Storage, 900, 6));
        s_dal.Product.Create(new Product(100020, "Storage Chest", ProductCategory.Storage, 500, 0));
    }

    private static void createSales()
    {
        s_dal.Sale.Create(new Sale(0, 100001, 2, 8000, false, DateTime.Today, DateTime.Today.AddMonths(1)));
        s_dal.Sale.Create(new Sale(0, 100009, 1, 2400, true, DateTime.Today, DateTime.Today.AddMonths(2)));
        s_dal.Sale.Create(new Sale(0, 100013, 1, 1350, false, DateTime.Today, DateTime.Today.AddMonths(1)));
        s_dal.Sale.Create(new Sale(0, 100006, 2, 950, true, DateTime.Today, DateTime.Today.AddMonths(3)));
        s_dal.Sale.Create(new Sale(0, 100010, 4, 1500, false, DateTime.Today, DateTime.Today.AddMonths(1)));
    }

    private static void createCustomers()
    {
        s_dal.Customer.Create(new Customer(200000001, "David Cohen", "Tel Aviv", "050-0000001"));
        s_dal.Customer.Create(new Customer(200000002, "Sarah Levi", "Haifa", "050-0000002"));
        s_dal.Customer.Create(new Customer(200000003, "Moshe Israel", "Jerusalem", "050-0000003"));
        s_dal.Customer.Create(new Customer(200000004, "Rachel David", "Petah Tikva", "050-0000004"));
        s_dal.Customer.Create(new Customer(200000005, "Yael Mizrahi", "Netanya", "050-0000005"));
        s_dal.Customer.Create(new Customer(200000006, "Avi Peretz", "Ashdod", "050-0000006"));
        s_dal.Customer.Create(new Customer(200000007, "Noa Shahar", "Rishon LeZion", "050-0000007"));
        s_dal.Customer.Create(new Customer(200000008, "Eitan Bar", "Rehovot", "050-0000008"));
        s_dal.Customer.Create(new Customer(200000009, "Maya Azulay", "Herzliya", "050-0000009"));
        s_dal.Customer.Create(new Customer(200000010, "Omer Katz", "Holon", "050-0000010"));
        s_dal.Customer.Create(new Customer(200000011, "Tamar Shapiro", "Kfar Saba", "050-0000011"));
        s_dal.Customer.Create(new Customer(200000012, "Daniel Gold", "Ramat Gan", "050-0000012"));
        s_dal.Customer.Create(new Customer(200000013, "Michal Barak", "Modiin", "050-0000013"));
        s_dal.Customer.Create(new Customer(200000014, "Yosef Romano", "Be'er Sheva", "050-0000014"));
        s_dal.Customer.Create(new Customer(200000015, "Hila Friedman", "Ashkelon", "050-0000015"));
    }

    public static void Initialize(IDal dal)
    {
        s_dal = dal;

        createProducts();
        createSales();
        createCustomers();
    }
}