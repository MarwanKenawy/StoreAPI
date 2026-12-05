using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreAPI.DTOs.Orders;
using StoreAPI.Models;
using StoreAPI.Services;

namespace StoreAPI.Controllers;


[Authorize]
[Route("api/[controller]")]
[ApiController]
public class OrderController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrderController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    private int GetUserId()
    {
        return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }

    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout()
    {
        var userId = GetUserId();

        var result = await _orderService.CheckoutAsync(userId);

        if(!result.Success)
        {
            // return BadRequest(new
            // {
            //     message = result.ErrorMessage
            // });
            return result.Error switch
            {
                CheckoutError.UserOrCartNotFound => NotFound(new {message = result.ErrorMessage}),
                CheckoutError.EmptyCart => BadRequest(new {message = result.ErrorMessage}),
                CheckoutError.ProductUnavailable => NotFound(new {message = result.ErrorMessage}),
                CheckoutError.InsufficientStock => Conflict(new {message = result.ErrorMessage}),
                CheckoutError.ConcurrencyConflict => Conflict(new {message = result.ErrorMessage}),
                _ => BadRequest(new {message = result.ErrorMessage})
            };
        }

        return CreatedAtAction(
            nameof(GetOrderById),
            new { id = result.Order!.Id},
            result.Order
        );
    }

    [HttpGet]
    public async Task<IActionResult> GetMyOrders()
    {
        var userId = GetUserId();
        
        var orders = await _orderService.GetUserOrdersAsync(userId);

        return Ok(orders);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrderById(int id)
    {
        var userId = GetUserId();
        var order = await _orderService.GetOrderByIdAsync(id, userId);
        
        if(order == null)
        {
            return NotFound(new
            {
                message = "Order not found."
            });
        }

        return Ok(order);
    }

    [HttpPut("{id}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateStatus(int id, UpdateOrderStatusDto dto)
    {
        var result = await _orderService.UpdateStatusAsync(id, dto.Status);
        if(!result)
        {
            return BadRequest(new
            {
                message = "Order not found or invalid status."
            });
        }

        return NoContent();
    }

    [HttpGet("all")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllOrders()
    {
        var orders = await _orderService.GetAllOrdersAsync();
        return Ok(orders);
    }

    [HttpPut("{id}/cancel")]
    public async Task<IActionResult> CancelOrder(int id)
    {
        var userId = GetUserId();

        var result = await _orderService.CancelOrderAsync(id, userId);

        if (!result)
        {
            return BadRequest(new
            {
                message = "Order not found or cannot be cancelled."
            });
        }

        return NoContent();
    }

}