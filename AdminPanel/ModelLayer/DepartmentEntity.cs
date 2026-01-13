using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelLayer
{
    public class DepartmentEntity : TransactionEntity
    {
        #region Properties
        public Guid DepartmentHashId { get; set; } = Guid.Empty;
        public Int32 DepartmentId { get; set; } = 0;
        public Int32 TenantId { get; set; } = 0;
        public string DepartmentName { get; set; } = string.Empty;
        public string AssignedUsers { get; set; } = string.Empty;
        public Int32 LocationId { get; set; } = 0;

        public string TenantName {  get; set; } = string.Empty;
        public string LocationName { get; set; }= string.Empty;
        #endregion
    }
}
