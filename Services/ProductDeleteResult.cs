namespace StoreAPI.Services;

public enum ProductDeleteResult
{
    Success,
    NotFound,
    HasOrderItems
}