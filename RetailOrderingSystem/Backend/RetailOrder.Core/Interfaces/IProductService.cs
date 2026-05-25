using RetailOrder.Core.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RetailOrder.Core.Interfaces
{
    public interface IProductService
    {
        Task<IReadOnlyList<ProductDto>> GetAllProductsAsync();
        Task<ProductDto?> GetProductByIdAsync(int id);
    }
}
