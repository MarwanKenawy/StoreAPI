using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
}