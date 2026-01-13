using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelLayer
{
    public class TenantEntity : TransactionEntity
    {
        #region Properties
        public Guid TenantHashId { get; set; } = Guid.Empty;
        public Int32 TenantId { get; set; } = 0;
        public string BusinessName { get; set; } = string.Empty;
        public Int32 SubscriptionId { get; set; } = 0;
        public string ContactName { get; set; } = string.Empty;
        public string TenantPhone { get; set; } = string.Empty;
        public string LogoUrl { get; set; } = string.Empty;
        public string TenantAddress { get; set; } = string.Empty;
        public string TenantState { get; set; } = string.Empty;
        public string TenantCountry { get; set; } = string.Empty;
        public string PostCode { get; set; } = string.Empty;
        public string TenantEmail { get; set; } = string.Empty;
        public string PasswordType { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string DesiredPassword { get; set; } = string.Empty;

        public string SubscriptionPlan { get; set; } = string.Empty;
        public string PlanModules { get; set; } = string.Empty;
        public string CreateDate { get; set; } = string.Empty;
        public string CreateBy { get; set; } = string.Empty;
        public string TenantStatus { get; set; } = string.Empty;
        #endregion
    }
}
