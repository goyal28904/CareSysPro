using InterfaceLayer;
using ModelLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace InfrastructrureLayer
{
    public class DropdownContext : IDropdownContext
    {
        #region Member Declaration        
        private IErrorLogContext errLogService;
        #endregion

        #region Constructor
        public DropdownContext(IErrorLogContext objErrorLog)
        {
            errLogService = objErrorLog;
        }
        #endregion

        #region GetDropDownList
        public List<DropdownEntity> GetDropDownList(string ActionType,string RecordId)
        {
            List<DropdownEntity> selectListItems = new List<DropdownEntity>();
            try
            {
                string[] tableColumns = {
                    "@ActionType",
                    "@RecordId"
                };
                string[] tableParaValue = {
                    ActionType,
                    RecordId
                };
                selectListItems = DatabaseContext.ExecuteSqlData<DropdownEntity>(
                    "SP_Get_Fill_Dropdownlist",
                    tableColumns,
                    tableParaValue
                ).ToList();
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "List<DropdownEntity> GetDropDownList(string ActionType)";
                objErrorLog.PageLocation = "InfrastructureLayer.DropdownContext";
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                errLogService.ErrorHandle(objErrorLog);
            }
            selectListItems.Insert(0, new DropdownEntity { Text = "--Select--", Value = "0" });
            return selectListItems;
        }
        #endregion
    }
}
