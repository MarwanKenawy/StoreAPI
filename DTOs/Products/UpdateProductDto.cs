using System.ComponentModel.DataAnnotations;

namespace StoreAPI.DTOs.Products;

public class UpdateProductDto
{
    [Required]
    [StringLength(100)]
    public string Name {get; set;} = string.Empty;
    [StringLength(500)]
    public string Description {get; set;}  =string.Empty;
    [Range(typeof(decimal), "0.01", "9999999999999999.99")]
    public decimal Price {get; set;}
    [Range(0, int.MaxValue)]
    public int Quantity {get; set;}
    [Range(1, int.MaxValue)]
    public int CategoryId {get; set;}
}