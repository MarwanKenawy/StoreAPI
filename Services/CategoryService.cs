using StoreAPI.DTOs.Categories;
using StoreAPI.Models;
using StoreAPI.Repositories;

namespace StoreAPI.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repository;
    private readonly IUnitOfWork _unitofwork;

    public CategoryService(ICategoryRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitofwork = unitOfWork;
    }

    public async Task<List<CategoryDto>> GetAllAsync()
    {
        var result = await _repository.GetAllAsync();
        return result.Select(c => new CategoryDto
        {
            Id = c.Id,
            Name = c.Name
        }).ToList();
    }

    public async Task<CategoryDto?> GetByIdAsync(int id)
    {
        if (id <= 0)
        {
            return null;
        }

        var result = await _repository.GetByIdAsync(id);
        if(result == null)
        {
            return null;
        }
        var dto = new CategoryDto
        {
            Id = result.Id,
            Name = result.Name,
        };
        return dto;
    }
    
    public async Task<CategoryDto?> CreateAsync(CreateCategoryDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            return null;
        }

        var category = new Category
        {
            Name = dto.Name
        };

        await _repository.AddAsync(category);
        await _unitofwork.SaveChangesAsync();

        return new CategoryDto
        {
            Id = category.Id,
            Name = category.Name
        };
    }

    public async Task<CategoryUpdateResult> UpdateAsync(int id, UpdateCategoryDto dto)
    {

        if (id <= 0)
        {
            return CategoryUpdateResult.InvalidData;
        }

        if(string.IsNullOrWhiteSpace(dto.Name))
        {
            return CategoryUpdateResult.InvalidData;
        }

        var result = await _repository.GetByIdAsync(id);
        if(result == null)
        {
            return CategoryUpdateResult.NotFound;
        }

        result.Name = dto.Name;

        await _unitofwork.SaveChangesAsync();

        return CategoryUpdateResult.Success;
    }

    public async Task<CategoryDeleteResult> DeleteAsync(int id)
    {
        if (id <= 0)
        {
            return CategoryDeleteResult.NotFound;
        }

        var result = await _repository.GetByIdAsync(id);
        if(result == null)
        {
            return CategoryDeleteResult.NotFound;
        }

        var hasProducts = await _repository.HasProductsAsync(id);

        if (hasProducts)
        {
            return CategoryDeleteResult.HasProducts;
        }

        _repository.Delete(result);

        await _unitofwork.SaveChangesAsync();

        return CategoryDeleteResult.Success;
    }
}