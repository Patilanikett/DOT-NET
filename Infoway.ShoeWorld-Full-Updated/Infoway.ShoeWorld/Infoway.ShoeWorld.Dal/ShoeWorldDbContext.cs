using Infoway.ShoeWorld.Models;
using Infoway.ShoeWorld.UI1.Models;
using Microsoft.EntityFrameworkCore;
namespace Infoway.ShoeWorld.Dal;
public class ShoeWorldDbContext : DbContext
{
    public ShoeWorldDbContext(DbContextOptions<ShoeWorldDbContext> options) : base(options) { }
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    protected override void OnModelCreating(ModelBuilder model)
    {
        base.OnModelCreating(model);
        model.Entity<Product>().Property(p => p.UnitPrice).HasPrecision(10,2);
        model.Entity<Product>().HasOne(p => p.Category).WithMany(c => c.Products).HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<CartItem>().HasOne(x => x.Cart).WithMany(x => x.CartItems).HasForeignKey(x => x.CartId);
        model.Entity<CartItem>().HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId);
        model.Entity<Invoice>().HasOne(x => x.Cart).WithOne(x => x.Invoice).HasForeignKey<Invoice>(x => x.CartId);
    }
}
