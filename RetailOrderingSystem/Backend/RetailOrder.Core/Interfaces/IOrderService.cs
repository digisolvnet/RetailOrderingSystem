using RetailOrder.Core.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RetailOrder.Core.Interfaces
{
    public interface IOrderService
    {
        Task<OrderDto> CreateOrderAsync(CreateOrderDto createOrderDto);
        Task<OrderDto?> GetOrderByIdAsync(int id);
        Task<IReadOnlyList<OrderDto>> GetOrdersForUserAsync(int userId);
        Task<IReadOnlyList<OrderDto>> GetAllOrdersAsync();
        Task<bool> UpdateOrderStatusAsync(int orderId, Enums.OrderStatus newStatus);
    }
}
