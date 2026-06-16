using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace CampusBazaar.Models;

public class ApplicationUser : IdentityUser
{
    [Required] [MaxLength(20)] public string StudentId { get; set; } = string.Empty;

    [Required] [MaxLength(50)] public string FullName { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // 導覽屬性：作為「賣家」上架的所有商品
    public virtual ICollection<Product> SoldProducts { get; set; } = new List<Product>();

    // 導覽屬性：作為「買家」購買的所有訂單
    public virtual ICollection<Order> PurchasedOrders { get; set; } = new List<Order>();
}