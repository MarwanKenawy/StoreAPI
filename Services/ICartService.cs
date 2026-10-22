using StoreAPI.DTOs.Carts;
using StoreAPI.Models;

namespace StoreAPI.Services;

public interface ICartService
{
    Task<Cart?> GetCartAsync(int cartId);
    Task<CartDto?> GetMyCartAsync(int userId);
    Task<bool> AddToCartAsync(int cartId, int productId, int quantity);
    Task<bool> AddToMyCartAsync(int userId, int productId, int quantity);
    Task<bool> UpdateMyCartItemAsync(int userId, int productId, int quantity);
    Task<bool> UpdateQuantityAsync(int cartId, int productId, int quantity);
    Task<bool> RemoveFromCartAsync(int cartId, int productId);
    Task<bool> RemoveMyCartItemAsync(int userId, int productId);
}