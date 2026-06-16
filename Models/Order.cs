using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CampusBazaar.Models;

public class Order
{
    public int Id { get; set; }

    // 關聯：買家 (關聯至 ApplicationUser)
    [Required] public string BuyerId { get; set; } = string.Empty;

    public ApplicationUser Buyer { get; set; } = null!;

    public DateTime OrderDate { get; set; } = DateTime.Now;

    [Column(TypeName = "decimal(18,0)")] public decimal TotalAmount { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    // 導覽屬性：訂單明細
    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}

public enum OrderStatus
{
    Pending, // 處理中 (等待賣家確認或面交)
    Completed, // 交易完成
    Cancelled // 交易取消
}