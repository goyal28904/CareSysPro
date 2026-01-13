using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelLayer
{
    public class AccessTypeEntity : TransactionEntity
    {
        #region Properties
        public Guid AccessTypeHashId { get; set; } = Guid.Empty;
        public Int32 AccessTypeId { get; set; } = 0;
        public string AccessType { get; set; } = string.Empty;  
        #endregion
    }

    public class BillingCycleEntity : TransactionEntity
    {
        #region Properties
        public Guid BillingCycleHashId { get; set; } = Guid.Empty;
        public Int32 BillingCycleId { get; set; } = 0;
        public string BillingCycle { get; set; } = string.Empty;
        #endregion
    }

    public class NotificationTypeEntity : TransactionEntity
    {
        #region Properties
        public Guid NotificationTypeHashId { get; set; } = Guid.Empty;
        public Int32 NotificationTypeId { get; set; } = 0;
        public string NotificationType { get; set; } = string.Empty;
        #endregion
    }

    public class ServiceTypeEntity : TransactionEntity
    {
        #region Properties
        public Guid ServiceTypeHashId { get; set; } = Guid.Empty;
        public Int32 ServiceTypeId { get; set; } = 0;
        public string ServiceType { get; set; } = string.Empty;
        #endregion
    }

    public class TenantRoleEntity : TransactionEntity
    {
        #region Properties
        public Guid TenantRoleHashId { get; set; } = Guid.Empty;
        public Int32 TenantRoleId { get; set; } = 0;
        public Int32 TenantId { get; set; } = 0;
        public string RoleName { get; set; } = string.Empty;
        public string RoleDescription { get; set; } = string.Empty;
        #endregion
    }
}
