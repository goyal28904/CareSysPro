using Microsoft.AspNetCore.Mvc;

namespace AdminPanel.Controllers
{
    public class FinanceReportController : Controller
    {
        #region Revenue Report
        public IActionResult Revenue()
        {
            return View();
        }
        #endregion

        #region Expense Report
        public IActionResult Expense()
        {
            return View();
        }
        #endregion

        #region Profit & Loss Report
        public IActionResult ProfitLoss()
        {
            return View();
        }
        #endregion

        #region Outstanding Payments Report
        public IActionResult OutstandingPayment()
        {
            return View();
        }
        #endregion

        #region Cash Flow Report
        public IActionResult CashFlow()
        {
            return View();
        }
        #endregion

        #region Tax / GST Report
        public IActionResult TaxGST()
        {
            return View();
        }
        #endregion

        #region Audit / Activity Report
        public IActionResult AuditActivity()
        {
            return View();
        }
        #endregion
    }
}
