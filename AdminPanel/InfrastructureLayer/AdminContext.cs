using InfrastructrureLayer;
using InterfaceLayer;
using ModelLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfrastructureLayer
{
    public class AdminContext : IAdminContext
    {
        #region Member Declaration        
        private IErrorLogContext errLogService;
        string iSearchText = string.Empty, iActionType = string.Empty, iTenantHashId = "", 
               iModuleHashId = "", iSubscriptionHashId = "", iNotificationHashId = "",
               iTenantPermissionHashId = "";
        #endregion

        #region Constructor
        public AdminContext(IErrorLogContext objErrorLog)
        {
            errLogService = objErrorLog;
        }
        #endregion

        #region Common Filter      
        string GetValueOrDefault(Dictionary<string, string> parameters, string key, string defaultValue = "")
        {
            if (parameters.TryGetValue(key, out string value))
            {
                return string.IsNullOrEmpty(value) ? defaultValue : value;
            }
            return defaultValue;
        }

        public void CommonFilterCriteria(DataPagingModel Details)
        {
            iSearchText = GetValueOrDefault(Details.SearchParameter, "SearchText");
            iActionType = GetValueOrDefault(Details.SearchParameter, "ActionType");
            iTenantHashId = GetValueOrDefault(Details.SearchParameter, "TenantHashId");
            iModuleHashId = GetValueOrDefault(Details.SearchParameter, "ModuleHashId");
            iSubscriptionHashId = GetValueOrDefault(Details.SearchParameter, "SubscriptionHashId");
            iNotificationHashId = GetValueOrDefault(Details.SearchParameter, "NotificationHashId");
            iTenantPermissionHashId = GetValueOrDefault(Details.SearchParameter, "TenantPermissionHashId");
        }
        #endregion

        #region Tenant
        public List<TenantEntity> GetTenantList(DataPagingModel Details)
        {
            List<TenantEntity> data = new List<TenantEntity>();
            try
            {
                CommonFilterCriteria(Details);

                //Find values from data paging modal
                string[] tableColumns = {
                    "@ActionType",
                    "@TenantHashId",
                    "@PageNumber",
                    "@PageSize",
                    "@SearchText"
                };
                string[] tableParaValue = {
                    iActionType,
                    iTenantHashId,
                    Convert.ToString(Details.PageNumber),
                    Convert.ToString(Details.PageSize),
                    iSearchText
                };
                data = DatabaseContext.ExecuteSqlData<TenantEntity>(
                    "SP_Get_Tenant",
                    tableColumns,
                    tableParaValue
                ).ToList();
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "List<TenantEntity> GetTenantList(DataPagingModel Details)";
                objErrorLog.PageLocation = "InfrastructureLayer.AdminContext";
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                errLogService.ErrorHandle(objErrorLog);
            }

            return data;
        }

        public DBExecutionEntity AddEditTenant(TenantEntity tenantEntity)
        {
            DBExecutionEntity objDBExecution = new DBExecutionEntity();
            try
            {
                string[] tableColumns = {
                    "@ActionType",
                    "@TenantHashId",
                    "@BusinessName",
                    "@SubscriptionId",
                    "@ContactName",
                    "@TenantPhone",
                    "@LogoUrl",
                    "@TenantAddress",
                    "@TenantState",
                    "@TenantCountry",
                    "@PostCode",
                    "@TenantEmail",
                    "@PasswordType",
                    "@PasswordHash",
                    "@DesiredPassword",
                    "@UserId",
                    "@IsActive"
                };
                string[] tableParaValue = {
                    tenantEntity.ActionType,
                    Convert.ToString(tenantEntity.TenantHashId),
                    tenantEntity.BusinessName,
                    Convert.ToString(tenantEntity.SubscriptionId),
                    tenantEntity.ContactName,
                    tenantEntity.TenantPhone,
                    tenantEntity.LogoUrl,
                    tenantEntity.TenantAddress,
                    tenantEntity.TenantState,
                    tenantEntity.TenantCountry,
                    tenantEntity.PostCode,
                    tenantEntity.TenantEmail,
                    tenantEntity.PasswordType,
                    tenantEntity.PasswordHash,
                    tenantEntity.DesiredPassword,
                    Convert.ToString(tenantEntity.UserId),
                    Convert.ToString(tenantEntity.IsActive)
                };

                objDBExecution = DatabaseContext.ExecuteSqlData<DBExecutionEntity>(
                    "SP_Set_Tenant",
                    tableColumns,
                    tableParaValue
                ).FirstOrDefault();
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "DBExecutionEntity AddEditTenant(TenantEntity tenantEntity)";
                objErrorLog.PageLocation = "InfrastructureLayer.AdminContext";
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                errLogService.ErrorHandle(objErrorLog);
            }
            return objDBExecution;
        }
        #endregion

        #region Module
        public List<ModuleEntity> GetModuleList(DataPagingModel Details)
        {
            List<ModuleEntity> data = new List<ModuleEntity>();
            try
            {
                CommonFilterCriteria(Details);

                //Find values from data paging modal
                string[] tableColumns = {
                    "@ActionType",
                    "@ModuleHashId",
                    "@PageNumber",
                    "@PageSize",
                    "@SearchText"
                };
                string[] tableParaValue = {
                    iActionType,
                    iModuleHashId,
                    Convert.ToString(Details.PageNumber),
                    Convert.ToString(Details.PageSize),
                    iSearchText
                };
                data = DatabaseContext.ExecuteSqlData<ModuleEntity>(
                    "SP_Get_Module",
                    tableColumns,
                    tableParaValue
                ).ToList();
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "List<ModuleEntity> GetModuleList(DataPagingModel Details)";
                objErrorLog.PageLocation = "InfrastructureLayer.AdminContext";
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                errLogService.ErrorHandle(objErrorLog);
            }

            return data;
        }

        public DBExecutionEntity AddEditModule(ModuleEntity moduleEntity)
        {
            DBExecutionEntity objDBExecution = new DBExecutionEntity();
            try
            {
                string[] tableColumns = {
                    "@ActionType",
                    "@ModuleHashId",
                    "@ModuleName",
                    "@ModulePrice",
                    "@IsBillable",
                    "@UserId",
                    "@IsActive"
                };
                string[] tableParaValue = {
                    moduleEntity.ActionType,
                    Convert.ToString(moduleEntity.ModuleHashId),
                    moduleEntity.ModuleName,
                    Convert.ToString(moduleEntity.ModulePrice),
                    Convert.ToString(moduleEntity.IsBillable),
                    Convert.ToString(moduleEntity.UserId),
                    Convert.ToString(moduleEntity.IsActive)
                };

                objDBExecution = DatabaseContext.ExecuteSqlData<DBExecutionEntity>(
                    "SP_Set_Module",
                    tableColumns,
                    tableParaValue
                ).FirstOrDefault();
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "DBExecutionEntity AddEditModule(ModuleEntity moduleEntity)";
                objErrorLog.PageLocation = "InfrastructureLayer.AdminContext";
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                errLogService.ErrorHandle(objErrorLog);
            }
            return objDBExecution;
        }
        #endregion

        #region Subscription
        public List<SubscriptionEntity> GetSubscriptionList(DataPagingModel Details)
        {
            List<SubscriptionEntity> data = new List<SubscriptionEntity>();
            try
            {
                CommonFilterCriteria(Details);

                //Find values from data paging modal
                string[] tableColumns = {
                    "@ActionType",
                    "@SubscriptionHashId",
                    "@PageNumber",
                    "@PageSize",
                    "@SearchText"
                };
                string[] tableParaValue = {
                    iActionType,
                    iSubscriptionHashId,
                    Convert.ToString(Details.PageNumber),
                    Convert.ToString(Details.PageSize),
                    iSearchText
                };
                data = DatabaseContext.ExecuteSqlData<SubscriptionEntity>(
                    "SP_Get_Subscription",
                    tableColumns,
                    tableParaValue
                ).ToList();
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "List<SubscriptionEntity> GetSubscriptionList(DataPagingModel Details)";
                objErrorLog.PageLocation = "InfrastructureLayer.AdminContext";
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                errLogService.ErrorHandle(objErrorLog);
            }

            return data;
        }

        public DBExecutionEntity AddEditSubscription(SubscriptionEntity subscriptionEntity)
        {
            DBExecutionEntity objDBExecution = new DBExecutionEntity();
            try
            {
                string[] tableColumns = {
                    "@ActionType",
                    "@SubscriptionHashId",
                    "@PlanName",
                    "@PlanPrice",
                    "@BillingCycleId",
                    "@UserLimit",
                    "@PlanModules",
                    "@UserId",
                    "@IsActive"
                };
                string[] tableParaValue = {
                    subscriptionEntity.ActionType,
                    Convert.ToString(subscriptionEntity.SubscriptionHashId),
                    subscriptionEntity.PlanName,
                    Convert.ToString(subscriptionEntity.PlanPrice),
                    Convert.ToString(subscriptionEntity.BillingCycleId),
                    Convert.ToString(subscriptionEntity.UserLimit),
                    subscriptionEntity.PlanModules,
                    Convert.ToString(subscriptionEntity.UserId),
                    Convert.ToString(subscriptionEntity.IsActive)
                };

                objDBExecution = DatabaseContext.ExecuteSqlData<DBExecutionEntity>(
                    "SP_Set_Subscription",
                    tableColumns,
                    tableParaValue
                ).FirstOrDefault();
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "DBExecutionEntity AddEditSubscription(SubscriptionEntity subscriptionEntity)";
                objErrorLog.PageLocation = "InfrastructureLayer.AdminContext";
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                errLogService.ErrorHandle(objErrorLog);
            }
            return objDBExecution;
        }
        #endregion

        #region Notification
        public List<NotificationEntity> GetNotificationList(DataPagingModel Details)
        {
            List<NotificationEntity> data = new List<NotificationEntity>();
            try
            {
                CommonFilterCriteria(Details);

                //Find values from data paging modal
                string[] tableColumns = {
                    "@ActionType",
                    "@NotificationHashId",
                    "@PageNumber",
                    "@PageSize",
                    "@SearchText"
                };
                string[] tableParaValue = {
                    iActionType,
                    iNotificationHashId,
                    Convert.ToString(Details.PageNumber),
                    Convert.ToString(Details.PageSize),
                    iSearchText
                };
                data = DatabaseContext.ExecuteSqlData<NotificationEntity>(
                    "SP_Get_Notification",
                    tableColumns,
                    tableParaValue
                ).ToList();
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "List<NotificationEntity> GetNotificationList(DataPagingModel Details)";
                objErrorLog.PageLocation = "InfrastructureLayer.AdminContext";
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                errLogService.ErrorHandle(objErrorLog);
            }

            return data;
        }

        public DBExecutionEntity AddEditNotification(NotificationEntity notificationEntity)
        {
            DBExecutionEntity objDBExecution = new DBExecutionEntity();
            try
            {
                string[] tableColumns = {
                    "@ActionType",
                    "@NotificationHashId",
                    "@NotificationTypeId",
                    "@NotificationTitle",
                    "@NotificationDesc",
                    "@IsSend",
                    "@UserId",
                    "@IsActive"
                };
                string[] tableParaValue = {
                    notificationEntity.ActionType,
                    Convert.ToString(notificationEntity.NotificationHashId),
                    Convert.ToString(notificationEntity.NotificationTypeId),
                    notificationEntity.NotificationTitle,
                    notificationEntity.NotificationDesc,
                    Convert.ToString(notificationEntity.IsSend),
                    Convert.ToString(notificationEntity.UserId),
                    Convert.ToString(notificationEntity.IsActive)
                };

                objDBExecution = DatabaseContext.ExecuteSqlData<DBExecutionEntity>(
                    "SP_Set_Notification",
                    tableColumns,
                    tableParaValue
                ).FirstOrDefault();
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "DBExecutionEntity AddEditNotification(NotificationEntity notificationEntity)";
                objErrorLog.PageLocation = "InfrastructureLayer.AdminContext";
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                errLogService.ErrorHandle(objErrorLog);
            }
            return objDBExecution;
        }
        #endregion

        #region Tenant Permissions
        public List<TenantPermissionEntity> GetTenantPermissionList(DataPagingModel Details)
        {
            List<TenantPermissionEntity> data = new List<TenantPermissionEntity>();
            try
            {
                CommonFilterCriteria(Details);

                //Find values from data paging modal
                string[] tableColumns = {
                    "@ActionType",
                    "@TenantPermissionHashId",
                    "@PageNumber",
                    "@PageSize",
                    "@SearchText"
                };
                string[] tableParaValue = {
                    iActionType,
                    iTenantPermissionHashId,
                    Convert.ToString(Details.PageNumber),
                    Convert.ToString(Details.PageSize),
                    iSearchText
                };
                data = DatabaseContext.ExecuteSqlData<TenantPermissionEntity>(
                    "SP_Get_Tenant_Permission",
                    tableColumns,
                    tableParaValue
                ).ToList();
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "List<TenantPermissionEntity> GetTenantPermissionList(DataPagingModel Details)";
                objErrorLog.PageLocation = "InfrastructureLayer.AdminContext";
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                errLogService.ErrorHandle(objErrorLog);
            }

            return data;
        }

        public DBExecutionEntity AddEditTenantPermission(TenantPermissionEntity tenantPermissionEntity)
        {
            DBExecutionEntity objDBExecution = new DBExecutionEntity();
            try
            {
                string[] tableColumns = {
                    "@ActionType",
                    "@TenantPermissionHashId",
                    "@TenantId",
                    "@AccessTypes",
                    "@ValidFrom",
                    "@ValidTo",
                    "@IsSend",
                    "@UserId",
                    "@IsActive"
                };
                string[] tableParaValue = {
                    tenantPermissionEntity.ActionType,
                    Convert.ToString(tenantPermissionEntity.TenantPermissionHashId),
                    Convert.ToString(tenantPermissionEntity.TenantId),
                    tenantPermissionEntity.AccessTypes,
                    tenantPermissionEntity.ValidFrom,
                    tenantPermissionEntity.ValidTo,
                    Convert.ToString(tenantPermissionEntity.IsSend),
                    Convert.ToString(tenantPermissionEntity.UserId),
                    Convert.ToString(tenantPermissionEntity.IsActive)
                };

                objDBExecution = DatabaseContext.ExecuteSqlData<DBExecutionEntity>(
                    "SP_Set_Tenant_Permission",
                    tableColumns,
                    tableParaValue
                ).FirstOrDefault();
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "DBExecutionEntity AddEditTenantPermission(TenantPermissionEntity tenantPermissionEntity)";
                objErrorLog.PageLocation = "InfrastructureLayer.AdminContext";
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                errLogService.ErrorHandle(objErrorLog);
            }
            return objDBExecution;
        }
        #endregion
    }
}
