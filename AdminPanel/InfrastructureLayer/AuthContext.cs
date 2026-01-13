using InfrastructrureLayer;
using InterfaceLayer;
using ModelLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfrastructureLayer
{
    public class AuthContext : IAuthContext
    {
        #region Member Declaration        
        private IErrorLogContext errLogService;
        #endregion

        #region Constructor
        public AuthContext(IErrorLogContext objErrorLog)
        {
            errLogService = objErrorLog;
        }
        #endregion

        #region User Authentication
        public List<UserEntity> CheckUserLogin(AuthEntity authEntity)
        {
            List<UserEntity> data = new List<UserEntity>();
            try
            {
                string[] tableColumns = {
                    "@UserName",
                    "@Password",
                    "@ActionType"
                };
                string[] tableParaValue = {
                    authEntity.UserName,
                    authEntity.Password,
                    authEntity.ActionType
                };
                data = DatabaseContext.ExecuteSqlData<UserEntity>(
                    "SP_Check_User_Credential",
                    tableColumns,
                    tableParaValue
                ).ToList();
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "List<UserEntity> CheckUserLogin(AuthEntity authEntity)";
                objErrorLog.PageLocation = "InfrastructureLayer.AuthContext";
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                errLogService.ErrorHandle(objErrorLog);
            }

            return data;
        }
        #endregion
    }
}
