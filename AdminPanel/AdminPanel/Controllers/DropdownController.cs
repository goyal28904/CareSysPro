using InterfaceLayer;
using Microsoft.AspNetCore.Mvc;
using ModelLayer;

namespace AdminPanel.Controllers
{
    public class DropdownController : Controller
    {
        #region Member Declaration
        private readonly IDropdownContext dropdownService;
        private readonly IErrorLogContext errLogService;
        #endregion

        #region Constructor
        public DropdownController(IDropdownContext _dropdownService, IErrorLogContext _errLogService)
        {
            dropdownService = _dropdownService;
            errLogService = _errLogService;
        }
        #endregion

        #region GetDropdownList
        public JsonResult GetDropdownList(string ActionType, string RecordId)
        {
            try
            {
                var itemList = dropdownService.GetDropDownList(ActionType, RecordId);
                return Json(itemList);
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "JsonResult GetDropdownList(string ActionType, RecordId)";
                objErrorLog.PageLocation = Request.Path;
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                errLogService.ErrorHandle(objErrorLog);
                throw;
            }
        }
        #endregion
    }
}
