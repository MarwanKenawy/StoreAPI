using StoreAPI.Models;

namespace StoreAPI.Repositories;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByEmailAsync(string email);
    Task AddAsync(User user);
    Task<List<User>> GetAllAsync();
    Task<User?> GetByIdForAdminAsync(int id);
    Task<int> CountAdminsAsync();
}