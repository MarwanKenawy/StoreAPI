using StoreAPI.Models;
namespace StoreAPI.Repositories;
public interface IProductRepository
{
    Task<List<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task<List<Product>> GetPagedAsync(int pageNumber, int pageSize, int? categoryId, decimal? minPrice, decimal? maxPrice);
    Task<int> GetTotalCountAsync(int? categoryId, decimal? minPrice, decimal? maxPrice);
    Task AddAsync(Product product);
    void Delete(Product product);
}