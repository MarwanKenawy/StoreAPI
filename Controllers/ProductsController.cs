using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreAPI.DTOs.Products;
using StoreAPI.Models;
using StoreAPI.Services;

namespace StoreAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _service;
    public ProductsController(IProductService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, [FromQuery] int? categoryId = null, [FromQuery] decimal? minPrice = null, [FromQuery] decimal? maxPrice = null, [FromQuery] string? search = null,  [FromQuery] string? sortBy = null, [FromQuery] string? sortOrder = null)
    {
        if(pageNumber < 1 || pageSize < 1)
        {
            return BadRequest("Page number and page size must be greater than zero.");
        }

        if(pageSize > 100)
        {
            return BadRequest("Page size cannot exceed 100.");
        }

        if (pageNumber > (int.MaxValue / pageSize) + 1)
        {
            return BadRequest("Page number is too large.");
        }

        if(categoryId.HasValue && categoryId.Value < 1)
        {
            return BadRequest("Category ID must be greater than zero.");
        }

        if(minPrice.HasValue && minPrice.Value < 0)
        {
            return BadRequest("Minimum price cannot be negative.");
        }

        if(maxPrice.HasValue && maxPrice.Value < 0)
        {
            return BadRequest("Maximum price cannot be negative.");
        }

        if(minPrice.HasValue && maxPrice.HasValue && minPrice.Value > maxPrice.Value)
        {
            return BadRequest("Minimum price cannot exceed maximum price.");
        }

        if(sortBy != null && !new[] {"name", "price", "id" }.Contains(sortBy.ToLower()))
        {
            return BadRequest("sortBy must be name, price, or id.");
        }

        if(sortOrder != null && !new[] {"asc", "desc" }.Contains(sortOrder.ToLower()))
        {
            return BadRequest("sortOrder must be asc or desc.");
        }

        var result = await _service.GetPagedAsync(pageNumber, pageSize, categoryId, minPrice, maxPrice, search, sortBy, sortOrder);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _service.GetByIdAsync(id);
        if(product == null)
        {
            return NotFound();
        }
        return Ok(product);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(CreateProductDto dto)
    {
        var product = await _service.CreateAsync(dto);
        if(product == null)
        {
            return BadRequest();
        }

        return CreatedAtAction(
            nameof(GetById),
            new {id = product.Id},
            product
        );
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, UpdateProductDto dto)
    {
        var result = await _service.UpdateAsync(id, dto);

        return result switch
        {
            ProductUpdateResult.Success => NoContent(),
            ProductUpdateResult.NotFound => NotFound(),
            ProductUpdateResult.InvalidData => BadRequest(),
            _ => StatusCode(500)
        };
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.Delete(id);

        return result switch
        {
            ProductDeleteResult.Success => NoContent(),
            ProductDeleteResult.NotFound => NotFound(),
            ProductDeleteResult.HasOrderItems => Conflict("This product cannot be deleted because it is referenced by existing orders."),
            _ => StatusCode(500)
        };
    }
}