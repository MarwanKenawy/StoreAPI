using StoreAPI.Models;

namespace StoreAPI.Repositories;

public interface ICategoryRepository
{
    Task<List<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(int id);
    Task<bool> HasProductsAsync(int categoryId);
    Task AddAsync(Category category);
    void Delete(Category category);
}