namespace StoreAPI.DTOs.Orders;

public class OrderItemDto
{
    public int ProductId {get; set;}
    public String ProductName {get; set;} = string.Empty;
    public decimal UnitPrice {get; set;}
    public int Quantity {get; set;}
    public decimal SubTotal {get; set;}
}