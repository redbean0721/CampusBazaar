using CampusBazaar.Data;
using CampusBazaar.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusBazaar.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;

    public HomeController(ApplicationDbContext context, UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager)
    {
        _context = context;
        _userManager = userManager;
        _signInManager = signInManager;
    }

    public async Task<IActionResult> Index()
    {
        // 首頁展示：抓取最新上架、有庫存的 6 個商品
        var latestProducts = await _context.Products
            .Include(p => p.Category)
            .Where(p => p.Status == ProductStatus.Available && p.StockQuantity > 0)
            .OrderByDescending(p => p.CreatedAt)
            .Take(6)
            .ToListAsync();

        return View(latestProducts);
    }

    // ⭐️ 核心機制：動態開通賣家權限
    [Authorize]
    public async Task<IActionResult> BecomeSeller()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user != null && !await _userManager.IsInRoleAsync(user, "Seller"))
        {
            await _userManager.AddToRoleAsync(user, "Seller");

            // 強制刷新登入 Cookie，否則導覽列的「我的賣場」不會立刻出現
            await _signInManager.RefreshSignInAsync(user);

            TempData["Success"] = "🚀 恭喜！您已成功開通賣家權限，可以開始上架商品了！";
        }

        return RedirectToAction("Index");
    }
}