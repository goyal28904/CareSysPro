using Microsoft.AspNetCore.Mvc;

namespace AdminPanel.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult TenantDashboard()
        {
            return View();
        }

        public IActionResult CQCDashboard()
        {
            return View();
        }

        public IActionResult HRDashboard()
        {
            return View();
        }

        public IActionResult FinanceDashboard()
        {
            return View();
        }
    }
}
