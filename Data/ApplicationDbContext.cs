using CampusBazaar.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CampusBazaar.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Category> Categories { get; set; } = null!;
    public DbSet<Product> Products { get; set; } = null!;
    public DbSet<Order> Orders { get; set; } = null!;
    public DbSet<OrderItem> OrderItems { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder); // 必須呼叫，否則 Identity 會報錯

        // 防止級聯刪除衝突：保護賣家的商品紀錄
        builder.Entity<Product>()
            .HasOne(p => p.Seller)
            .WithMany(u => u.SoldProducts)
            .HasForeignKey(p => p.SellerId)
            .OnDelete(DeleteBehavior.Restrict);

        // 防止級聯刪除衝突：保護買家的訂單紀錄
        builder.Entity<Order>()
            .HasOne(o => o.Buyer)
            .WithMany(u => u.PurchasedOrders)
            .HasForeignKey(o => o.BuyerId)
            .OnDelete(DeleteBehavior.Restrict);

        // 增加查詢效能的 Index
        builder.Entity<Product>().HasIndex(p => p.CategoryId);
    }
}