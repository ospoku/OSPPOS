using AspNetCoreHero.ToastNotification.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

using OSPPOS.ViewComponents;
using OSPPOS.ViewModels;
using OSPPOS_Domain.Models;
using OSPPOS_Infrastructure.Data;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace OSPPOS.Controllers
{
    [Authorize]
    public class ProductController(XContext ctx, INotyfService notyf) : Controller
    {
        // GET: list products (you can also make this return a normal View instead of ViewComponent if preferred)
        public async Task<IActionResult> ViewProducts(ViewProducts viewProducts)
        {
            var query = ctx.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Include(p => p.Unit)
                .AsQueryable();

            // Optional: apply filters from viewProducts if you have them
            // e.g. if (!string.IsNullOrWhiteSpace(viewProducts.SearchTerm))
            //     query = query.Where(p => p.Name.Contains(viewProducts.SearchTerm));

            var results = await query
                .OrderBy(p => p.Name)
                .ToListAsync();

            if (results == null || results.Count == 0)
            {
                notyf.Error("No products found.");
                return ViewComponent(nameof(ViewProducts));
            }

            return ViewComponent(nameof(ViewProducts), results);
        }

        public async Task<IActionResult> AddProduct()
        {
            await PopulateDropDownsAsync();
            return View(new AddProductVM());   // or new Product() depending on your view model
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> AddProduct(AddProductVM model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropDownsAsync();
                return View(model);
            }

            var product = new Product
            {
                Name = model.Name,
                Description = model.Description,
                CategoryId = model.CategoryId,
                SupplierId = model.SupplierId,
                CostPrice = model.CostPrice,
                SellingPrice = model.SellingPrice,
                WholesalePrice = model.WholesalePrice,
                SKU = model.SKU,
                ReorderLevel = model.ReorderLevel,
                UnitId = model.UnitId,
                CurrentStock = model.CurrentStock,
                IsActive = model.IsActive
            };

            // Optional: auto-generate SKU if empty
            if (string.IsNullOrWhiteSpace(product.SKU))
            {
                product.SKU = await GenerateSKUAsync(product.CategoryId);
            }

            try
            {
                ctx.Products.Add(product);
                await ctx.SaveChangesAsync();

                notyf.Success("Product added successfully.");
                return RedirectToAction(nameof(ViewProducts));   // or nameof(Index) if you have one
            }
            catch (Exception)
            {
                notyf.Error("Failed to add product. Please try again.");
                await PopulateDropDownsAsync();
                return View(model);
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            var product = await ctx.Products.FindAsync(id);
            if (product is null)
                return NotFound();

            await PopulateDropDownsAsync();
            return View(product);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Product model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropDownsAsync();
                return View(model);
            }

            try
            {
                ctx.Products.Update(model);
                await ctx.SaveChangesAsync();

                notyf.Success("Product updated successfully.");
                return RedirectToAction(nameof(ViewProducts));   // or Index
            }
            catch (Exception)
            {
                notyf.Error("Failed to update product.");
                await PopulateDropDownsAsync();
                return View(model);
            }
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var product = await ctx.Products.FindAsync(id);
            if (product is null)
                return NotFound();

            product.IsActive = !product.IsActive;
            await ctx.SaveChangesAsync();

            notyf.Success(product.IsActive ? "Product activated." : "Product deactivated.");
            return RedirectToAction(nameof(ViewProducts));
        }

        private async Task PopulateDropDownsAsync()
        {
            ViewBag.Categories = new SelectList(
                await ctx.Categories.Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync(),
                "Id", "Name");

            ViewBag.Suppliers = new SelectList(
                await ctx.Suppliers.Where(s => s.IsActive).OrderBy(s => s.Name).ToListAsync(),
                "Id", "Name");

            // Add Units if your Product uses UnitId
            ViewBag.Units = new SelectList(
                await ctx.Units.Where(u => u.IsActive).OrderBy(u => u.Name).ToListAsync(),
                "Id", "Name");
        }

        private async Task<string> GenerateSKUAsync(int categoryId)
        {
            var category = await ctx.Categories.FindAsync(categoryId);
            var prefix = category?.Name?[..Math.Min(3, category.Name.Length)].ToUpper() ?? "PRD";
            var count = await ctx.Products.CountAsync(p => p.CategoryId == categoryId);

            return $"{prefix}-{count + 1:D4}";
        }
    }
}