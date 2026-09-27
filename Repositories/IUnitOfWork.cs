namespace StoreAPI.Repositories;

public interface IUnitOfWork
{
    Task SaveChangesAsync();
}