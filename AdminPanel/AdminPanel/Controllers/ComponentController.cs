using Microsoft.AspNetCore.Mvc;
using ModelLayer;

namespace AdminPanel.Controllers
{
    public class DataPagingViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(DataPagingModel Modal)
        {
            return View(Modal);
        }
    }
}
