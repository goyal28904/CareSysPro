using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelLayer
{
    public class TenantUserPermissionEntity : TransactionEntity
    {
        #region Properties
        public Guid TenantRolePermissionHashId { get; set; } = Guid.Empty;
        public Int32 TenantId { get; set; } = 0;
        public Int32 TenantRoleId { get; set; } = 0;
        public Int32 ModuleId { get; set; } = 0;
        public string AccessTypes { get; set; } = string.Empty;

        public string TenantName { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public string ModuleName { get; set; } = string.Empty;
        #endregion
    }
}
