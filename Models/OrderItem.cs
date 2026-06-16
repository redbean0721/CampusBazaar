using System.ComponentModel.DataAnnotations.Schema;

namespace CampusBazaar.Models;

public class OrderItem
{
    public int Id { get; set; }

    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public int Quantity { get; set; }

    // 紀錄購買「當下」的價格，避免未來商品改價影響歷史訂單
    [Column(TypeName = "decimal(18,0)")] public decimal UnitPrice { get; set; }
}