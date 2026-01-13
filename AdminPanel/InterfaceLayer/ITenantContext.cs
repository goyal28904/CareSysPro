using ModelLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceLayer
{
    public interface ITenantContext
    {
        #region Tenant Users
        List<TenantUserEntity> GetTenantUserList(DataPagingModel Details);
        DBExecutionEntity AddEditTenantUser(TenantUserEntity tenantUserEntity);
        #endregion

        #region TenantUserPermission
        List<TenantUserPermissionEntity> GetTenantUserPermissionList(DataPagingModel Details);
        DBExecutionEntity AddEditTenantUserPermission(TenantUserPermissionEntity tenantUserPermissionEntity);
        #endregion

        #region Department
        List<DepartmentEntity> GetDepartmentList(DataPagingModel Details);
        DBExecutionEntity AddEditDepartment(DepartmentEntity departmentEntity);
        #endregion

        #region Location
        List<LocationEntity> GetLocationList(DataPagingModel Details);
        DBExecutionEntity AddEditLocation(LocationEntity locationEntity);
        #endregion
    }
}
