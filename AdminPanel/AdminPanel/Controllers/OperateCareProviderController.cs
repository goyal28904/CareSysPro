using Microsoft.AspNetCore.Mvc;

namespace AdminPanel.Controllers
{
    public class OperateCareProviderController : Controller
    {
        #region Service Users
        public IActionResult ServiceUser()
        {
            return View();
        }
        #endregion

        #region Rota (Roster) / Scheduling
        public IActionResult RotaScheduling()
        {
            return View();
        }
        //Unassigned Shifts
        public IActionResult UnassignShift()
        {
            return View();
        }
        //Shift Templates
        public IActionResult ShiftTemplate()
        {
            return View();
        }
        //Staff Availability
        public IActionResult StaffAvailability()
        {
            return View();
        }
        //Published Rota (Roster)
        public IActionResult PublishRota()
        {
            return View();
        }
        #endregion

        #region Task Management
        //Task Template
        public IActionResult TaskTemplate()
        {
            return View();
        }
        //Task Assignments
        public IActionResult TaskAssignment()
        {
            return View();
        }       
        //Task Monitoring Dashboard
        public IActionResult TaskMonitoring()
        {
            return View();
        }        
        #endregion

        #region Notes Management
        public IActionResult ManageNotes()
        {
            return View();
        }
        #endregion

        #region Incidents Management
        public IActionResult ManageIncident()
        {
            return View();
        }
        #endregion

        #region MAR (Medication Administration Record) Management
        //MAR Dashboard
        public IActionResult MARDashboard()
        {
            return View();
        }
        //Monthly MAR Grid
        public IActionResult MonthlyMAR()
        {
            return View();
        }
        //Medication Setup
        public IActionResult Medication()
        {
            return View();
        }
        //MAR Table View (Administration Log)
        public IActionResult MARList()
        {
            return View();
        }
        #endregion

        #region Medication Stock Count & Reorder
        public IActionResult MedicationStock()
        {
            return View();
        }
        #endregion

        #region Medication Dictionary
        public IActionResult MedicationDictionary()
        {
            return View();
        }
        #endregion

        #region Document
        public IActionResult Document()
        {
            return View();
        }
        #endregion

        #region PPE Stock
        public IActionResult PpeStock()
        {
            return View();
        }
        #endregion

        #region CarePlan
        public IActionResult CarePlan()
        {
            return View();
        }
        #endregion

        #region Risk Assessment
        public IActionResult RiskAssessment()
        {
            return View();
        }
        #endregion

        #region Audit Log
        public IActionResult AuditLog()
        {
            return View();
        }
        #endregion
    }
}
