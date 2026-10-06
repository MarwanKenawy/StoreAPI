using Microsoft.AspNetCore.Mvc;
using StoreAPI.DTOs.Users;
using StoreAPI.Services;

namespace StoreAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterUserDto dto)
    {
        var user = await _userService.RegisterAsync(dto);

        if(user == null)
        {
            return BadRequest("Email is already registered.");
        }

        return Ok(user);
    }
}