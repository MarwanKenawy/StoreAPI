using StoreAPI.DTOs.Common;
using StoreAPI.DTOs.Products;

namespace StoreAPI.Services;

public interface IProductService
{
    Task<List<ProductDto>> GetAllAsync();
    Task<PagedResult<ProductDto>> GetPagedAsync(int pageNumber, int pageSize, int? categoryId, decimal? minPrice, decimal? maxPrice, string? search, string? sortBy, string? sortOrder);
    Task<ProductDto?> GetByIdAsync(int id);
    Task<ProductDto?> CreateAsync(CreateProductDto dto);
    Task<ProductUpdateResult> UpdateAsync(int id, UpdateProductDto dto);
    Task<ProductDeleteResult> Delete(int id);
}