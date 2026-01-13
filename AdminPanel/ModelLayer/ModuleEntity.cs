using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelLayer
{
    public class ModuleEntity : TransactionEntity
    {
        #region Properties
        public Guid ModuleHashId { get; set; } = Guid.Empty;
        public Int32 ModuleId { get; set; } = 0;
        public string ModuleName { get; set; } = string.Empty;
        public decimal ModulePrice { get; set; } = 0;
        public Int16 IsBillable { get; set; } = 0;

        public string CreateDate { get; set; } = string.Empty;
        public string CreateBy { get; set; } = string.Empty;
        #endregion
    }
}
