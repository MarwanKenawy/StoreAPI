using StoreAPI.Models;

namespace StoreAPI.Repositories;

public interface IOrderRepository
{
    Task AddAsync(Order order);
    Task<Order?> GetByIdAsync(int orderId, int userId);
    Task<Order?> GetByIdAsync(int orderId);
    Task<List<Order>> GetUserOrdersAsync(int userId);
    Task<List<Order>> GetAllAsync();
    Task<Order?> GetOrderForCancellationAsync(int orderId, int userId);
}