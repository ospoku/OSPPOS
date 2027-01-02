
using Microsoft.EntityFrameworkCore;
using OSPPOS_Application.DTO;
using OSPPOS_Application.Interfaces;
using OSPPOS_Domain.Models;
using OSPPOS_Infrastructure.Data;

namespace OSPPOS_Application.Services
{
    public class ProductServices(XContext ctx) : IProductServices
    {
        private readonly XContext dcx = ctx;

        // VIEW PRODUCTS
        public async Task<List<Product>> ViewProducts()
        {
            return await dcx.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Include(p => p.Unit)
                .OrderBy(p => p.Name)
                .ToListAsync();
        }

        // GET PRODUCT
        public async Task<Product?> GetProduct(int id)
        {
            return await dcx.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Include(p => p.Unit)
                .FirstOrDefaultAsync(p => p.ProductId == id);
        }

        // ADD PRODUCT
        public async Task<int> AddProduct(AddProductDTO model)
        {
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

            if (string.IsNullOrWhiteSpace(product.SKU))
            {
                product.SKU = await GenerateSKU(model.CategoryId);
            }

            await dcx.Products.AddAsync(product);

            var result = await dcx.SaveChangesAsync();

            return result > 0 ? product.ProductId : 0;
        }

        // EDIT PRODUCT
        public async Task<int> EditProduct(int id, AddProductDTO model)
        {
            var product = await dcx.Products.FindAsync(id);

            if (product == null)
                return 0;

            product.Name = model.Name;
            product.Description = model.Description;
            product.CategoryId = model.CategoryId;
            product.SupplierId = model.SupplierId;
            product.CostPrice = model.CostPrice;
            product.SellingPrice = model.SellingPrice;
            product.WholesalePrice = model.WholesalePrice;
            product.SKU = model.SKU;
            product.ReorderLevel = model.ReorderLevel;
            product.UnitId = model.UnitId;
            product.CurrentStock = model.CurrentStock;
            product.IsActive = model.IsActive;

            return await dcx.SaveChangesAsync();
        }

        // TOGGLE PRODUCT STATUS
        public async Task<int> ToggleActive(int id)
        {
            var product = await dcx.Products.FindAsync(id);

            if (product == null)
                return 0;

            product.IsActive = !product.IsActive;

            return await dcx.SaveChangesAsync();
        }

        // GENERATE SKU
        public async Task<string> GenerateSKU(int categoryId)
        {
            var category = await dcx.Categories.FindAsync(categoryId);

            var prefix = category?.Name?
                .Substring(0, Math.Min(3, category.Name.Length))
                .ToUpper() ?? "PRD";

            var count = await dcx.Products
                .CountAsync(p => p.CategoryId == categoryId);

            return $"{prefix}-{count + 1:D4}";
        }
    }
}
