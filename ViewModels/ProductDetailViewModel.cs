using System.ComponentModel.DataAnnotations;
using CampusBazaar.Models;

namespace CampusBazaar.ViewModels;

public class ProductDetailViewModel
{
    // 商品詳細資訊
    public Product Product { get; set; } = null!;

    // 賣家資訊 (避免直接暴露完整的 User 物件給前端)
    public string SellerName { get; set; } = string.Empty;
    public string SellerStudentId { get; set; } = string.Empty;

    // 買家準備結帳的數量
    [Required]
    [Range(1, 100, ErrorMessage = "購買數量必須大於 0")]
    public int OrderQuantity { get; set; } = 1;
}