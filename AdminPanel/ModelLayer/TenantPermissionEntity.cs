using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelLayer
{
    public class TenantPermissionEntity : TransactionEntity
    {
        #region Properties
        public Guid TenantPermissionHashId { get; set; } = Guid.Empty;
        public Int32 TenantId { get; set; } = 0;
        public string AccessTypes { get; set; } = string.Empty;
        public string ValidFrom { get; set; } = string.Empty;
        public string ValidTo { get; set; } = string.Empty;
        public Int16 IsSend { get; set; } = 0;

        public string TenantName { get; set; } = string.Empty;
        public string SendStatus { get; set; } = string.Empty;
        #endregion
    }
}
