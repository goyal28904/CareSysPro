using Microsoft.AspNetCore.Mvc;

namespace AdminPanel.Controllers
{
    public class HRController : Controller
    {
        #region Manage Profile
        public IActionResult ManageProfile()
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

        #region Shift & Attendance
        public IActionResult ManageShift()
        {
            return View();
        }
        #endregion

        #region Manage Family
        public IActionResult ManageFamily()
        {
            return View();
        }
        #endregion

        #region Manage Timesheet
        public IActionResult ManageTimesheet()
        {
            return View();
        }
        #endregion

        #region Manage Notification
        public IActionResult ManageNotification()
        {
            return View();
        }
        #endregion
    }
}
 