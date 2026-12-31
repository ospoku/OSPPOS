using Microsoft.AspNetCore.Mvc;

namespace OSPPOS_Application.Services
{
    public class IReportServices : IReportServices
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
