using StoreAPI.DTOs.Carts;
using StoreAPI.Models;
using StoreAPI.Repositories;

namespace StoreAPI.Services;

public class CartService : ICartService
{
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CartService(ICartRepository cartRepository, IProductRepository productRepository, IUserRepository userRepository, IUnitOfWork unitOfWork)
    {
        _cartRepository = cartRepository;
        _productRepository = productRepository;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Cart?> GetCartAsync(int cartId)
    {
        return await _cartRepository.GetCartAsync(cartId);
    }

    public async Task<CartDto?> GetMyCartAsync(int userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if(user == null || user.Cart == null)
        {
            return null;
        }

        var cart = await _cartRepository.GetCartAsync(user.Cart.Id);
        if(cart == null)
        {
            return null;
        }

        var items = cart.Items.Select(item => new CartItemDto
        {
            ProductId = item.ProductId,
            ProductName = item.Product.Name,
            UnitPrice = item.Product.Price,
            Quantity = item.Quantity,
            SubTotal = item.Product.Price * item.Quantity
        }).ToList();

        return new CartDto
        {
            Id = cart.Id,
            Items = items,
            Total = items.Sum(item => item.SubTotal)
        };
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

    public async Task<bool> AddToMyCartAsync(int userId, int productId, int quantity)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if(user == null || user.Cart == null)
        {
            return false;
        }
        return await AddToCartAsync(user.Cart.Id, productId, quantity);
    }

    public async Task<bool> UpdateMyCartItemAsync(int userId, int productId, int quantity)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if(user == null || user.Cart == null)
        {
            return false;
        }

        return await UpdateQuantityAsync(user.Cart.Id, productId, quantity);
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

    public async Task<bool> RemoveMyCartItemAsync(int userId, int productId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if(user == null || user.Cart == null)
        {
            return false;
        }

        return await RemoveFromCartAsync(user.Cart.Id, productId);
    }
}