using Microsoft.AspNetCore.Mvc;
using OSPPOS.ViewModels;
using OSPPOS_Infrastructure.Data;

namespace OSPPOS.ViewComponents
{
    public class ViewCustomers(XContext ctx): Microsoft.AspNetCore.Mvc.ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var cust = ctx.Customers.OrderBy(c => c.Name).Select(c => new ViewCustomersDTO() { CustomerId =c.CustomerId, 
                Name=c.Name ,
                Phone=c.Phone,
                Email=c.Email, 
                Address=c.Address, 
                TaxNumber =c.TaxNumber, 
                CreditLimit =c.CreditLimit, 
                AllowCredit =c.AllowCredit,
                IsActive =c.IsActive,  
                //Sales =c.SaleOrders.Select(s=>s.OrderNumber).ToList(), 
                Payments=c.Payments,
 
}).ToList();
            return View(cust);
        }
    }
}
