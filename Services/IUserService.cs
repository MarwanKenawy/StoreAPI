using StoreAPI.DTOs.Users;

namespace StoreAPI.Services;

public interface IUserService
{
    Task<UserDto?> RegisterAsync(RegisterUserDto dto);
    Task<string?> LoginAsync(LoginUserDto dto);
    Task<List<UserDto>> GetAllUsersAsync();
    Task<UserDto?> GetUserByIdAsync(int id);
    Task<bool> UpdateUserRoleAsync(int id, string role);
}