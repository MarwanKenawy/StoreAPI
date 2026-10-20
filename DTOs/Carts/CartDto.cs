namespace StoreAPI.DTOs.Carts;

public class CartDto
{
    public int Id {get; set;}
    public List<CartItemDto> Items {get; set;} = new ();
    public decimal Total {get; set;}
}

public class CartItemDto
{
    public int ProductId {get; set;}
    public string ProductName {get; set;} = string.Empty;
    public decimal UnitPrice {get; set;}
    public int Quantity {get; set;}
    public decimal SubTotal {get; set;}
}