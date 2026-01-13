using ModelLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceLayer
{
    public interface IAdminContext
    {
        #region Tenant
        List<TenantEntity> GetTenantList(DataPagingModel Details);
        DBExecutionEntity AddEditTenant(TenantEntity tenantEntity);
        #endregion

        #region Module
        List<ModuleEntity> GetModuleList(DataPagingModel Details);
        DBExecutionEntity AddEditModule(ModuleEntity moduleEntity);
        #endregion

        #region Subscription
        List<SubscriptionEntity> GetSubscriptionList(DataPagingModel Details);
        DBExecutionEntity AddEditSubscription(SubscriptionEntity subscriptionEntity);
        #endregion

        #region Notification
        List<NotificationEntity> GetNotificationList(DataPagingModel Details);
        DBExecutionEntity AddEditNotification(NotificationEntity notificationEntity);
        #endregion

        #region TenantPermission
        List<TenantPermissionEntity> GetTenantPermissionList(DataPagingModel Details);
        DBExecutionEntity AddEditTenantPermission(TenantPermissionEntity tenantPermissionEntity);
        #endregion
    }
}
