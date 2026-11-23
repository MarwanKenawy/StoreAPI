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
    public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        if(pageNumber < 1 || pageSize < 1)
        {
            return BadRequest("Page number and page size must be greater than zero.");
        }

        if(pageSize > 100)
        {
            return BadRequest("Page size cannot exceed 100.");
        }

        var result = await _service.GetPagedAsync(pageNumber, pageSize);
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
    public async Task<IActionResult> Update(int id, UpdateProductDto dto)
    {
        bool updated = await _service.UpdateAsync(id, dto);
        if(updated == false)
        {
            return BadRequest();
        }
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        bool deleted = await _service.Delete(id);
        if(deleted == false)
        {
            return NotFound();
        }
        
        return NoContent();
    }
}