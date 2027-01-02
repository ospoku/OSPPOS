using Microsoft.EntityFrameworkCore;
using OSPPOS.ViewModels;
using OSPPOS_Application.DTO;
using OSPPOS_Domain.Models;
using OSPPOS_Infrastructure.Data;
using System.Security.Claims;

namespace OSPPOS_Application.Services
{
    public class SaleServices(
        XContext ctx,
        EntityService ens,
        ClaimsPrincipal userId)
    {
        // GET: View all sales
        public async Task<List<ViewSalesDTO>> ViewSales()
        {
            return await ctx.Sales
                .AsNoTracking()
                .Include(s => s.Customer)
                .Include(s => s.SaleItems)
                    .ThenInclude(si => si.Product)
                .OrderByDescending(s => s.SaleDate)
                .Select(s => new ViewSalesDTO
                {
                    Id = s.Id,
                    CustomerId = s.CustomerId,
                    CustomerName = s.Customer != null
                        ? s.Customer.Name : "Walk-in Customer",
                    SaleDate = s.SaleDate,
                    InvoiceNumber = s.InvoiceNumber,
                    TotalAmount = s.TotalAmount,
                    Discount = s.Discount,
                    Tax = s.Tax,
                    //PaymentMethod = s.PaymentMethod,
                    Notes = s.Notes
                })
                .ToListAsync();
        }

        // GET: Retrieve a sale for editing
        public async Task<EditSaleDTO?> GetSaleForEdit(int id)
        {
            var sale = await ctx.Sales
                .AsNoTracking()
                .Include(s => s.SaleItems)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (sale == null)
                return null;

            return new EditSaleDTO
            {
                Id = sale.Id,
                CustomerId = sale.CustomerId,
                SaleDate = sale.SaleDate,
                InvoiceNumber = sale.InvoiceNumber,
                TotalAmount = sale.TotalAmount,
                Discount = sale.Discount,
                Tax = sale.Tax,
                //PaymentMethod = sale.PaymentMethod,
                Notes = sale.Notes,

                // Map sale items if your EditSaleDTO
                // contains an Items collection.
                Items = sale.SaleItems.Select(si => new SaleItemDTO
                {
                    ProductId = si.ProductId,
                    Quantity = si.Quantity,
                    UnitPrice = si.UnitPrice,
                    Discount = si.Discount
                }).ToList()
            };
        }

        // POST: Create a sale
        public async Task AddSale(AddSaleDTO model)
        {
            var sale = new Sale
            {
                CustomerId = model.CustomerId,
                SaleDate = model.SaleDate ?? DateTime.Now,
                Discount = model.Discount,
                PaymentMethod = model.PaymentMethod,
                Notes = model.Notes,

                SaleItems = new List<SaleItem>()
            };

            if (model.Items != null)
            {
                foreach (var item in model.Items)
                {
                    sale.SaleItems.Add(new SaleItem
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        Discount = item.Discount
                    });
                }
            }

            await ens.AddEntityAsync(sale, userId);
        }

        // POST: Update an existing sale
        public async Task<bool> UpdateSale(EditSaleDTO model)
        {
            var sale = await ctx.Sales
                .Include(s => s.SaleItems)
                .FirstOrDefaultAsync(s => s.Id == model.Id);

            if (sale == null)
                return false;

            sale.CustomerId = model.CustomerId;
            sale.SaleDate = model.SaleDate;
            //sale.InvoiceNumber = model.InvoiceNumber;
            //sale.TotalAmount = model.TotalAmount;
            sale.Discount = model.Discount;
            sale.Tax = (int)model.Tax;
            //sale.PaymentMethod = model.PaymentMethod;
            sale.Notes = model.Notes;

            // Synchronise sale items
            sale.SaleItems.Clear();

            if (model.Items != null)
            {
                foreach (var item in model.Items)
                {
                    sale.SaleItems.Add(new SaleItem
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        Discount = item.Discount
                    });
                }
            }

            await ctx.SaveChangesAsync();

            return true;
        }

        // GET: Retrieve sale details
        public async Task<Sale?> GetSale(int id)
        {
            return await ctx.Sales
                .AsNoTracking()
                .Include(s => s.Customer)
                .Include(s => s.SaleItems)
                    .ThenInclude(si => si.Product)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        // POST: Delete sale
        public async Task<bool> DeleteSale(int id)
        {
            var sale = await ctx.Sales
                .Include(s => s.SaleItems)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (sale == null)
                return false;

            ctx.SaleItems.RemoveRange(sale.SaleItems);
            ctx.Sales.Remove(sale);

            await ctx.SaveChangesAsync();

            return true;
        }
    }
}
