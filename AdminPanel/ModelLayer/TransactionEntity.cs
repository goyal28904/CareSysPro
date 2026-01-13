using System;
using System.Collections.Generic;
using System.Text;

namespace ModelLayer
{
    public abstract class TransactionEntity
    {
        #region Properties
        public int RowNo { get; set; } = 0;
        public int TotalRecords { get; set; } = 0;

        public string ActionType { get; set; } = "";
        public int UserId { get; set; } = 0;
        public Int16 IsActive { get; set; } = 0;
        #endregion
    }

    public class DBExecutionEntity
    {
        #region Properties
        public string ID { get; set; } = string.Empty;
        public bool Status { get; set; } = false;
        public string ErrorMSG { get; set; } = string.Empty;
        public string SuccessMSG { get; set; } = string.Empty;

        public bool IsSuccess { get; set; } = false;
        public string Message { get; set; } = string.Empty;
        public object Data { get; set; }
        public string RespData { get; set; } = string.Empty;
        #endregion
    }
}
