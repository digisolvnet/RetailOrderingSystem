using Microsoft.EntityFrameworkCore;
using RetailOrder.Core.DTOs;
using RetailOrder.Core.Entities;
using RetailOrder.Core.Interfaces;
using RetailOrder.Infrastructure.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RetailOrder.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;

        public ProductService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<ProductDto>> GetAllProductsAsync()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Packaging)
                .ToListAsync();

            return products.Select(MapToDto).ToList();
        }

        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Packaging)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return null;
            return MapToDto(product);
        }

        public async Task<ProductDto> CreateProductAsync(SaveProductDto dto)
        {
            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                StockQuantity = dto.StockQuantity,
                ImageUrl = dto.ImageUrl,
                CategoryId = dto.CategoryId,
                BrandId = dto.BrandId,
                PackagingId = dto.PackagingId
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return await GetProductByIdAsync(product.Id) ?? MapToDto(product);
        }

        public async Task<ProductDto?> UpdateProductAsync(int id, SaveProductDto dto)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return null;

            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.StockQuantity = dto.StockQuantity;
            product.ImageUrl = dto.ImageUrl;
            product.CategoryId = dto.CategoryId;
            product.BrandId = dto.BrandId;
            product.PackagingId = dto.PackagingId;

            await _context.SaveChangesAsync();

            return await GetProductByIdAsync(product.Id);
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return false;

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<ProductLookupsDto> GetLookupsAsync()
        {
            return new ProductLookupsDto
            {
                Categories = await _context.Categories.Select(c => new LookupItemDto { Id = c.Id, Name = c.Name }).ToListAsync(),
                Brands = await _context.Brands.Select(b => new LookupItemDto { Id = b.Id, Name = b.Name }).ToListAsync(),
                Packagings = await _context.Packagings.Select(p => new LookupItemDto { Id = p.Id, Name = p.Name }).ToListAsync()
            };
        }

        private static ProductDto MapToDto(Product product)
        {
            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                ImageUrl = product.ImageUrl,
                CategoryId = product.CategoryId,
                CategoryName = product.Category?.Name ?? string.Empty,
                BrandId = product.BrandId,
                BrandName = product.Brand?.Name ?? string.Empty,
                PackagingId = product.PackagingId,
                PackagingName = product.Packaging?.Name ?? string.Empty
            };
        }
    }
}
