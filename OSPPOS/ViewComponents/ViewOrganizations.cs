using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Mvc;
using OSPPOS.Data;
using OSPPOS.ViewModels;

namespace OSPPOS.ViewComponents
{
    
  
    public class ViewOrganizations(XContext xContext) :ViewComponent
    {
      public readonly  XContext dcx = xContext;
        public IViewComponentResult Invoke()
        {

            var orgs = from o in dcx.Organizations.ToList()
                       select new ViewOrganizationsVM
                       {
                OrganizationId = o.OrganizationId,
                BusinessName = o.Name,
                Address = o.Address,
                Phone = o.Phone,
                Email = o.Email,
                TaxNumber = o.TaxNumber,
                IsActive = o.IsActive
            };

            return View(orgs);
        }

    }
}
