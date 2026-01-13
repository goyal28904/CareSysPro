using InfrastructrureLayer;
using InterfaceLayer;
using ModelLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace InfrastructureLayer
{
    public class UserContext : IUserContext
    {
        #region Member Declaration        
        private IErrorLogContext errLogService;
        string iSearchText = string.Empty, iActionType = string.Empty, iUserHashId = "";
        #endregion

        #region Constructor
        public UserContext(IErrorLogContext objErrorLog)
        {
            errLogService = objErrorLog;
        }
        #endregion

        #region Common Filter      
        string GetValueOrDefault(Dictionary<string, string> parameters, string key, string defaultValue = "")
        {
            if (parameters.TryGetValue(key, out string value))
            {
                return string.IsNullOrEmpty(value) ? defaultValue : value;
            }
            return defaultValue;
        }

        public void CommonFilterCriteria(DataPagingModel Details)
        {
            iSearchText = GetValueOrDefault(Details.SearchParameter, "SearchText");
            iActionType = GetValueOrDefault(Details.SearchParameter, "ActionType");
            iUserHashId = GetValueOrDefault(Details.SearchParameter, "UserHashId");
        }
        #endregion

        #region User
        public List<UserEntity> GetUserList(DataPagingModel Details)
        {
            List<UserEntity> data = new List<UserEntity>();
            try
            {
                CommonFilterCriteria(Details);

                //Find values from data paging modal
                string[] tableColumns = {
                    "@ActionType",
                    "@UserHashId",
                    "@PageNumber",
                    "@PageSize",
                    "@SearchText"
                };
                string[] tableParaValue = {
                    iActionType,
                    iUserHashId,
                    Convert.ToString(Details.PageNumber),
                    Convert.ToString(Details.PageSize),
                    iSearchText
                };
                data = DatabaseContext.ExecuteSqlData<UserEntity>(
                    "SP_Get_User",
                    tableColumns,
                    tableParaValue
                ).ToList();
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "List<UserEntity> GetUserList(DataPagingModel Details)";
                objErrorLog.PageLocation = "InfrastructureLayer.UserContext";
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                errLogService.ErrorHandle(objErrorLog);
            }

            return data;
        }

        public DBExecutionEntity AddEditUser(UserEntity userEntity)
        {
            DBExecutionEntity objDBExecution = new DBExecutionEntity();
            try
            {
                string[] tableColumns = {
                    "@ActionType",
                    "@UserHashId",
                    "@FirstName",
                    "@LastName",
                    "@Email",
                    "@Mobile",
                    "@PasswordHash",
                    "@DesiredPassword",
                    "@ProfileImage",
                    "@UserId",
                    "@IsActive"
                };
                string[] tableParaValue = {
                    userEntity.ActionType,
                    Convert.ToString(userEntity.UserHashId),
                    userEntity.FirstName,
                    userEntity.LastName,
                    userEntity.Email,                    
                    userEntity.Mobile,                    
                    userEntity.PasswordHash,
                    userEntity.DesiredPassword,
                    userEntity.ProfileImage,
                    Convert.ToString(userEntity.UserId),
                    Convert.ToString(userEntity.IsActive)
                };

                objDBExecution = DatabaseContext.ExecuteSqlData<DBExecutionEntity>(
                    "SP_Set_User",
                    tableColumns,
                    tableParaValue
                ).FirstOrDefault();
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "DBExecutionEntity AddEditUser(UserEntity userEntity)";
                objErrorLog.PageLocation = "InfrastructureLayer.UserContext";
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                errLogService.ErrorHandle(objErrorLog);
            }
            return objDBExecution;
        }
        #endregion
    }
}
