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

            var orgs = dcx.Organizations.Select(o => new ViewOrganizationsVM
            {
                OrganizationId = o.OrganizationId,
            Address=o.Address,
                BusinessName = o.Name,
                Email=o.Email,
                IsActive=o.IsActive,
                Phone=o.Phone,
                TaxNumber=o.TaxNumber,
            })
         .ToList();

            return View(orgs);
        }

    }
}
