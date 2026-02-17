using EcommAPI.DatabaseContext;
using EcommAPI.Dto;
using EcommAPI.Models;
using EcommAPI.Services.Interface;
using Microsoft.EntityFrameworkCore;

namespace EcommAPI.Services
{
    public class OrderService : IOrderService
    {
        private readonly AppDbContext _context;
        public OrderService(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }


        public async Task<Order> CreateOrderAsync(Guid userId, CreateOrderRequest request)
        {
            var order = new Order() { 
            Id = Guid.NewGuid(),
            UserId = userId,
            OrderNumber = $"ORD-{DateTime.UtcNow.Ticks}",
            ShippingAddress = request.ShippingAddress,
            Status = "Pending",
            CreatedAt = DateTime.UtcNow,
            Items = new List<OrderItem>()
            };
            decimal totalAmount = 0;
            foreach (var item in request.Items) {
                var product = await GetProductById(item.ProductId);
                if (product == null || !product.IsActive)
                {
                    throw new Exception("Invalid product");
                }
                if (product.Stock < item.Quantity)
                    throw new Exception("Insufficient stock");
                var orderItem = new OrderItem()
                {
                    Id = Guid.NewGuid(),
                    OrderId = order.Id,
                    ProductId = product.Id,
                    ProductName = product.Name,     // Snapshot
                    UnitPrice = product.Price,      // Snapshot
                    Quantity = item.Quantity
                };
                totalAmount += product.Price * item.Quantity;
                order.Items.Add(orderItem);
            }
            order.TotalAmount = totalAmount;
            _context.orders.Add(order);
            await _context.SaveChangesAsync();

            return order;

        }

        private async Task<Products?> GetProductById(Guid ProductId)
        {
            var product = await _context.products
                                        .FirstOrDefaultAsync(p => p.Id == ProductId);
            return product;
        }
        public async Task<OrderDto?> GetOrderByIdAsync(Guid orderId)
        {
            var order = await _context.orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
                return null;

            var result = new OrderDto
            {
                Id = order.Id,
                OrderDate = order.CreatedAt,
                TotalPrice = order.TotalAmount,
                Items = order.Items.Select(i => new OrderItemDto
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    Price = i.UnitPrice
                }).ToList()
            };

            return result;
        }
    }
}
