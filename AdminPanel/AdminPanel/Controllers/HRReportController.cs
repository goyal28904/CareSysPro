using Microsoft.AspNetCore.Mvc;

namespace AdminPanel.Controllers
{
    public class HRReportController : Controller
    {
        #region Staff Report
        public IActionResult Staff()
        {
            return View();
        }
        #endregion

        #region Family Reports
        public IActionResult Family()
        {
            return View();
        }
        #endregion

        #region Notifications Reports
        public IActionResult Notifications()
        {
            return View();
        }
        #endregion
    }
}
