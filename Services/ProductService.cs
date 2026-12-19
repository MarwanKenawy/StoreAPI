using StoreAPI.DTOs.Common;
using StoreAPI.DTOs.Products;
using StoreAPI.Models;
using StoreAPI.Repositories;

namespace StoreAPI.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;
    private readonly IUnitOfWork _unitofwork;
    public ProductService(IProductRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitofwork = unitOfWork;
    }

    public async Task<List<ProductDto>> GetAllAsync()
    {
        var products = await _repository.GetAllAsync();
        var dto = products.Select(p => new ProductDto
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            Quantity = p.Quantity,
            CategoryId = p.CategoryId,
            CategoryName = p.Category.Name
        }).ToList();
        return dto;
    }

    public async Task<PagedResult<ProductDto>> GetPagedAsync(int pageNumber, int pageSize, int? categoryId, decimal? minPrice, decimal? maxPrice, string? search, string? sortBy, string? sortOrder)
    {
        var products = await _repository.GetPagedAsync(pageNumber, pageSize, categoryId, minPrice, maxPrice, search, sortBy, sortOrder);
        var totalCount = await _repository.GetTotalCountAsync(categoryId, minPrice, maxPrice, search);

        return new PagedResult<ProductDto>
        {
            Items = products.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Quantity = p.Quantity,
                CategoryId = p.CategoryId,
                CategoryName = p.Category.Name
            }).ToList(),
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling((double)totalCount / pageSize)
        };
    }
    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id);
        if(product == null)
        {
            return null;
        }
        var dto = new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Quantity = product.Quantity,
            CategoryId = product.CategoryId,
            CategoryName = product.Category.Name
        };
        return dto;
    }
    public async Task<ProductDto?> CreateAsync(CreateProductDto dto)
    {
        if(dto.Price <= 0 || dto.Quantity < 0)
        {
            return null;
        }

        var categoryExists = await _repository.CategoryExistsAsync(dto.CategoryId);

        if (!categoryExists)
        {
            return null;
        }

        var product = new Product
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            Quantity = dto.Quantity,
            CategoryId = dto.CategoryId
        };

        await _repository.AddAsync(product);
        await _unitofwork.SaveChangesAsync();
        
        var productdto = await GetByIdAsync(product.Id);
        return productdto;
    }
    public async Task<ProductUpdateResult> UpdateAsync(int id, UpdateProductDto dto)
    {
        if(id <= 0 || dto.Price <= 0 || dto.Quantity < 0)
        {
            return ProductUpdateResult.InvalidData;
        }

        var product = await _repository.GetByIdAsync(id);
        if(product == null)
        {
            return ProductUpdateResult.NotFound;
        }

        var categoryExists = await _repository.CategoryExistsAsync(dto.CategoryId);
        if (!categoryExists)
        {
            return ProductUpdateResult.InvalidData;
        }

        product.Name = dto.Name;
        product.Description = dto.Description;
        product.Price = dto.Price;
        product.Quantity = dto.Quantity;
        product.CategoryId = dto.CategoryId;

        await _unitofwork.SaveChangesAsync();

        return ProductUpdateResult.Success;
    }
    public async Task<ProductDeleteResult> Delete(int id)
    {
        var product = await _repository.GetByIdAsync(id);

        if(product == null)
        {
            return ProductDeleteResult.NotFound;
        }

        var hasOrderItems = await _repository.HasOrderItemsAsync(id);

        if (hasOrderItems)
        {
            return ProductDeleteResult.HasOrderItems;
        }

        _repository.Delete(product);
        await _unitofwork.SaveChangesAsync();

        return ProductDeleteResult.Success;
    }
}