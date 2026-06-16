using CampusBazaar.Data;
using CampusBazaar.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusBazaar.Areas.Seller.Controllers;

[Area("Seller")]
[Authorize(Roles = "Seller")]
public class SalesOrdersController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public SalesOrdersController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // GET: Seller/SalesOrders
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        // 核心查詢：找出所有包含「本賣家商品」的訂單
        var salesOrders = await _context.Orders
            .Include(o => o.Buyer)
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .Where(o => o.OrderItems.Any(oi => oi.Product.SellerId == user.Id))
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

        return View(salesOrders);
    }

    // POST: Seller/SalesOrders/UpdateStatus
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int orderId, OrderStatus newStatus)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var order = await _context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o => o.Id == orderId);

        if (order == null) return NotFound();

        // 防禦性檢查：確認這張訂單裡面真的有這個賣家的商品，防止越權操作
        bool isMyOrder = order.OrderItems.Any(oi => oi.Product.SellerId == user.Id);
        if (!isMyOrder)
        {
            TempData["Error"] = "越權操作！您無權更改此訂單狀態。";
            return RedirectToAction(nameof(Index));
        }

        order.Status = newStatus;
        await _context.SaveChangesAsync();

        TempData["Success"] = $"訂單 #{order.Id} 狀態已更新為 {newStatus}！";
        return RedirectToAction(nameof(Index));
    }
}