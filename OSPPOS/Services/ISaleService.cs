using Microsoft.EntityFrameworkCore;
using OSPPOS.Data;
using OSPPOS.DTO.Sale;
using OSPPOS.Interfaces;
using OSPPOS.Models;
using OSPPOS.ViewModels;
using System.Security.Claims;

namespace OSPPOS.Services
{
    public class SaleService(XContext ctx, EntityService entityService) : ISaleService
    {
    

        public async Task<(bool Success, string Error, Sale? Sale)> AddSaleAsync(
    AddSaleDTO addSaleDTO,
    ClaimsPrincipal user)
        {
            using var transaction = await ctx.Database.BeginTransactionAsync();

            //try
            //{
                Sale addThisSale = new()
                {
                    CustomerId = addSaleDTO.CustomerId,
                    Discount = addSaleDTO.Discount,
           
                    Notes = addSaleDTO.Notes,
                    SaleDate = DateTime.UtcNow,
                    WalkInCustomerName = addSaleDTO.WalkInCustomer,
                    SaleNumber = addSaleDTO.SaleNumber
                };

       

                // 🔥 HANDLE ITEMS + STOCK
                foreach (var item in addSaleDTO.Items)
                {
                    var product = await ctx.Products.FindAsync(item.ProductId);

                    if (product == null)
                        throw new Exception($"Product {item.ProductId} not found");

                    if (product.CurrentStock < item.Quantity)
                        throw new Exception($"Not enough stock for {product.Name}");

                    // Reduce stock
                    product.CurrentStock -= item.Quantity;

                    // Add Sale item
                    addThisSale.Items.Add(new SaleItem
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = product.CostPrice,
                        
                    });
                }

           await entityService.SaveAsync(user);

       

            await transaction.CommitAsync();

                return (true, "", addThisSale);
            }
            //catch (Exception ex)
            //{
            //    await transaction.RollbackAsync();
            //    return (false, ex.Message, null);
            //}
        //}
 

        public Task<(bool Success, string Error)> RecordPaymentAsync(RecordPaymentVM vm, string userId)
        {
            throw new NotImplementedException();
        }

      public async  Task<List<ViewSalesDTO>> ViewSalesAsync(ViewSalesDTO viewSalesDTO)

        {
            var Sales= ctx.Sales.Select(i => new ViewSalesDTO() 
            {
            
              SaleDate = i.SaleDate,
              CustomerId=i.CustomerId,
                Discount=i.Discount,
                SaleNumber=i.SaleNumber
            }).ToListAsync();

            return await Sales;
        }

     public   Task<Sale?> GetSaleAsync(int id)
        {
            return  ctx.Sales.FirstOrDefaultAsync(i => i.Id == id);
        }

     public   Task<List<Sale>> GetSalesAsync(DateTime? from, DateTime? to, PaymentStatus? status, SaleType? type)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteSaleAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> UpdateSaleAsync(UpdateSaleDTO dto, ClaimsPrincipal user)
        {

            try
            {
                var Sale = await ctx.Sales.FindAsync(dto);
                if (Sale == null)
                {
                    return (false);
                }
                // map updates here
             
                dto.ModifiedDate=Sale.ModifiedDate;
                dto.ModifiedBy=Sale.ModifiedBy;
                dto.Discount = Sale.Discount;

                await entityService.EditEntityAsync(Sale,user);

                return (true);
            }
            catch
            {
                return (false);
            }
        }

        public Task<string?> GetSaleForEditAsync(int id)
        {
            throw new NotImplementedException();
        }

  

    }
}
