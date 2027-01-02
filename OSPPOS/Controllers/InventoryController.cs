using AspNetCoreHero.ToastNotification.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OSPPOS_Infrastructure.Data;


namespace OSPPOS.Controllers;

[Authorize]
public class InventoryController(XContext db,INotyfService notyf) : Controller
{
    private readonly XContext ctx = db;
    public readonly INotyfService notification = notyf;




    public  IActionResult ViewInventory()
    {
        return ViewComponent(nameof(ViewInventory));
    }

    // Stock levels overview
 

    // Stock movement for a single product
    //public async Task<IActionResult> Movement(int id)
    //{
    //    var product = await ctx.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.ProductId == id);
    //    if (product is null) return NotFound();

    //    var batches = await ctx.StockBatchItems
    //        .Include(i => i).ThenInclude(b => b)
    //        .Where(i => i.ProductId == id)
    //        .OrderByDescending(i => i)
    //        .ToListAsync();

    //    var sales = await ctx.SaleOrderItems
    //        .Include(i => i.SaleOrder).ThenInclude(o => o.Customer)
    //        .Where(i => i.ProductId == id)
    //        .OrderByDescending(i => i.SaleOrder.OrderDate)
    //        .ToListAsync();

    //    ViewBag.Product = product;
    //    ViewBag.Batches = batches;
    //    ViewBag.Sales = sales;
    //    return View();
    //}
}

