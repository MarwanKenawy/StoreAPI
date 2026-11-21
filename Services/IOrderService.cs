using StoreAPI.DTOs.Orders;

namespace StoreAPI.Services;

public interface IOrderService
{
    Task<OrderDto?> CheckoutAsync(int userId);
    Task<OrderDto?> GetOrderByIdAsync(int orderId, int userId);
    Task<List<OrderDto>> GetUserOrdersAsync(int userId);
}