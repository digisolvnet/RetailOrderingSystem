using RetailOrder.Core.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RetailOrder.Core.Interfaces
{
    public interface IProductService
    {
        Task<IReadOnlyList<ProductDto>> GetAllProductsAsync();
        Task<ProductDto?> GetProductByIdAsync(int id);
        Task<ProductDto> CreateProductAsync(SaveProductDto dto);
        Task<ProductDto?> UpdateProductAsync(int id, SaveProductDto dto);
        Task<bool> DeleteProductAsync(int id);
        Task<ProductLookupsDto> GetLookupsAsync();
    }
}
