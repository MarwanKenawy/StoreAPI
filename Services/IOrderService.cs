using StoreAPI.DTOs.Orders;

namespace StoreAPI.Services;

public interface IOrderService
{
    Task<CheckoutResult> CheckoutAsync(int userId);
    Task<OrderDto?> GetOrderByIdAsync(int orderId, int userId);
    Task<List<OrderDto>> GetUserOrdersAsync(int userId);
    Task<bool> UpdateStatusAsync(int orderId, string status);
    Task<List<OrderDto>> GetAllOrdersAsync();
    Task<bool> CancelOrderAsync(int orderId, int userId);
}