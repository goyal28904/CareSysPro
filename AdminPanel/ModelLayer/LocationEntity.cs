using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelLayer
{
    public class LocationEntity : TransactionEntity
    {
        #region Properties
        public Guid LocationHashId { get; set; } = Guid.Empty;
        public Int32 TenantId { get; set; } = 0;
        public string LocationName { get; set; } = string.Empty;
        public string AssignedUsers { get; set; } = string.Empty;
        public string LocationAddress { get; set; } = string.Empty;
        public Int32 ServiceTypeId { get; set; } = 0;

        public string TenantName { get; set; } = string.Empty;
        public string ServiceType { get; set; } = string.Empty;
        #endregion
    }
}
