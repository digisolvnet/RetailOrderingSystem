namespace RetailOrder.Core.Entities
{
    public class Packaging : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
