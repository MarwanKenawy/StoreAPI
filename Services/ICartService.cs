using StoreAPI.Models;

namespace StoreAPI.Services;

public interface ICartService
{
    Task<Cart?> GetCartAsync(int cartId);
    Task<bool> AddToCartAsync(int cartId, int productId, int quantity);
    Task<bool> UpdateQuantityAsync(int cartId, int productId, int quantity);
    Task<bool> RemoveFromCartAsync(int cartId, int productId);
}