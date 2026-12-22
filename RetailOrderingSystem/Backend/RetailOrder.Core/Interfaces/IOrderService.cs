using RetailOrder.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RetailOrder.Core.Interfaces
{
    public interface IOrderService
    {
        Task<OrderDto> CreateOrderAsync(CreateOrderDto createOrderDto);
        Task<OrderDto?> GetOrderByIdAsync(int id);
        Task<IReadOnlyList<OrderDto>> GetOrdersForUserAsync(int userId, DateTime? date = null);
        Task<IReadOnlyList<OrderDto>> GetAllOrdersAsync(DateTime? date = null);
        Task<bool> UpdateOrderStatusAsync(int orderId, Enums.OrderStatus newStatus);
    }
}
