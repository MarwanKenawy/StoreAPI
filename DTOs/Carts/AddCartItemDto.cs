using System.ComponentModel.DataAnnotations;

namespace StoreAPI.DTOs.Carts;

public class AddCartItemDto
{
    [Range(1, int.MaxValue)]
    public int productId {get; set;}

    [Range(1, int.MaxValue)]
    public int Quantity {get; set;}
}