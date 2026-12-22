namespace RetailOrder.Core.Entities
{
    public class StoreSetting
    {
        public int Id { get; set; }
        public string ShopName { get; set; } = "RetailOrder";
        public string CurrencyCode { get; set; } = "USD";
    }
}
