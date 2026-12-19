using StoreAPI.DTOs.Categories;

namespace StoreAPI.Services;

public interface ICategoryService
{
    Task<List<CategoryDto>> GetAllAsync();
    Task<CategoryDto?> GetByIdAsync(int id);
    Task<CategoryDto?> CreateAsync(CreateCategoryDto dto);
    Task<CategoryUpdateResult> UpdateAsync(int id, UpdateCategoryDto dto);
    Task<CategoryDeleteResult> DeleteAsync(int id);
}