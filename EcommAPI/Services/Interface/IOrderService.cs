using EcommAPI.Dto;
using EcommAPI.Models;

namespace EcommAPI.Services.Interface
{
    public interface IOrderService
    {
        Task<Order> CreateOrderAsync(Guid userId, CreateOrderRequest request);
        Task<OrderDto?> GetOrderByIdAsync(Guid orderId);
    }
}
