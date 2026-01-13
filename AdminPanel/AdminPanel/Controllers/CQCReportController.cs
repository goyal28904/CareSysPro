using Microsoft.AspNetCore.Mvc;

namespace AdminPanel.Controllers
{
    public class CQCReportController : Controller
    {
        #region Staff Attendance Report
        public IActionResult StaffAttendance()
        {
            return View();
        }
        #endregion

        #region Shift Completion Report
        public IActionResult ShiftCompletion()
        {
            return View();
        }
        #endregion

        #region Task / Care Plan Report
        public IActionResult TaskPlan()
        {
            return View();
        }
        #endregion

        #region Incident Report
        public IActionResult Incident()
        {
            return View();
        }
        #endregion

        #region Compliance / Audit Report
        public IActionResult Compliance()
        {
            return View();
        }
        #endregion

        #region Service User Summary Report
        public IActionResult ServiceUserSummary()
        {
            return View();
        }
        #endregion
    }
}
