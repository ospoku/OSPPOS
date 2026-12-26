using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OSPPOS.Data;
using OSPPOS.ViewModels;

namespace OSPPOS.ViewComponents
{

    public class ViewSales(XContext ctx) : Microsoft.AspNetCore.Mvc.ViewComponent
    {
   
        public IViewComponentResult Invoke()
        {
            var invoiceList = ctx.Invoices
                .ToList();

            var result = invoiceList.Select(i => new ViewSalesVM
            {

      Discount=i.Discount,
      CustomerId=i.CustomerId,
 
      //DueDate=i.DueDate,
      //InvoiceDate=i.InvoiceDate,
      //InvoiceNumber=i.InvoiceNumber,

   
            }).ToList();

            return View(result);
        }
    }
}