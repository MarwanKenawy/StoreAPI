using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace StoreAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthTestController : ControllerBase
{
    [Authorize]
    [HttpGet("protected")]
    public IActionResult Protected()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var name = User.FindFirstValue(ClaimTypes.Name);

        return Ok(new
        {
            Message = "You are authenticated!",
            UserId = userId,
            Name = name
        });
    }
}