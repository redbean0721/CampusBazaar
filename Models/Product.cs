using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CampusBazaar.Models;

public class Product
{
    public int Id { get; set; }

    [Required] [MaxLength(100)] public string Title { get; set; } = string.Empty;

    [Required] public string Description { get; set; } = string.Empty;

    public string ImageUrl { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,0)")] public decimal Price { get; set; }

    public int StockQuantity { get; set; }

    public ProductStatus Status { get; set; } = ProductStatus.Available;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // ⭐️ 高併發防護：樂觀鎖
    [Timestamp] public byte[] RowVersion { get; set; } = null!;

    // 關聯：所屬分類
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    // 關聯：賣家 (關聯至 ApplicationUser)
    [Required] public string SellerId { get; set; } = string.Empty;

    public ApplicationUser Seller { get; set; } = null!;
}

public enum ProductStatus
{
    Available, // 上架中
    SoldOut, // 已售完
    Removed // 已下架 (賣家自刪或管理員懲處)
}