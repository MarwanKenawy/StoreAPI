using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using StoreAPI.DTOs.Orders;
using StoreAPI.Models;
using StoreAPI.Repositories;

namespace StoreAPI.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IUserRepository _userRepository;
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public OrderService(IOrderRepository orderRepository, IUserRepository userRepository, ICartRepository cartRepository, IProductRepository productRepository, IUnitOfWork unitOfWork)
    {
        _orderRepository = orderRepository;
        _userRepository = userRepository;
        _cartRepository = cartRepository;
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<CheckoutResult> CheckoutAsync(int userId)
    {
        await using var transaction = await _unitOfWork.BeginTransactionAsync();
        var user = await _userRepository.GetByIdAsync(userId);

        try
        {

            if(user == null || user.Cart == null)
            {
                return new CheckoutResult
                {
                    Success = false,
                    Error = CheckoutError.UserOrCartNotFound,
                    ErrorMessage = "User or cart not found."
                };
            }

            var cart = await _cartRepository.GetCartAsync(user.Cart.Id);

            if(cart == null || !cart.Items.Any())
            {
                return new CheckoutResult
                {
                    Success = false,
                    Error = CheckoutError.EmptyCart,
                    ErrorMessage = "Your cart is empty."
                };
            }

            foreach(var item in cart.Items)
            {
                if(item.Product == null)
                {
                    return new CheckoutResult
                    {
                        Success = false,
                        Error = CheckoutError.ProductUnavailable,
                        ErrorMessage = "One or more producs are unavailable."
                    };
                }

                if(item.Quantity <= 0 || item.Quantity > item.Product.Quantity)
                {
                    return new CheckoutResult
                    {
                        Success = false,
                        Error = CheckoutError.InsufficientStock,
                        ErrorMessage = $"Insufficient stock for {item.Product.Name}"
                    };
                }
            }

            var order = new Order {UserId = userId, CreatedAt = DateTime.UtcNow, Status = "Pending", Items = cart.Items.Select(item  => new OrderItem{ProductId = item.ProductId, ProductName = item.Product.Name, UnitPrice = item.Product.Price, Quantity = item.Quantity}).ToList()};

            order.Total = order.Items.Sum(item => item.UnitPrice * item.Quantity);

            await _orderRepository.AddAsync(order);

            foreach(var item in cart.Items)
            {
                item.Product.Quantity -= item.Quantity;
            }

            foreach(var item in cart.Items.ToList())
            {
                _cartRepository.RemoveItem(item);
            }
        

            await _unitOfWork.SaveChangesAsync();
            await transaction.CommitAsync();

            return new CheckoutResult
            {
                Success = true,
                Error = CheckoutError.None,
                Order = new OrderDto
                {
                    Id = order.Id, 
                    CreatedAt = order.CreatedAt, 
                    Total = order.Total, 
                    Status = order.Status, 
                    Items = order.Items.Select(item => new OrderItemDto
                    {
                        ProductId = item.ProductId,
                        ProductName = item.ProductName,
                        UnitPrice = item.UnitPrice,
                        Quantity = item.Quantity,
                        SubTotal = item.UnitPrice * item.Quantity
                    }).ToList()
                }
            };
        }
        catch (DbUpdateConcurrencyException)
        {
            await transaction.RollbackAsync();
            return new CheckoutResult
            {
                Success = false,
                Error = CheckoutError.ConcurrencyConflict,
                ErrorMessage = "Stock changed during checkout. Please review your cart and try again."
            };
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<OrderDto?> GetOrderByIdAsync(int orderId, int userId)
    {
        var order = await _orderRepository.GetByIdAsync(orderId, userId);

        if(order == null)
        {
            return null;
        }

        return new OrderDto
        {
          Id = order.Id,
          UserId = order.UserId,
          CustomerName = order.User.Name,
          CustomerEmail = order.User.Email,
          CreatedAt = order.CreatedAt,
          Total = order.Total,
          Status = order.Status,
          Items = order.Items.Select(item => new OrderItemDto
          {
              ProductId = item.ProductId,
              ProductName = item.ProductName,
              UnitPrice = item.UnitPrice,
              Quantity = item.Quantity,
              SubTotal = item.UnitPrice * item.Quantity
          }).ToList()  
        };
    }

    public async Task<List<OrderDto>> GetUserOrdersAsync(int userId)
    {
        var orders = await _orderRepository.GetUserOrdersAsync(userId);
        return orders.Select(order => new OrderDto
        {
            Id = order.Id,
            UserId = order.UserId,
            CustomerName = order.User.Name,
            CustomerEmail = order.User.Email,
            CreatedAt = order.CreatedAt,
            Total = order.Total,
            Status = order.Status,
            Items = order.Items.Select(item => new OrderItemDto
            {
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                UnitPrice = item.UnitPrice,
                Quantity = item.Quantity,
                SubTotal = item.UnitPrice * item.Quantity
            }).ToList()
        }).ToList();
    }

    public async Task<bool> UpdateStatusAsync(int orderId, string status)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);

        if(order == null)
        {
            return false;
        }

        var allowedTransitions = new Dictionary<string, string[]>
        {
            {"Pending", new[] {"Processing"}},
            {"Processing", new[] {"Shipped"}},
            {"Shipped", new[] {"Delivered"}},
            {"Delivered", Array.Empty<string>()},
            {"Cancelled", Array.Empty<string>()}
        };

        if(!allowedTransitions.TryGetValue(order.Status, out var nextStatuses))
        {
            return false;
        }

        if (!nextStatuses.Contains(status))
        {
            return false;
        }

        order.Status = status;
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<List<OrderDto>> GetAllOrdersAsync()
    {
        var orders = await _orderRepository.GetAllAsync();

        return orders.Select(order => new OrderDto
        {
            Id = order.Id,
            UserId = order.UserId,
            CustomerName = order.User.Name,
            CustomerEmail = order.User.Email,
            CreatedAt = order.CreatedAt,
            Total = order.Total,
            Status = order.Status,
            Items = order.Items.Select(item => new OrderItemDto
            {
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                UnitPrice = item.UnitPrice,
                Quantity = item.Quantity,
                SubTotal = item.UnitPrice * item.Quantity
            }).ToList()
        }).ToList();
    }

    public async Task<bool> CancelOrderAsync(int orderId, int userId)
    {
        await using var transaction = await _unitOfWork.BeginTransactionAsync();

        try
        {
            var order = await _orderRepository.GetOrderForCancellationAsync(orderId, userId);

            if(order == null || order.Status != "Pending")
            {
                await transaction.RollbackAsync();
                return false;
            }

            foreach(var item in order.Items)
            {
                item.Product.Quantity += item.Quantity;
            }

            order.Status = "Cancelled";

            await _unitOfWork.SaveChangesAsync();
            await transaction.CommitAsync();
            
            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

}