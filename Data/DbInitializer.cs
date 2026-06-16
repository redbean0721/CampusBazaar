using CampusBazaar.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CampusBazaar.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(
        ApplicationDbContext context,
        RoleManager<IdentityRole> roleManager,
        UserManager<ApplicationUser> userManager)
    {
        // 1. 自動執行 Migrations 將結構推送到 Azure SQL
        context.Database.Migrate();

        // 2. 建立系統必要身分組
        string[] roleNames = { "Admin", "Seller" };
        foreach (var roleName in roleNames)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        // 3. 建立預設的校園市集商品分類
        if (!context.Categories.Any())
        {
            context.Categories.AddRange(
                new Category { Name = "二手教科書" },
                new Category { Name = "3C 電子產品" },
                new Category { Name = "宿舍家具與雜物" }
            );
            await context.SaveChangesAsync();
        }

        // 4. 建立 Demo 專用的管理員帳號
        var adminUser = new ApplicationUser
        {
            UserName = "admin@campus.edu.tw",
            Email = "admin@campus.edu.tw",
            StudentId = "A00000001",
            FullName = "系統管理員",
            EmailConfirmed = true
        };
        if (await userManager.FindByEmailAsync(adminUser.Email) == null)
        {
            await userManager.CreateAsync(adminUser, "Demo123!");
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }

        // 5. 建立 Demo 專用的賣家帳號
        var sellerUser = new ApplicationUser
        {
            UserName = "seller@campus.edu.tw",
            Email = "seller@campus.edu.tw",
            StudentId = "B11012345",
            FullName = "王小明 (賣家)",
            EmailConfirmed = true
        };
        if (await userManager.FindByEmailAsync(sellerUser.Email) == null)
        {
            await userManager.CreateAsync(sellerUser, "Demo123!");
            await userManager.AddToRoleAsync(sellerUser, "Seller");

            // 順便幫賣家上架兩個假商品
            if (!context.Products.Any())
            {
                var user = await userManager.FindByEmailAsync(sellerUser.Email);
                context.Products.AddRange(
                    new Product
                    {
                        Title = "九成新 iPhone 13 Pro",
                        Description = "女用機，電池健康度 88%，含原廠充電線。只限面交。",
                        // 👇 加上這一行：iPhone 13 Pro 的高畫質展示圖
                        ImageUrl =
                            "https://images.unsplash.com/photo-1632661674596-df8be070a5c5?auto=format&fit=crop&w=800&q=80",
                        Price = 15000,
                        StockQuantity = 1,
                        Status = ProductStatus.Available,
                        CategoryId = 2, // 3C
                        SellerId = user!.Id
                    },
                    new Product
                    {
                        Title = "資訊管理導論 (第七版)",
                        Description = "期末考必備！內有學長畫的重點筆記，保證 Pass。",
                        // 👇 加上這一行：原文書的示意圖
                        ImageUrl =
                            "https://images.unsplash.com/photo-1544947950-fa07a98d237f?auto=format&fit=crop&w=800&q=80",
                        Price = 300,
                        StockQuantity = 5,
                        Status = ProductStatus.Available,
                        CategoryId = 1, // 教科書
                        SellerId = user.Id
                    }
                );
                await context.SaveChangesAsync();
            }
        }

        // 6. 建立 Demo 專用的一般買家帳號
        var buyerUser = new ApplicationUser
        {
            UserName = "buyer@campus.edu.tw",
            Email = "buyer@campus.edu.tw",
            StudentId = "C11298765",
            FullName = "李大華 (買家)",
            EmailConfirmed = true
        };
        if (await userManager.FindByEmailAsync(buyerUser.Email) == null)
        {
            await userManager.CreateAsync(buyerUser, "Demo123!");
            // 一般買家不需要加 Role
        }
    }
}