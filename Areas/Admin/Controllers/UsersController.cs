using CampusBazaar.Data;
using CampusBazaar.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusBazaar.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class UsersController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public UsersController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // GET: Admin/Users
    // 列表展示所有會員，包含學號與註冊時間
    public async Task<IActionResult> Index()
    {
        var users = await _context.Users
            .OrderByDescending(u => u.CreatedAt)
            .AsNoTracking()
            .ToListAsync();

        return View(users);
    }

    // GET: Admin/Users/Details/5
    // 查看單一使用者的所有詳細資料 (包含他上架的所有商品)
    public async Task<IActionResult> Details(string id)
    {
        if (id == null) return NotFound();

        var user = await _context.Users
            .Include(u => u.SoldProducts.OrderByDescending(p => p.CreatedAt))
            .FirstOrDefaultAsync(u => u.Id == id);

        if (user == null) return NotFound();

        return View(user);
    }

    // POST: Admin/Users/ForceRemoveProduct
    // 公權力：強制下架違規商品
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForceRemoveProduct(int productId, string sellerId)
    {
        var product = await _context.Products.FindAsync(productId);

        if (product != null && product.Status != ProductStatus.Removed)
        {
            // 執行軟刪除，保留資料庫足跡但前端不再顯示
            product.Status = ProductStatus.Removed;
            await _context.SaveChangesAsync();

            TempData["Success"] = $"已強制下架商品：{product.Title}！";
        }
        else
        {
            TempData["Error"] = "找不到該商品，或該商品已處於下架狀態。";
        }

        // 導回該會員的詳細資料頁面
        return RedirectToAction(nameof(Details), new { id = sellerId });
    }

    // POST: Admin/Users/LockUser
    // 公權力：封鎖違規帳號 (選配功能，利用 Identity 內建機制)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> LockUser(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user != null)
        {
            // 鎖定該帳號 100 年
            await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow.AddYears(100));
            TempData["Success"] = $"已成功封鎖帳號：{user.StudentId} ({user.FullName})！";
        }

        return RedirectToAction(nameof(Index));
    }
}