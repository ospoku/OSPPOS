using Microsoft.AspNetCore.Mvc;

namespace OSPPOS_Application.Services
{
    public class IReportServices:Controller
    {
        public IReportServices()
        {

        }
        [HttpGet]
        public IActionResult ViewDashboard()
        {
            return ViewComponent(nameof(ViewDashboard));
        }
    }
}
