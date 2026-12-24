using Microsoft.AspNetCore.Mvc;
using OSPPOS.ViewModels;

namespace OSPPOS.ViewComponents
{
    public class AddOrganization:ViewComponent
    {

        public IViewComponentResult Invoke()
        {
            AddOrganizationVM addOrganizationVM = new() { }; 


            return View(addOrganizationVM);
        }
    }
}
