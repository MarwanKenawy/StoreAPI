using Microsoft.EntityFrameworkCore;
using StoreAPI.Models;

namespace StoreAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {    
    }
    public DbSet<Product> Products {get; set;}
    public DbSet<Category> Categories {get; set;}
    public DbSet<Cart> Carts {get; set;}
    public DbSet<CartItem> CartItems {get; set;}
    public DbSet<User> Users {get; set;}
    public DbSet<Order> Orders {get; set;}
    public DbSet<OrderItem> OrderItems {get; set;}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().Property(p => p.Price).HasPrecision(18, 2); //(total number of digits, digits after decimal pointy)
        modelBuilder.Entity<Product>().Property(p => p.RowVersion).IsConcurrencyToken(); // EF Core include the original RowVersion in update and delete conditions
        modelBuilder.Entity<Product>().HasOne(p => p.Category).WithMany(c => c.Products).HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.Restrict); //safeguard against accidentally deleting categories that still have products
        modelBuilder.Entity<User>().HasOne(c => c.Cart).WithOne(c => c.User).HasForeignKey<Cart>(c => c.UserId); // one user has one cart, and Cart.UserId is the foreign key
        modelBuilder.Entity<CartItem>().HasIndex(ci => new {ci.CartId, ci.ProductId}).IsUnique(); //prevent duplicate cart items.
        modelBuilder.Entity<Order>().Property(o => o.Total).HasPrecision(18, 2);
        modelBuilder.Entity<OrderItem>().Property(oi => oi.UnitPrice).HasPrecision(18, 2);
        modelBuilder.Entity<OrderItem>().HasOne(oi => oi.Product).WithMany().HasForeignKey(oi => oi.ProductId).OnDelete(DeleteBehavior.Restrict);
    }

    private void UpdateProductRowVersion()
    {
        var modifiedProducts = ChangeTracker.Entries<Product>().Where(entry => entry.State == EntityState.Modified);

        foreach(var entry in modifiedProducts)
        {
            entry.Entity.RowVersion = Guid.NewGuid();
        }
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        UpdateProductRowVersion();

        return base.SaveChangesAsync(cancellationToken);
    }
}