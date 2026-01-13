using Microsoft.AspNetCore.Mvc;
using System.Numerics;

namespace AdminPanel.Controllers
{
    public class TenantReportController : Controller
    {
        #region Dashboard
        public IActionResult Dashboard()
        {
            return View();
        }
        #endregion

        #region Service User Summary
        public IActionResult ServiceUserSummary()
        {
            return View();
        }
        #endregion

        #region Care Plan Version History
        public IActionResult CarePlanVersion()
        {
            return View();
        }
        #endregion

        #region Shift / Rota
        public IActionResult ShiftRota()
        {
            return View();
        }
        #endregion

        #region Unassigned Shifts
        public IActionResult UnassignedShifts()
        {
            return View();
        }
        #endregion

        #region Task Completion
        public IActionResult TaskCompletion()
        {
            return View();
        }
        #endregion

        #region Care Notes Compliance
        public IActionResult CareNotes()
        {
            return View();
        }
        #endregion

        #region Incident Register
        public IActionResult IncidentRegister()
        {
            return View();
        }
        #endregion

        #region MAR Administration
        public IActionResult MARAdmin()
        {
            return View();
        }
        #endregion

        #region Missed & Due Medications
        public IActionResult MissMedications()
        {
            return View();
        }
        #endregion

        #region Medication Stock
        public IActionResult MedicationStock()
        {
            return View();
        }
        #endregion

        #region Reorder Alert
        public IActionResult ReorderAlert()
        {
            return View();
        }
        #endregion

        #region Staff Document Sign-off
        public IActionResult StaffDocument()
        {
            return View();
        }
        #endregion

        #region Document Version History
        public IActionResult DocumentVersion()
        {
            return View();
        }
        #endregion

        #region PPE Stock
        public IActionResult PPEStock()
        {
            return View();
        }
        #endregion

        #region Staff Activity
        public IActionResult StaffActivity()
        {
            return View();
        }
        #endregion

        #region Login & Access Audit
        public IActionResult LoginAccessAudit()
        {
            return View();
        }
        #endregion
    }
}
