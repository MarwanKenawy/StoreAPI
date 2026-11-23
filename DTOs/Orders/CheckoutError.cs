namespace StoreAPI.DTOs.Orders;

public enum CheckoutError
{
    None,
    UserOrCartNotFound,
    EmptyCart,
    ProductUnavailable,
    InsufficientStock,
    ConcurrencyConflict
}