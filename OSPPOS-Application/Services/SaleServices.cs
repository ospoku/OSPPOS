using AspNetCoreHero.ToastNotification.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OSPPOS.Data;
using OSPPOS.Models;
using OSPPOS.ViewModels;
using OSPPOS_Infrastructure.Data;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace OSPPOS_Application.Services
{
    [Authorize]
    public class SaleServices(XContext ctx, INotyfService notyf) 
    {
        // GET: list sales
        public async Task<IActionResult> ViewSales(ViewSalesVM viewSalesVM)
        {
            var query = ctx.Sales
                .Include(s => s.Customer)          // adjust navigation properties as needed
                .Include(s => s.SaleItems)
                    .ThenInclude(si => si.Product)
                .AsQueryable();

            // Optional filters from ViewSalesVM
            // if (viewSalesVM.FromDate.HasValue)
            //     query = query.Where(s => s.SaleDate >= viewSalesVM.FromDate.Value);
            // if (viewSalesVM.ToDate.HasValue)
            //     query = query.Where(s => s.SaleDate <= viewSalesVM.ToDate.Value);
            // if (!string.IsNullOrWhiteSpace(viewSalesVM.SearchTerm))
            //     query = query.Where(s => s.InvoiceNumber.Contains(viewSalesVM.SearchTerm)
            //                           || s.Customer.Name.Contains(viewSalesVM.SearchTerm));

            var sales = await query
                .OrderByDescending(s => s.SaleDate)
                .ToListAsync();

            return ViewComponent(nameof(ViewSales), sales);
        }

        // GET: show add form (optional – if you have a separate page)
        public IActionResult AddSale()
        {
            return View(new AddSaleVM());
        }

        // POST: create sale
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> AddSale(AddSaleVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);   // or return ViewComponent if you prefer modal style
            }

            try
            {
                var sale = new Sale
                {
                    // Map the properties you need
                    CustomerId = model.CustomerId,
                    SaleDate = model.SaleDate ?? DateTime.Now,
                    InvoiceNumber = model.InvoiceNumber,   // or generate it
                    TotalAmount = model.TotalAmount,
                    Discount = model.Discount,
                    Tax = model.Tax,
                    PaymentMethod = model.PaymentMethod,
                    Notes = model.Notes,
                   
                    // Add other fields as required by your Sale model
                };

                // If you have line items
                if (model.Items != null && model.Items.Any())
                {
                    foreach (var item in model.Items)
                    {
                        sale.SaleItems.Add(new SaleItem
                        {
                            ProductId = item.ProductId,
                            Quantity = item.Quantity,
                            UnitPrice = item.UnitPrice,
                            Discount = item.Discount,
                            // etc.
                        });
                    }
                }

                ctx.Sales.Add(sale);
                await ctx.SaveChangesAsync();

                notyf.Success("Sale added successfully.");
                return RedirectToAction(nameof(ViewSales));
            }
            catch (Exception)
            {
                notyf.Error("Failed to add Sale. Please try again.");
                return View(model);
            }
        }

        // GET: edit form
        public async Task<IActionResult> Edit(int id)
        {
            var sale = await ctx.Sales
                .Include(s => s.SaleItems)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (sale == null)
            {
                notyf.Error("Sale not found.");
                return NotFound();
            }

            // Map to UpdateSaleVM if you prefer a ViewModel
            var vm = new EditSaleVM
            {
                Id = sale.Id,
                CustomerId = sale.CustomerId,
                SaleDate = sale.SaleDate,
                InvoiceNumber = sale.InvoiceNumber,
                TotalAmount = sale.TotalAmount,
                Discount = sale.Discount,
                Tax = sale.Tax,
                PaymentMethod = sale.PaymentMethod,
                Notes = sale.Notes
                // map items if needed
            };

            return View(vm);
        }

        // POST: update sale
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditSaleVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var sale = await ctx.Sales
                .Include(s => s.SaleItems)
                .FirstOrDefaultAsync(s => s.Id == model.Id);

            if (sale == null)
            {
                notyf.Error("Sale not found.");
                return NotFound();
            }

            try
            {
                // Update header
                sale.CustomerId = model.CustomerId;
                sale.SaleDate = model.SaleDate;
                sale.InvoiceNumber = model.InvoiceNumber;
                sale.TotalAmount = model.TotalAmount;
                sale.Discount = model.Discount;
                sale.Tax = model.Tax;
                sale.PaymentMethod = model.PaymentMethod;
                sale.Notes = model.Notes;
             

                // Optionally clear & re-add items, or do a more sophisticated sync
                // sale.SaleItems.Clear();
                // ... add new items from model.Items

                await ctx.SaveChangesAsync();

                notyf.Success("Sale updated successfully.");
                return RedirectToAction(nameof(ViewSales));
            }
            catch (Exception)
            {
                notyf.Error("Failed to update Sale.");
                return View(model);
            }
        }

        // GET: details
        public async Task<IActionResult> GetSale(int id)
        {
            var sale = await ctx.Sales
                .Include(s => s.Customer)
                .Include(s => s.SaleItems)
                    .ThenInclude(si => si.Product)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (sale == null)
            {
                notyf.Error("Sale not found.");
                return NotFound();
            }

            return View(sale);
        }

        // POST: delete
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteSale(int id)
        {
            var sale = await ctx.Sales
                .Include(s => s.SaleItems)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (sale == null)
            {
                notyf.Error("Sale not found.");
                return NotFound();
            }

            try
            {
                // Soft delete example (recommended for sales)
                // sale.IsDeleted = true;
                // sale.DeletedAt = DateTime.Now;
                // sale.DeletedBy = User.Identity?.Name;

                // Or hard delete:
                ctx.SaleItems.RemoveRange(sale.SaleItems);
                ctx.Sales.Remove(sale);

                await ctx.SaveChangesAsync();

                notyf.Success("Sale deleted successfully.");
                return RedirectToAction(nameof(ViewSales));
            }
            catch (Exception)
            {
                notyf.Error("Failed to delete Sale.");
                return RedirectToAction(nameof(ViewSales));
            }
        }
    }
}