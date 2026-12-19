using Microsoft.EntityFrameworkCore;
using StoreAPI.Data;
using StoreAPI.Models;

namespace StoreAPI.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;
    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<List<Product>> GetAllAsync()
    {
        return await _context.Products.Include(p => p.Category).ToListAsync();
    }
    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<List<Product>> GetPagedAsync(int pageNumber, int pageSize, int? categoryId, decimal? minPrice, decimal? maxPrice, string? search, string? sortBy, string? sortOrder)
    {
        var query = _context.Products.Include(p => p.Category).AsQueryable();
        if (categoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == categoryId.Value);
        }

        if (minPrice.HasValue)
        {
            query = query.Where(p => p.Price >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            query = query.Where(p => p.Price <= maxPrice.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchTrim = search.Trim();
            query = query.Where(p => p.Name.Contains(searchTrim));
        }
        sortBy = sortBy?.ToLower();
        sortOrder = sortOrder?.ToLower();

        query = (sortBy, sortOrder) switch
        {
            ("name", "desc") => query.OrderByDescending(p => p.Name).ThenBy(p => p.Id),
            ("name", _) => query.OrderBy(p => p.Name).ThenBy(p => p.Id),

            ("price", "desc") => query.OrderByDescending(p => p.Price).ThenBy(p => p.Id),
            ("price", _) => query.OrderBy(p => p.Price).ThenBy(p => p.Id),

            ("id", "desc") => query.OrderByDescending(p => p.Id),
            _ => query.OrderBy(p => p.Id) 
        };
        return await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
    }


    public async Task<int> GetTotalCountAsync(int? categoryId, decimal? minPrice, decimal? maxPrice, string? search)
    {
        var query = _context.Products.AsQueryable();
        if (categoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == categoryId.Value);
        }

        if (minPrice.HasValue)
        {
            query = query.Where(p => p.Price >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            query = query.Where(p => p.Price <= maxPrice);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchTrim = search.Trim();
            query = query.Where(p => p.Name.Contains(searchTrim));
        }
        return await query.CountAsync();
    }
    public async Task AddAsync(Product product)
    {
        await _context.Products.AddAsync(product);
    }
    public void Delete(Product product)
    {
        _context.Products.Remove(product);
    }

    public async Task<bool> CategoryExistsAsync(int categoryId)
    {
        return await _context.Categories.AnyAsync(c => c.Id == categoryId);
    }

    public async Task<bool> HasOrderItemsAsync(int productId)
    {
        return await _context.OrderItems
            .AnyAsync(oi => oi.ProductId == productId);
    }
}