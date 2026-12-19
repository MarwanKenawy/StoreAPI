using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreAPI.DTOs.Categories;
using StoreAPI.Services;

namespace StoreAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _service;
    public CategoriesController(ICategoryService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        if(result == null)
        {
            return NotFound();
        }
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(CreateCategoryDto dto)
    {
        var result = await _service.CreateAsync(dto);

        if(result == null)
        {
            return BadRequest();
        }

        return CreatedAtAction(
            nameof(GetById),
            new {id = result.Id},
            result
        );
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, UpdateCategoryDto dto)
    {
        var result = await _service.UpdateAsync(id, dto);
        return result switch
        {
            CategoryUpdateResult.Success => NoContent(),
            CategoryUpdateResult.NotFound => NotFound(),
            CategoryUpdateResult.InvalidData => BadRequest(),
            _ => StatusCode(500)
        };
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id);

        return result switch
        {
            CategoryDeleteResult.Success => NoContent(),
            CategoryDeleteResult.NotFound => NotFound(),
            CategoryDeleteResult.HasProducts => Conflict(
                "This category cannot be deleted because it contains products."),
            _ => StatusCode(500)
        };
    }
}