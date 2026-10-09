using Microsoft.EntityFrameworkCore;
using StoreAPI.Data;
using StoreAPI.Models;

namespace StoreAPI.Repositories;

public class CartRepository : ICartRepository
{
    private readonly AppDbContext _context;
    public CartRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Cart?> GetCartAsync(int cartId)
    {
        return await _context.Carts.Include(c => c.Items).ThenInclude(i => i.Product).FirstOrDefaultAsync(c => c.Id == cartId);
    }

    public Task<CartItem?> GetCartItemAsync(int cartId, int productId)
    {
        return _context.CartItems.FirstOrDefaultAsync(p => p.ProductId == productId && p.CartId == cartId);
    }

    public async Task AddItemAsync(CartItem item)
    {
        await _context.CartItems.AddAsync(item);
    }
    public void RemoveItem(CartItem item)
    {
        _context.CartItems.Remove(item);
    }
}