using Microsoft.AspNetCore.Mvc;

namespace AdminPanel.Controllers
{
    public class AdminReportController : Controller
    {
        #region Tenant Growth
        public IActionResult TenantGrowth()
        {
            return View();
        }
        #endregion

        #region Active vs Suspended Tenants
        public IActionResult TenantStatus()
        {
            return View();
        }
        #endregion

        #region Tenant Usage Summary
        public IActionResult TenantUsageSummary()
        {
            return View();
        }
        #endregion

        #region Revenue by Plan
        public IActionResult RevenuePlan()
        {
            return View();
        }
        #endregion

        #region Expiring Subscriptions
        public IActionResult ExpiringSubscription()
        {
            return View();
        }
        #endregion

        #region Over-limit Usage
        public IActionResult OverlimitUsage()
        {
            return View();
        }
        #endregion

        #region Module Adoption Rate
        public IActionResult ModuleAdoptionRate()
        {
            return View();
        }
        #endregion

        #region Feature Engagement
        public IActionResult FeatureEngagement()
        {
            return View();
        }
        #endregion

        #region Login Success/Failure
        public IActionResult LoginStatus()
        {
            return View();
        }
        #endregion
    }
}
