using Microsoft.EntityFrameworkCore;
using RetailOrder.Core.DTOs;
using RetailOrder.Core.Entities;
using RetailOrder.Core.Enums;
using RetailOrder.Core.Interfaces;
using RetailOrder.Infrastructure.Data;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace RetailOrder.Services.Implementations
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ApplicationDbContext _context;

        public OrderService(IUnitOfWork unitOfWork, ApplicationDbContext context)
        {
            _unitOfWork = unitOfWork;
            _context = context;
        }

        public async Task<OrderDto> CreateOrderAsync(CreateOrderDto createOrderDto)
        {
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);
            var maxTodayToken = await _context.Orders
                .Where(o => o.OrderDate >= today && o.OrderDate < tomorrow)
                .MaxAsync(o => (int?)o.TokenNumber) ?? 0;

            var order = new Order
            {
                UserId = createOrderDto.UserId,
                TokenNumber = maxTodayToken + 1,
                OrderDate = DateTime.Now,
                Status = OrderStatus.Pending,
                TotalAmount = 0
            };

            var productRepo = _unitOfWork.Repository<Product>();

            foreach (var item in createOrderDto.Items)
            {
                var product = await productRepo.GetByIdAsync(item.ProductId);
                if (product == null) throw new Exception($"Product with id {item.ProductId} not found");

                if (product.StockQuantity < item.Quantity)
                    throw new Exception($"Insufficient stock for {product.Name}");

                // Auto reduce stock
                product.StockQuantity -= item.Quantity;
                productRepo.Update(product);

                var orderItem = new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price
                };

                order.OrderItems.Add(orderItem);
                order.TotalAmount += (item.Quantity * product.Price);
            }

            var orderRepo = _unitOfWork.Repository<Order>();
            await orderRepo.AddAsync(order);
            await _unitOfWork.CompleteAsync();

            return await GetOrderByIdAsync(order.Id) ?? throw new Exception("Order creation failed");
        }

        public async Task<IReadOnlyList<OrderDto>> GetAllOrdersAsync(DateTime? date = null)
        {
            var query = _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .AsQueryable();

            if (date.HasValue)
            {
                var dayStart = date.Value.Date;
                var dayEnd = dayStart.AddDays(1);
                query = query.Where(o => o.OrderDate >= dayStart && o.OrderDate < dayEnd);
            }

            var orders = await query
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return orders.Select(MapToDto).ToList();
        }

        public async Task<OrderDto?> GetOrderByIdAsync(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return null;
            return MapToDto(order);
        }

        public async Task<IReadOnlyList<OrderDto>> GetOrdersForUserAsync(int userId, DateTime? date = null)
        {
            var query = _context.Orders
                .Where(o => o.UserId == userId)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .AsQueryable();

            if (date.HasValue)
            {
                var dayStart = date.Value.Date;
                var dayEnd = dayStart.AddDays(1);
                query = query.Where(o => o.OrderDate >= dayStart && o.OrderDate < dayEnd);
            }

            var orders = await query
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return orders.Select(MapToDto).ToList();
        }

        public async Task<bool> UpdateOrderStatusAsync(int orderId, OrderStatus newStatus)
        {
            var order = await _unitOfWork.Repository<Order>().GetByIdAsync(orderId);
            if (order == null) return false;

            order.Status = newStatus;
            _unitOfWork.Repository<Order>().Update(order);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        private static OrderDto MapToDto(Order order)
        {
            return new OrderDto
            {
                Id = order.Id,
                TokenNumber = order.TokenNumber,
                UserId = order.UserId,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                Items = order.OrderItems.Select(oi => new OrderItemDto
                {
                    ProductId = oi.ProductId,
                    ProductName = oi.Product?.Name ?? string.Empty,
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice
                }).ToList()
            };
        }
    }
}
