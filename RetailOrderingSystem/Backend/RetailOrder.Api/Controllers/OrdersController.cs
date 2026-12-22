using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using RetailOrder.Api.Hubs;
using RetailOrder.Core.DTOs;
using RetailOrder.Core.Enums;
using RetailOrder.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RetailOrder.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly IHubContext<StoreHub> _hub;

        public OrdersController(IOrderService orderService, IHubContext<StoreHub> hub)
        {
            _orderService = orderService;
            _hub = hub;
        }

        [HttpPost]
        public async Task<ActionResult<OrderDto>> CreateOrder(CreateOrderDto createOrderDto)
        {
            // For hackathon simplicity, we might get user id from DTO or Claims
            var order = await _orderService.CreateOrderAsync(createOrderDto);
            await _hub.Clients.All.SendAsync("OrdersUpdated");
            return CreatedAtAction(nameof(GetOrderById), new { id = order.Id }, order);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDto>> GetOrderById(int id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null) return NotFound();
            return Ok(order);
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IReadOnlyList<OrderDto>>> GetOrdersForUser(int userId, [FromQuery] DateTime? date = null)
        {
            var orders = await _orderService.GetOrdersForUserAsync(userId, date);
            return Ok(orders);
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<ActionResult<IReadOnlyList<OrderDto>>> GetAllOrders([FromQuery] DateTime? date = null)
        {
            var orders = await _orderService.GetAllOrdersAsync(date);
            return Ok(orders);
        }

        [HttpPut("{id}/status")]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] OrderStatus newStatus)
        {
            var success = await _orderService.UpdateOrderStatusAsync(id, newStatus);
            if (!success) return NotFound();
            await _hub.Clients.All.SendAsync("OrdersUpdated");
            return NoContent();
        }
    }
}
