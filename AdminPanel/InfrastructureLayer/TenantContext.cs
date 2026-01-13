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
    public class TenantContext : ITenantContext
    {
        #region Member Declaration        
        private IErrorLogContext errLogService;
        string iSearchText = string.Empty, iActionType = string.Empty, iTenantUserHashId = "",
               iTenantRolePermissionHashId = "", iDepartmentHashId = "", iLocationHashId = "";
        #endregion

        #region Constructor
        public TenantContext(IErrorLogContext objErrorLog)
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
            iTenantUserHashId = GetValueOrDefault(Details.SearchParameter, "TenantUserHashId");
            iTenantRolePermissionHashId = GetValueOrDefault(Details.SearchParameter, "TenantRolePermissionHashId");
            iDepartmentHashId = GetValueOrDefault(Details.SearchParameter, "DepartmentHashId");
            iLocationHashId = GetValueOrDefault(Details.SearchParameter, "LocationHashId");
        }
        #endregion

        #region Tenant Users
        public List<TenantUserEntity> GetTenantUserList(DataPagingModel Details)
        {
            List<TenantUserEntity> data = new List<TenantUserEntity>();
            try
            {
                CommonFilterCriteria(Details);

                //Find values from data paging modal
                string[] tableColumns = {
                    "@ActionType",
                    "@TenantUserHashId",
                    "@PageNumber",
                    "@PageSize",
                    "@SearchText"
                };
                string[] tableParaValue = {
                    iActionType,
                    iTenantUserHashId,
                    Convert.ToString(Details.PageNumber),
                    Convert.ToString(Details.PageSize),
                    iSearchText
                };
                data = DatabaseContext.ExecuteSqlData<TenantUserEntity>(
                    "SP_Get_Tenant_Users",
                    tableColumns,
                    tableParaValue
                ).ToList();
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "List<TenantUserEntity> GetTenantUserList(DataPagingModel Details)";
                objErrorLog.PageLocation = "InfrastructureLayer.CareProviderContext";
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                errLogService.ErrorHandle(objErrorLog);
            }

            return data;
        }

        public DBExecutionEntity AddEditTenantUser(TenantUserEntity tenantUserEntity)
        {
            DBExecutionEntity objDBExecution = new DBExecutionEntity();
            try
            {
                string[] tableColumns = {
                    "@ActionType",
                    "@TenantUserHashId",
                    "@TenantId",
                    "@FirstName",
                    "@LastName",
                    "@Email",
                    "@Mobile",
                    "@TenantRoleId",
                    "@DepartmentId",
                    "@ChooseLocations",
                    "@IsDefaultDashboard",
                    "@PasswordType",
                    "@PasswordHash",
                    "@DesiredPassword",
                    "@UserId",
                    "@IsActive"
                };
                string[] tableParaValue = {
                    tenantUserEntity.ActionType,
                    Convert.ToString(tenantUserEntity.TenantUserHashId),
                    Convert.ToString(tenantUserEntity.TenantId),
                    tenantUserEntity.FirstName,
                    tenantUserEntity.LastName,
                    tenantUserEntity.Email,
                    tenantUserEntity.Mobile,
                    Convert.ToString(tenantUserEntity.TenantRoleId),
                    Convert.ToString(tenantUserEntity.DepartmentId),
                    tenantUserEntity.ChooseLocations,
                    Convert.ToString(tenantUserEntity.IsDefaultDashboard),
                    tenantUserEntity.PasswordType,
                    tenantUserEntity.PasswordHash,
                    tenantUserEntity.DesiredPassword,
                    Convert.ToString(tenantUserEntity.UserId),
                    Convert.ToString(tenantUserEntity.IsActive)
                };

                objDBExecution = DatabaseContext.ExecuteSqlData<DBExecutionEntity>(
                    "SP_Set_Tenant_Users",
                    tableColumns,
                    tableParaValue
                ).FirstOrDefault();
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "DBExecutionEntity AddEditTenantUser(TenantUserEntity tenantUserEntity)";
                objErrorLog.PageLocation = "InfrastructureLayer.CareProviderContext";
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                errLogService.ErrorHandle(objErrorLog);
            }
            return objDBExecution;
        }
        #endregion

        #region Tenant User Permission
        public List<TenantUserPermissionEntity> GetTenantUserPermissionList(DataPagingModel Details)
        {
            List<TenantUserPermissionEntity> data = new List<TenantUserPermissionEntity>();
            try
            {
                CommonFilterCriteria(Details);

                //Find values from data paging modal
                string[] tableColumns = {
                    "@ActionType",
                    "@TenantRolePermissionHashId",
                    "@PageNumber",
                    "@PageSize",
                    "@SearchText"
                };
                string[] tableParaValue = {
                    iActionType,
                    iTenantRolePermissionHashId,
                    Convert.ToString(Details.PageNumber),
                    Convert.ToString(Details.PageSize),
                    iSearchText
                };
                data = DatabaseContext.ExecuteSqlData<TenantUserPermissionEntity>(
                    "SP_Get_Tenant_UserPermission",
                    tableColumns,
                    tableParaValue
                ).ToList();
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "List<TenantUserPermissionEntity> GetTenantUserPermissionList(DataPagingModel Details)";
                objErrorLog.PageLocation = "InfrastructureLayer.CareProviderContext";
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                errLogService.ErrorHandle(objErrorLog);
            }

            return data;
        }

        public DBExecutionEntity AddEditTenantUserPermission(TenantUserPermissionEntity tenantUserPermissionEntity)
        {
            DBExecutionEntity objDBExecution = new DBExecutionEntity();
            try
            {
                string[] tableColumns = {
                    "@ActionType",
                    "@TenantRolePermissionHashId",
                    "@TenantId",
                    "@TenantRoleId",
                    "@ModuleId",
                    "@AccessTypes",
                    "@UserId",
                    "@IsActive"
                };
                string[] tableParaValue = {
                    tenantUserPermissionEntity.ActionType,
                    Convert.ToString(tenantUserPermissionEntity.TenantRolePermissionHashId),
                    Convert.ToString(tenantUserPermissionEntity.TenantId),
                    Convert.ToString(tenantUserPermissionEntity.TenantRoleId),
                    Convert.ToString(tenantUserPermissionEntity.ModuleId),
                    tenantUserPermissionEntity.AccessTypes,
                    Convert.ToString(tenantUserPermissionEntity.UserId),
                    Convert.ToString(tenantUserPermissionEntity.IsActive)
                };

                objDBExecution = DatabaseContext.ExecuteSqlData<DBExecutionEntity>(
                    "SP_Set_Tenant_UserPermission",
                    tableColumns,
                    tableParaValue
                ).FirstOrDefault();
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "DBExecutionEntity AddEditTenantUserPermission(TenantUserPermissionEntity tenantUserPermissionEntity)";
                objErrorLog.PageLocation = "InfrastructureLayer.CareProviderContext";
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                errLogService.ErrorHandle(objErrorLog);
            }
            return objDBExecution;
        }
        #endregion

        #region Department
        public List<DepartmentEntity> GetDepartmentList(DataPagingModel Details)
        {
            List<DepartmentEntity> data = new List<DepartmentEntity>();
            try
            {
                CommonFilterCriteria(Details);

                //Find values from data paging modal
                string[] tableColumns = {
                    "@ActionType",
                    "@DepartmentHashId",
                    "@PageNumber",
                    "@PageSize",
                    "@SearchText"
                };
                string[] tableParaValue = {
                    iActionType,
                    iDepartmentHashId,
                    Convert.ToString(Details.PageNumber),
                    Convert.ToString(Details.PageSize),
                    iSearchText
                };
                data = DatabaseContext.ExecuteSqlData<DepartmentEntity>(
                    "SP_Get_Department",
                    tableColumns,
                    tableParaValue
                ).ToList();
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "List<DepartmentEntity> GetDepartmentList(DataPagingModel Details)";
                objErrorLog.PageLocation = "InfrastructureLayer.CareProviderContext";
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                errLogService.ErrorHandle(objErrorLog);
            }

            return data;
        }

        public DBExecutionEntity AddEditDepartment(DepartmentEntity departmentEntity)
        {
            DBExecutionEntity objDBExecution = new DBExecutionEntity();
            try
            {
                string[] tableColumns = {
                    "@ActionType",
                    "@DepartmentHashId",
                    "@TenantId",
                    "@DepartmentName",
                    "@AssignedUsers",
                    "@LocationId",
                    "@UserId",
                    "@IsActive"
                };
                string[] tableParaValue = {
                    departmentEntity.ActionType,
                    Convert.ToString(departmentEntity.DepartmentHashId),
                    Convert.ToString(departmentEntity.TenantId),
                    departmentEntity.DepartmentName,
                    departmentEntity.AssignedUsers,
                    Convert.ToString(departmentEntity.LocationId),
                    Convert.ToString(departmentEntity.UserId),
                    Convert.ToString(departmentEntity.IsActive)
                };

                objDBExecution = DatabaseContext.ExecuteSqlData<DBExecutionEntity>(
                    "SP_Set_Department",
                    tableColumns,
                    tableParaValue
                ).FirstOrDefault();
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "DBExecutionEntity AddEditDepartment(DepartmentEntity departmentEntity)";
                objErrorLog.PageLocation = "InfrastructureLayer.CareProviderContext";
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                errLogService.ErrorHandle(objErrorLog);
            }
            return objDBExecution;
        }
        #endregion

        #region Location
        public List<LocationEntity> GetLocationList(DataPagingModel Details)
        {
            List<LocationEntity> data = new List<LocationEntity>();
            try
            {
                CommonFilterCriteria(Details);

                //Find values from data paging modal
                string[] tableColumns = {
                    "@ActionType",
                    "@LocationHashId",
                    "@PageNumber",
                    "@PageSize",
                    "@SearchText"
                };
                string[] tableParaValue = {
                    iActionType,
                    iLocationHashId,
                    Convert.ToString(Details.PageNumber),
                    Convert.ToString(Details.PageSize),
                    iSearchText
                };
                data = DatabaseContext.ExecuteSqlData<LocationEntity>(
                    "SP_Get_Location",
                    tableColumns,
                    tableParaValue
                ).ToList();
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "List<LocationEntity> GetLocationList(DataPagingModel Details)";
                objErrorLog.PageLocation = "InfrastructureLayer.CareProviderContext";
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                errLogService.ErrorHandle(objErrorLog);
            }

            return data;
        }

        public DBExecutionEntity AddEditLocation(LocationEntity locationEntity)
        {
            DBExecutionEntity objDBExecution = new DBExecutionEntity();
            try
            {
                string[] tableColumns = {
                    "@ActionType",
                    "@LocationHashId",
                    "@TenantId",
                    "@LocationName",
                    "@AssignedUsers",
                    "@LocationAddress",
                    "@ServiceTypeId",
                    "@UserId",
                    "@IsActive"
                };
                string[] tableParaValue = {
                    locationEntity.ActionType,
                    Convert.ToString(locationEntity.LocationHashId),
                    Convert.ToString(locationEntity.TenantId),
                    locationEntity.LocationName,
                    locationEntity.AssignedUsers,
                    locationEntity.LocationAddress,
                    Convert.ToString(locationEntity.ServiceTypeId),
                    Convert.ToString(locationEntity.UserId),
                    Convert.ToString(locationEntity.IsActive)
                };

                objDBExecution = DatabaseContext.ExecuteSqlData<DBExecutionEntity>(
                    "SP_Set_Location",
                    tableColumns,
                    tableParaValue
                ).FirstOrDefault();
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "DBExecutionEntity AddEditLocation(LocationEntity locationEntity)";
                objErrorLog.PageLocation = "InfrastructureLayer.CareProviderContext";
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                errLogService.ErrorHandle(objErrorLog);
            }
            return objDBExecution;
        }
        #endregion
    }
}
