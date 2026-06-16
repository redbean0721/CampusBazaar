using CampusBazaar.Data;
using CampusBazaar.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CampusBazaar.Areas.Seller.Controllers;

[Area("Seller")]
[Authorize(Roles = "Seller")] // ⭐️ 嚴格限制：只有開通賣家身分的人才能進入
public class ProductManagementController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public ProductManagementController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // GET: Seller/ProductManagement
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        // 資料隔離：只撈取「當前登入賣家」自己上架的商品 (排除已下架/刪除的)
        var myProducts = await _context.Products
            .Include(p => p.Category)
            .Where(p => p.SellerId == user.Id && p.Status != ProductStatus.Removed)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        return View(myProducts);
    }

    // GET: Seller/ProductManagement/Create
    public IActionResult Create()
    {
        ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name");
        return View();
    }

    // POST: Seller/ProductManagement/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Title,Description,ImageUrl,Price,StockQuantity,CategoryId")] Product product)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        // 綁定當前賣家 ID
        product.SellerId = user.Id;
        product.Status = product.StockQuantity > 0 ? ProductStatus.Available : ProductStatus.SoldOut;
        product.CreatedAt = DateTime.Now;

        // 移除導覽屬性驗證
        ModelState.Remove("Seller");
        ModelState.Remove("Category");
        ModelState.Remove("RowVersion");

        if (ModelState.IsValid)
        {
            _context.Add(product);
            await _context.SaveChangesAsync();
            TempData["Success"] = "商品上架成功！";
            return RedirectToAction(nameof(Index));
        }

        ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", product.CategoryId);
        return View(product);
    }

    // POST: Seller/ProductManagement/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        // 確保要刪除的商品是「自己的」
        var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id && p.SellerId == user.Id);

        if (product != null)
        {
            // ⭐️ 企業級軟刪除 (Soft Delete)：不直接 Remove，而是改狀態，避免破壞既有訂單關聯
            product.Status = ProductStatus.Removed;
            await _context.SaveChangesAsync();
            TempData["Success"] = "商品已成功下架移除！";
        }

        return RedirectToAction(nameof(Index));
    }
}