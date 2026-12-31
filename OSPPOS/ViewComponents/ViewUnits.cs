using Microsoft.AspNetCore.Mvc;
using OSPPOS.ViewModels;
using OSPPOS_Infrastructure.Data;

namespace OSPPOS.ViewComponents
{
    public class ViewUnits(XContext dContext) : ViewComponent
    {
        public readonly XContext dcx = dContext;
       

        public IViewComponentResult Invoke()
        {
          
            var tList = dcx.Units.Where(a => a.IsDeleted == false).Select(a => new ViewUnitsVM
            {
                PublicId = a.PublicId,
                Name = a.Name,
               Code =a.Code,
               Description = a.Description,
            
            }).ToList();
            return View(tList);
        }
    }
}
