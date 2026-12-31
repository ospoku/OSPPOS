using Microsoft.AspNetCore.Mvc;
using OSPPOS.ViewModels;
using OSPPOS_Infrastructure.Data;

namespace OSPPOS.ViewComponents
{

    public class ViewSales(XContext ctx) : Microsoft.AspNetCore.Mvc.ViewComponent
    {
   
        public IViewComponentResult Invoke()
        {
            var saleList = ctx.Sales
                .ToList();

            var result = saleList.Select(i => new ViewSalesVM
            {

      Discount=i.Discount,
      CustomerId=i.CustomerId,
 
    AmountDue=i.AmountDue,
    

   
            }).ToList();

            return View(result);
        }
    }
}