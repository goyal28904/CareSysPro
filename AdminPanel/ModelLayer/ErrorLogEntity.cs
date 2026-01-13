using System;
using System.Collections.Generic;
using System.Text;

namespace ModelLayer
{
    public class ErrorLogEntity : TransactionEntity
    {
        #region Properties
        public string FunctionName { get; set; } = string.Empty;
        public string PageLocation { get; set; } = string.Empty;
        public string ExceptionMessage { get; set; } = string.Empty;
        public string StackTrace { get; set; } = string.Empty;
        #endregion
    }
}
