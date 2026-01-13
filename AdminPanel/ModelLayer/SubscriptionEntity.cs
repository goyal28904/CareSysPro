using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelLayer
{
    public class SubscriptionEntity : TransactionEntity
    {
        #region Properties
        public Guid SubscriptionHashId { get; set; } = Guid.Empty;
        public Int32 SubscriptionId { get; set; } = 0;
        public string PlanName { get; set; } = string.Empty;
        public decimal PlanPrice { get; set; } = 0;
        public Int32 BillingCycleId { get; set; } = 0;
        public Int32 UserLimit { get; set; } = 0;
        public string PlanModules { get; set; } = string.Empty;

        public string BillingCycle { get; set; } = string.Empty;
        public string CreateDate { get; set; } = string.Empty;
        public string CreateBy { get; set; } = string.Empty;
        public string PlanStatus { get; set; } = string.Empty;
        #endregion
    }
}
