using StoreAPI.Models;
namespace StoreAPI.Repositories;
public interface IProductRepository
{
    Task<List<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task<List<Product>> GetPagedAsync(int pageNumber, int pageSize, int? categoryId, decimal? minPrice, decimal? maxPrice, string? search, string? sortBy, string? sortOrder);
    Task<int> GetTotalCountAsync(int? categoryId, decimal? minPrice, decimal? maxPrice, string? search);
    Task AddAsync(Product product);
    void Delete(Product product);
    Task<bool> CategoryExistsAsync(int categoryId);
    Task<bool> HasOrderItemsAsync(int productId);
}