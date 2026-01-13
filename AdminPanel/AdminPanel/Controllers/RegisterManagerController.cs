using Microsoft.AspNetCore.Mvc;

namespace AdminPanel.Controllers
{
    public class RegisterManagerController : Controller
    {
        #region Manage Profile
        public IActionResult ManageProfile()
        {
            return View();
        }
        #endregion

        #region Service User
        public IActionResult ServiceUser()
        {
            return View();
        }
        #endregion

        #region Manage Staff
        public IActionResult ManageStaff()
        {
            return View();
        }
        #endregion

        #region Staff Role Permission
        public IActionResult StaffRolePermission()
        {
            return View();
        }
        #endregion
    }
}
