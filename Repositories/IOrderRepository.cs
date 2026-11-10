using StoreAPI.Models;

namespace StoreAPI.Repositories;

public interface IOrderRepository
{
    Task AddAsync(Order order);
    Task<Order?> GetByIdAsync(int orderId, int userId);
    Task<List<Order>> GetUserOrdersAsync(int userId);
}