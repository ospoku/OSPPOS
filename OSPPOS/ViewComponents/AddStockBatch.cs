using Microsoft.AspNetCore.Mvc;
using OSPPOS.ViewModels;
using OSPPOS_Domain.Models;
using OSPPOS_Infrastructure.Data;

namespace OSPPOS.ViewComponents
{
    public class AddStockBatch(XContext ctx) : Microsoft.AspNetCore.Mvc.ViewComponent
    {
        public IViewComponentResult Invoke(AddStockBatchVM vm)
        {
            vm ??= new AddStockBatchVM();

            vm.SupplierList = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(
                ctx.Suppliers.ToList(),
                nameof(Supplier.SupplierId),
                nameof(Supplier.Name));

            vm.ProductList = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(
                ctx.Products.Where(p => p.IsActive).ToList(),
                nameof(Product.ProductId),
                nameof(Product.Name));

            return View(vm);
        }
    }
}
