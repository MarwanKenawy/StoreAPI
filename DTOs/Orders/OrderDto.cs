namespace StoreAPI.DTOs.Orders;

public class OrderDto
{
    public int Id {get; set;}
    public DateTime CreatedAt {get; set;}
    public decimal Total {get; set;}
    public string Status {get; set;} = string.Empty;
    public List<OrderItemDto> Items {get; set;} = new();
}