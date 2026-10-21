using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreAPI.DTOs.Carts;
using StoreAPI.Services;

namespace StoreAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetMyCart()
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if(!int.TryParse(userIdValue, out var userId))
        {
            return Unauthorized();
        }

        var cart = await _cartService.GetMyCartAsync(userId);

        if(cart == null)
        {
            return NotFound("Cart not found.");
        }

        return Ok(cart);
    }

    [HttpPost("items")]
    public async Task<IActionResult> AddItem(AddCartItemDto dto)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if(!int.TryParse(userIdValue, out var userId))
        {
            return Unauthorized();
        }

        var added = await _cartService.AddToMyCartAsync(userId, dto.productId, dto.Quantity);

        if (!added)
        {
            return BadRequest("Unable to add item. Check product, stock, or cart.");
        }

        return Ok("Item added to cart successfully.");
    }
}