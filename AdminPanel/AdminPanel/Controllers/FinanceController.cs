using Microsoft.AspNetCore.Mvc;

namespace AdminPanel.Controllers
{
    public class FinanceController : Controller
    {
        #region Personal Information
        public IActionResult PersonalInfo()
        {
            return View();
        }
        #endregion

        #region Notification Preferences
        public IActionResult ManageNotification()
        {
            return View();
        }
        #endregion

        #region Invoices
        public IActionResult ManageInvoice()
        {
            return View();
        }
        #endregion

        #region Invoice Template
        public IActionResult InvoiceTemplate()
        {
            return View();
        }
        #endregion

        #region Payments
        public IActionResult ManagePayment()
        {
            return View();
        }
        #endregion

        #region Expenses
        public IActionResult ManageExpense()
        {
            return View();
        }
        #endregion

        #region Payment Modes
        public IActionResult PaymentMode()
        {
            return View();
        }
        #endregion

        #region Taxes & Charges
        public IActionResult ManageTax()
        {
            return View();
        }
        #endregion

        #region Finance User
        public IActionResult ManageUser()
        {
            return View();
        }
        #endregion

        #region Audit / Activity Logs
        public IActionResult AuditLog()
        {
            return View();
        }
        #endregion
    }
}
