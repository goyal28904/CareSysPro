using ModelLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceLayer
{
    public interface IMasterContext
    {
        #region Access Type
        List<AccessTypeEntity> GetAccessTypeList(DataPagingModel Details);
        DBExecutionEntity AddEditAccessType(AccessTypeEntity accessTypeEntity);
        #endregion

        #region Billing Cycle
        List<BillingCycleEntity> GetBillingCycleList(DataPagingModel Details);
        DBExecutionEntity AddEditBillingCycle(BillingCycleEntity billingCycleEntity);
        #endregion

        #region Service Type
        List<ServiceTypeEntity> GetServiceTypeList(DataPagingModel Details);
        DBExecutionEntity AddEditServiceType(ServiceTypeEntity serviceTypeEntity);
        #endregion

        #region Notification Type
        List<NotificationTypeEntity> GetNotificationTypeList(DataPagingModel Details);
        DBExecutionEntity AddEditNotificationType(NotificationTypeEntity notificationTypeEntity);
        #endregion

        #region Tenant Roles
        List<TenantRoleEntity> GetTenantRoleList(DataPagingModel Details);
        DBExecutionEntity AddEditTenantRole(TenantRoleEntity tenantRoleEntity);
        #endregion
    }
}
