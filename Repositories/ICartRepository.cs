using StoreAPI.Models;

namespace StoreAPI.Repositories;

public interface ICartRepository
{
    Task<Cart?> GetCartAsync(int cartId);
    Task<CartItem?> GetCartItemAsync(int cartId, int productId);
    Task AddItemAsync(CartItem item);
    void RemoveItem(CartItem item);
}