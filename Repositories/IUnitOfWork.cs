using Microsoft.EntityFrameworkCore.Storage;

namespace StoreAPI.Repositories;

public interface IUnitOfWork
{
    Task SaveChangesAsync();
    Task<IDbContextTransaction> BeginTransactionAsync();
}