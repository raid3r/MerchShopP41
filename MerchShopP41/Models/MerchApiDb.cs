using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MerchShopP41.Models;

public class MerchApiDb: IdentityDbContext<AppUser>
{
    public MerchApiDb(DbContextOptions<MerchApiDb> options) : base(options)
    {
    }
    public virtual DbSet<Product> Products { get; set; }
    public virtual DbSet<Order> Orders { get; set; }
    public virtual DbSet<OrderItem> OrderItems { get; set; }
}
