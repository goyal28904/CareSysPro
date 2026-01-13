using InterfaceLayer;
using ModelLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace InfrastructrureLayer
{
    public class ErrorLogContext : IErrorLogContext
    {
        #region Member Declaration       
        ErrorLogEntity objErrorLog = new ErrorLogEntity();
        #endregion

        #region ErrorHandle       
        public DBExecutionEntity ErrorHandle(ErrorLogEntity errorLogEntity)
        {
            DBExecutionEntity objDBExecution = new DBExecutionEntity();
            try
            {
                string[] tableColumns = {
                    "@FunctionName",
                    "@PageLocation",
                    "@ExceptionMessage",
                    "@StackTrace",
                    "@UserId"
                };
                string[] tableParaValue = {
                    errorLogEntity.FunctionName,
                    errorLogEntity.PageLocation,
                    errorLogEntity.ExceptionMessage,
                    errorLogEntity.StackTrace,
                    Convert.ToString(errorLogEntity.UserId)
                };

                objDBExecution = DatabaseContext.ExecuteSqlData<DBExecutionEntity>(
                    "SP_Set_ErrorLog",
                    tableColumns,
                    tableParaValue
                ).FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            return objDBExecution;
        }
        #endregion
    }
}
