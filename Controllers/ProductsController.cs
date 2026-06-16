using CampusBazaar.Data;
using CampusBazaar.Models;
using CampusBazaar.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusBazaar.Controllers;

public class ProductsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ProductsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int? categoryId)
    {
        var query = _context.Products
            .Include(p => p.Category)
            .Where(p => p.Status == ProductStatus.Available && p.StockQuantity > 0);

        if (categoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == categoryId.Value);
        }

        // 將分類清單傳給前端作為側邊欄篩選
        ViewBag.Categories = await _context.Categories.ToListAsync();
        return View(await query.OrderByDescending(p => p.CreatedAt).ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var product = await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Seller)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (product == null) return NotFound();

        var viewModel = new ProductDetailViewModel
        {
            Product = product,
            SellerName = product.Seller.FullName,
            // 隱私保護：將學號末四碼遮蔽 (例：B1101****)
            SellerStudentId = product.Seller.StudentId.Length > 4
                ? product.Seller.StudentId[..^4] + "****"
                : product.Seller.StudentId,
            OrderQuantity = 1
        };

        return View(viewModel);
    }
}