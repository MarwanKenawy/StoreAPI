using StoreAPI.Models;
using StoreAPI.Repositories;

namespace StoreAPI.Services;

public class CartService : ICartService
{
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CartService(ICartRepository cartRepository, IProductRepository productRepository, IUnitOfWork unitOfWork)
    {
        _cartRepository = cartRepository;
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Cart?> GetCartAsync(int cartId)
    {
        return await _cartRepository.GetCartAsync(cartId);
    }

    public async Task<bool> AddToCartAsync(int cartId, int productId, int quantity)
    {
        if(quantity <= 0)
        {
            return false;
        }

        var product = await _productRepository.GetByIdAsync(productId);

        if(product == null)
        {
            return false;
        }

        if(product.Quantity < quantity)
        {
            return false;
        }

        var existingItem = await _cartRepository.GetCartItemAsync(cartId, productId);

        if(existingItem != null)
        {
            if(existingItem.Quantity + quantity > product.Quantity)
            {
                return false;
            }

            existingItem.Quantity += quantity;
        }
        else
        {
            var item = new CartItem
            {
                CartId = cartId,
                ProductId = productId,
                Quantity = quantity
            };

            await _cartRepository.AddItemAsync(item);
        }

        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<bool> UpdateQuantityAsync(int cartId, int productId, int quantity)
    {
        if(quantity <= 0)
        {
            return false;
        }

        var item = await _cartRepository.GetCartItemAsync(cartId, productId);
        if(item == null)
        {
            return false;
        }

        var product = await _productRepository.GetByIdAsync(productId);
        if(product == null)
        {
            return false;
        }
        if(product.Quantity < quantity)
        {
            return false;
        }

        item.Quantity = quantity;

        await _unitOfWork.SaveChangesAsync();
        
        return true;
    }

    public async Task<bool> RemoveFromCartAsync(int cartId, int productId)
    {
        var item = await _cartRepository.GetCartItemAsync(cartId, productId);
        if(item == null)
        {
            return false;
        }

        _cartRepository.RemoveItem(item);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }
}