using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ModelLayer
{
    public class TenantUserEntity : TransactionEntity
    {
        #region Properties
        public Guid TenantUserHashId { get; set; } = Guid.Empty;
        public Int32 TenantId { get; set; } = 0;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Mobile { get; set; } = string.Empty;
        public Int32 TenantRoleId { get; set; } = 0;
        public Int32 DepartmentId { get; set; } = 0;
        public string ChooseLocations { get; set; } = string.Empty;
        public Int16 IsDefaultDashboard { get; set; } = 0;
        public string PasswordType { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string DesiredPassword { get; set; } = string.Empty;

        public string TenantName { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        #endregion
    }
}
