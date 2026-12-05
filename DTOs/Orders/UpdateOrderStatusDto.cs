using System.ComponentModel.DataAnnotations;

namespace StoreAPI.DTOs.Orders;

public class UpdateOrderStatusDto
{
    [Required]
    public string Status {get; set;} = string.Empty;
}