using Microsoft.AspNetCore.Mvc;
using OSPPOS.ViewModels;

namespace OSPPOS.ViewComponents
{
    public class AddCustomer(): ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            AddCustomerDTO vm = new();

            return View(vm);
        }
    }
}
