using CampusBazaar.Data;
using CampusBazaar.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusBazaar.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")] // ⭐️ 最高權限防護
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public DashboardController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        // 效能優化：直接在資料庫端進行聚合運算，不拉取實體資料
        var totalUsers = await _context.Users.CountAsync();

        // 取得具備 Seller 身分組的數量
        var sellers = await _userManager.GetUsersInRoleAsync("Seller");
        var totalSellers = sellers.Count;

        var activeProducts = await _context.Products.CountAsync(p => p.Status == ProductStatus.Available);
        var removedProducts = await _context.Products.CountAsync(p => p.Status == ProductStatus.Removed);

        var totalOrders = await _context.Orders.CountAsync();

        // 總交易額 (若尚無訂單，SumAsync 會回傳 null，需補 0)
        var totalRevenue = await _context.Orders.SumAsync(o => (decimal?)o.TotalAmount) ?? 0m;

        // 利用 ViewBag 快速傳遞統計數據至 View
        ViewBag.TotalUsers = totalUsers;
        ViewBag.TotalSellers = totalSellers;
        ViewBag.ActiveProducts = activeProducts;
        ViewBag.RemovedProducts = removedProducts;
        ViewBag.TotalOrders = totalOrders;
        ViewBag.TotalRevenue = totalRevenue;

        // 順便撈取最新 5 筆訂單供管理員快速查閱 (加入 AsNoTracking 提升唯讀查詢效能)
        var recentOrders = await _context.Orders
            .Include(o => o.Buyer)
            .OrderByDescending(o => o.OrderDate)
            .Take(5)
            .AsNoTracking()
            .ToListAsync();

        return View(recentOrders);
    }
}