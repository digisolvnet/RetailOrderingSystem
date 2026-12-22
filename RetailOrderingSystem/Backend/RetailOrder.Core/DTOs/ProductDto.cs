using System.Collections.Generic;

namespace RetailOrder.Core.DTOs
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int BrandId { get; set; }
        public string BrandName { get; set; } = string.Empty;
        public int PackagingId { get; set; }
        public string PackagingName { get; set; } = string.Empty;
    }

    public class SaveProductDto
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public int CategoryId { get; set; } = 1;
        public int BrandId { get; set; } = 1;
        public int PackagingId { get; set; } = 1;
    }

    public class LookupItemDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class ProductLookupsDto
    {
        public List<LookupItemDto> Categories { get; set; } = new();
        public List<LookupItemDto> Brands { get; set; } = new();
        public List<LookupItemDto> Packagings { get; set; } = new();
    }
}
