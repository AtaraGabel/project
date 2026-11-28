namespace Dal;

internal static class DataSource
{
    internal static List<DO.Product?> Products = new();
    internal static List<DO.Sale?> Sales = new();
    internal static List<DO.Customer?> Customers = new();

    internal static class Config
    {
        internal const int StartSaleId = 1;

        private static int s_saleId = StartSaleId;

        internal static int SaleId => s_saleId++;
    }
}