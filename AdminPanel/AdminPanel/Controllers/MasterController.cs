using Microsoft.AspNetCore.Mvc;

namespace AdminPanel.Controllers
{
    public class MasterController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
