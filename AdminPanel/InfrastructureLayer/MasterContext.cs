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
    public class MasterContext : IMasterContext
    {
        #region Member Declaration        
        private IErrorLogContext errLogService;
        string iSearchText = string.Empty, iActionType = string.Empty,
               iAccessTypeHashId = "", iBillingCycleHashId = "", iServiceTypeHashId = "",
               iNotificationTypeHashId = "", iTenantRoleHashId = "";
        #endregion

        #region Constructor
        public MasterContext(IErrorLogContext objErrorLog)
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
            iAccessTypeHashId = GetValueOrDefault(Details.SearchParameter, "AccessTypeHashId");
            iBillingCycleHashId = GetValueOrDefault(Details.SearchParameter, "BillingCycleHashId");
            iServiceTypeHashId = GetValueOrDefault(Details.SearchParameter, "ServiceTypeHashId");
            iNotificationTypeHashId = GetValueOrDefault(Details.SearchParameter, "NotificationTypeHashId");
            iTenantRoleHashId = GetValueOrDefault(Details.SearchParameter, "TenantRoleHashId");
        }
        #endregion

        #region Access Type
        public List<AccessTypeEntity> GetAccessTypeList(DataPagingModel Details)
        {
            List<AccessTypeEntity> data = new List<AccessTypeEntity>();
            try
            {
                CommonFilterCriteria(Details);

                //Find values from data paging modal
                string[] tableColumns = {
                    "@ActionType",
                    "@AccessTypeHashId",
                    "@PageNumber",
                    "@PageSize",
                    "@SearchText"
                };
                string[] tableParaValue = {
                    iActionType,
                    iAccessTypeHashId,
                    Convert.ToString(Details.PageNumber),
                    Convert.ToString(Details.PageSize),
                    iSearchText
                };
                data = DatabaseContext.ExecuteSqlData<AccessTypeEntity>(
                    "SP_Get_Access_Type",
                    tableColumns,
                    tableParaValue
                ).ToList();
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "List<AccessTypeEntity> GetAccessTypeList(DataPagingModel Details)";
                objErrorLog.PageLocation = "InfrastructureLayer.MasterContext";
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                errLogService.ErrorHandle(objErrorLog);
            }

            return data;
        }

        public DBExecutionEntity AddEditAccessType(AccessTypeEntity accessTypeEntity)
        {
            DBExecutionEntity objDBExecution = new DBExecutionEntity();
            try
            {
                string[] tableColumns = {
                    "@ActionType",
                    "@AccessTypeHashId",
                    "@AccessType",
                    "@UserId",
                    "@IsActive"
                };
                string[] tableParaValue = {
                    accessTypeEntity.ActionType,
                    Convert.ToString(accessTypeEntity.AccessTypeHashId),
                    accessTypeEntity.AccessType,
                    Convert.ToString(accessTypeEntity.UserId),
                    Convert.ToString(accessTypeEntity.IsActive)
                };

                objDBExecution = DatabaseContext.ExecuteSqlData<DBExecutionEntity>(
                    "SP_Set_Access_Type",
                    tableColumns,
                    tableParaValue
                ).FirstOrDefault();
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "DBExecutionEntity AddEditAccessType(AccessTypeEntity accessTypeEntity)";
                objErrorLog.PageLocation = "InfrastructureLayer.MasterContext";
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                errLogService.ErrorHandle(objErrorLog);
            }
            return objDBExecution;
        }
        #endregion

        #region Billing Cycle
        public List<BillingCycleEntity> GetBillingCycleList(DataPagingModel Details)
        {
            List<BillingCycleEntity> data = new List<BillingCycleEntity>();
            try
            {
                CommonFilterCriteria(Details);

                //Find values from data paging modal
                string[] tableColumns = {
                    "@ActionType",
                    "@BillingCycleHashId",
                    "@PageNumber",
                    "@PageSize",
                    "@SearchText"
                };
                string[] tableParaValue = {
                    iActionType,
                    iBillingCycleHashId,
                    Convert.ToString(Details.PageNumber),
                    Convert.ToString(Details.PageSize),
                    iSearchText
                };
                data = DatabaseContext.ExecuteSqlData<BillingCycleEntity>(
                    "SP_Get_Billing_Cycle",
                    tableColumns,
                    tableParaValue
                ).ToList();
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "List<BillingCycleEntity> GetBillingCycleList(DataPagingModel Details)";
                objErrorLog.PageLocation = "InfrastructureLayer.MasterContext";
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                errLogService.ErrorHandle(objErrorLog);
            }

            return data;
        }

        public DBExecutionEntity AddEditBillingCycle(BillingCycleEntity billingCycleEntity)
        {
            DBExecutionEntity objDBExecution = new DBExecutionEntity();
            try
            {
                string[] tableColumns = {
                    "@ActionType",
                    "@BillingCycleHashId",
                    "@BillingCycle",
                    "@UserId",
                    "@IsActive"
                };
                string[] tableParaValue = {
                    billingCycleEntity.ActionType,
                    Convert.ToString(billingCycleEntity.BillingCycleHashId),
                    billingCycleEntity.BillingCycle,
                    Convert.ToString(billingCycleEntity.UserId),
                    Convert.ToString(billingCycleEntity.IsActive)
                };

                objDBExecution = DatabaseContext.ExecuteSqlData<DBExecutionEntity>(
                    "SP_Set_Billing_Cycle",
                    tableColumns,
                    tableParaValue
                ).FirstOrDefault();
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "DBExecutionEntity AddEditBillingCycle(BillingCycleEntity billingCycleEntity)";
                objErrorLog.PageLocation = "InfrastructureLayer.MasterContext";
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                errLogService.ErrorHandle(objErrorLog);
            }
            return objDBExecution;
        }
        #endregion

        #region Service Type
        public List<ServiceTypeEntity> GetServiceTypeList(DataPagingModel Details)
        {
            List<ServiceTypeEntity> data = new List<ServiceTypeEntity>();
            try
            {
                CommonFilterCriteria(Details);

                //Find values from data paging modal
                string[] tableColumns = {
                    "@ActionType",
                    "@ServiceTypeHashId",
                    "@PageNumber",
                    "@PageSize",
                    "@SearchText"
                };
                string[] tableParaValue = {
                    iActionType,
                    iServiceTypeHashId,
                    Convert.ToString(Details.PageNumber),
                    Convert.ToString(Details.PageSize),
                    iSearchText
                };
                data = DatabaseContext.ExecuteSqlData<ServiceTypeEntity>(
                    "SP_Get_Service_Type",
                    tableColumns,
                    tableParaValue
                ).ToList();
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "List<ServiceTypeEntity> GetServiceTypeList(DataPagingModel Details)";
                objErrorLog.PageLocation = "InfrastructureLayer.MasterContext";
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                errLogService.ErrorHandle(objErrorLog);
            }

            return data;
        }

        public DBExecutionEntity AddEditServiceType(ServiceTypeEntity serviceTypeEntity)
        {
            DBExecutionEntity objDBExecution = new DBExecutionEntity();
            try
            {
                string[] tableColumns = {
                    "@ActionType",
                    "@ServiceTypeHashId",
                    "@ServiceType",
                    "@UserId",
                    "@IsActive"
                };
                string[] tableParaValue = {
                    serviceTypeEntity.ActionType,
                    Convert.ToString(serviceTypeEntity.ServiceTypeHashId),
                    serviceTypeEntity.ServiceType,
                    Convert.ToString(serviceTypeEntity.UserId),
                    Convert.ToString(serviceTypeEntity.IsActive)
                };

                objDBExecution = DatabaseContext.ExecuteSqlData<DBExecutionEntity>(
                    "SP_Set_Service_Type",
                    tableColumns,
                    tableParaValue
                ).FirstOrDefault();
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "DBExecutionEntity AddEditServiceType(ServiceTypeEntity serviceTypeEntity)";
                objErrorLog.PageLocation = "InfrastructureLayer.MasterContext";
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                errLogService.ErrorHandle(objErrorLog);
            }
            return objDBExecution;
        }
        #endregion

        #region Notification Type
        public List<NotificationTypeEntity> GetNotificationTypeList(DataPagingModel Details)
        {
            List<NotificationTypeEntity> data = new List<NotificationTypeEntity>();
            try
            {
                CommonFilterCriteria(Details);

                //Find values from data paging modal
                string[] tableColumns = {
                    "@ActionType",
                    "@NotificationTypeHashId",
                    "@PageNumber",
                    "@PageSize",
                    "@SearchText"
                };
                string[] tableParaValue = {
                    iActionType,
                    iNotificationTypeHashId,
                    Convert.ToString(Details.PageNumber),
                    Convert.ToString(Details.PageSize),
                    iSearchText
                };
                data = DatabaseContext.ExecuteSqlData<NotificationTypeEntity>(
                    "SP_Get_Notification_Type",
                    tableColumns,
                    tableParaValue
                ).ToList();
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "List<NotificationTypeEntity> GetNotificationTypeList(DataPagingModel Details)";
                objErrorLog.PageLocation = "InfrastructureLayer.MasterContext";
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                errLogService.ErrorHandle(objErrorLog);
            }

            return data;
        }

        public DBExecutionEntity AddEditNotificationType(NotificationTypeEntity notificationTypeEntity)
        {
            DBExecutionEntity objDBExecution = new DBExecutionEntity();
            try
            {
                string[] tableColumns = {
                    "@ActionType",
                    "@NotificationTypeHashId",
                    "@NotificationType",
                    "@UserId",
                    "@IsActive"
                };
                string[] tableParaValue = {
                    notificationTypeEntity.ActionType,
                    Convert.ToString(notificationTypeEntity.NotificationTypeHashId),
                    notificationTypeEntity.NotificationType,
                    Convert.ToString(notificationTypeEntity.UserId),
                    Convert.ToString(notificationTypeEntity.IsActive)
                };

                objDBExecution = DatabaseContext.ExecuteSqlData<DBExecutionEntity>(
                    "SP_Set_Notification_Type",
                    tableColumns,
                    tableParaValue
                ).FirstOrDefault();
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "DBExecutionEntity AddEditNotificationType(NotificationTypeEntity notificationTypeEntity)";
                objErrorLog.PageLocation = "InfrastructureLayer.MasterContext";
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                errLogService.ErrorHandle(objErrorLog);
            }
            return objDBExecution;
        }
        #endregion

        #region Tenant Roles
        public List<TenantRoleEntity> GetTenantRoleList(DataPagingModel Details)
        {
            List<TenantRoleEntity> data = new List<TenantRoleEntity>();
            try
            {
                CommonFilterCriteria(Details);

                //Find values from data paging modal
                string[] tableColumns = {
                    "@ActionType",
                    "@TenantRoleHashId",
                    "@PageNumber",
                    "@PageSize",
                    "@SearchText"
                };
                string[] tableParaValue = {
                    iActionType,
                    iTenantRoleHashId,
                    Convert.ToString(Details.PageNumber),
                    Convert.ToString(Details.PageSize),
                    iSearchText
                };
                data = DatabaseContext.ExecuteSqlData<TenantRoleEntity>(
                    "SP_Get_Tenant_Roles",
                    tableColumns,
                    tableParaValue
                ).ToList();
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "List<TenantRoleEntity> GetTenantRoleList(DataPagingModel Details)";
                objErrorLog.PageLocation = "InfrastructureLayer.MasterContext";
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                errLogService.ErrorHandle(objErrorLog);
            }

            return data;
        }

        public DBExecutionEntity AddEditTenantRole(TenantRoleEntity tenantRoleEntity)
        {
            DBExecutionEntity objDBExecution = new DBExecutionEntity();
            try
            {
                string[] tableColumns = {
                    "@ActionType",
                    "@TenantRoleHashId",
                    "@TenantId",
                    "@RoleName",
                    "@RoleDescription",
                    "@UserId",
                    "@IsActive"
                };
                string[] tableParaValue = {
                    tenantRoleEntity.ActionType,
                    Convert.ToString(tenantRoleEntity.TenantRoleHashId),
                    Convert.ToString(tenantRoleEntity.TenantId),
                    tenantRoleEntity.RoleName,
                    tenantRoleEntity.RoleDescription,
                    Convert.ToString(tenantRoleEntity.UserId),
                    Convert.ToString(tenantRoleEntity.IsActive)
                };

                objDBExecution = DatabaseContext.ExecuteSqlData<DBExecutionEntity>(
                    "SP_Set_Tenant_Roles",
                    tableColumns,
                    tableParaValue
                ).FirstOrDefault();
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "DBExecutionEntity AddEditTenantRole(TenantRoleEntity tenantRoleEntity)";
                objErrorLog.PageLocation = "InfrastructureLayer.MasterContext";
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                errLogService.ErrorHandle(objErrorLog);
            }
            return objDBExecution;
        }
        #endregion
    }
}
