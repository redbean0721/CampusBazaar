using CampusBazaar.Data;
using CampusBazaar.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusBazaar.Controllers;

[Authorize] // 必須登入才能結帳
public class OrderController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public OrderController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(int productId, int orderQuantity)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        // ⭐️ 啟動資料庫交易，保證扣庫存與建訂單「同生共死」
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var product = await _context.Products.FindAsync(productId);

            if (product == null || product.Status != ProductStatus.Available)
            {
                TempData["Error"] = "商品不存在或已下架！";
                return RedirectToAction("Index", "Products");
            }

            if (product.SellerId == user.Id)
            {
                TempData["Error"] = "您不能購買自己上架的商品！";
                return RedirectToAction("Details", "Products", new { id = productId });
            }

            if (product.StockQuantity < orderQuantity)
            {
                TempData["Error"] = $"庫存不足！目前僅剩 {product.StockQuantity} 件。";
                return RedirectToAction("Details", "Products", new { id = productId });
            }

            // 1. 扣減庫存
            product.StockQuantity -= orderQuantity;
            if (product.StockQuantity == 0)
            {
                product.Status = ProductStatus.SoldOut;
            }

            // 2. 建立訂單主檔
            var order = new Order
            {
                BuyerId = user.Id,
                OrderDate = DateTime.Now,
                TotalAmount = product.Price * orderQuantity,
                Status = OrderStatus.Pending
            };
            _context.Orders.Add(order);
            await _context.SaveChangesAsync(); // 先存檔以取得產生的 Order.Id

            // 3. 建立訂單明細
            var orderItem = new OrderItem
            {
                OrderId = order.Id,
                ProductId = product.Id,
                Quantity = orderQuantity,
                UnitPrice = product.Price // 紀錄當下購買價
            };
            _context.OrderItems.Add(orderItem);

            // 4. 正式儲存並提交交易 (這裡會觸發 EF Core 的 RowVersion 驗證)
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            TempData["Success"] = "訂單建立成功！請前往查看訂單狀態並聯絡賣家進行面交。";
            return RedirectToAction(nameof(MyOrders));
        }
        catch (DbUpdateConcurrencyException)
        {
            // ⭐️ 樂觀鎖攔截：如果有人在這 0.1 秒內先買走了這件商品，就會跳到這裡！
            await transaction.RollbackAsync();
            TempData["Error"] = "太可惜了！剛好有其他同學搶先買走了這件商品，庫存狀態已變動。";
            return RedirectToAction("Details", "Products", new { id = productId });
        }
        catch (Exception)
        {
            await transaction.RollbackAsync();
            TempData["Error"] = "系統發生錯誤，下單失敗。";
            return RedirectToAction("Index", "Products");
        }
    }

    // 買家專區：查看自己的購買紀錄
    public async Task<IActionResult> MyOrders()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var orders = await _context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .Where(o => o.BuyerId == user.Id)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

        return View(orders);
    }
}