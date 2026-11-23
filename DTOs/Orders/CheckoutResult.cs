namespace StoreAPI.DTOs.Orders;

public class CheckouResult
{
    public bool Success {get; set;}
    public CheckoutError Error {get; set;}
    public string? ErrorMessage {get; set;}
    public OrderDto? Order {get; set;}
}