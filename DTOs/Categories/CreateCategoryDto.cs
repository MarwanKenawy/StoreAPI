using System.ComponentModel.DataAnnotations;

namespace StoreAPI.DTOs.Categories;

public class CreateCategoryDto
{
    [Required]
    [StringLength(100)]
    public string Name {get; set;} = string.Empty;
}