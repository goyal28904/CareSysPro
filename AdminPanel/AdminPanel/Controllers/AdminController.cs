using InterfaceLayer;
using Microsoft.AspNetCore.Mvc;
using ModelLayer;

namespace AdminPanel.Controllers
{
    public class AdminController : Controller
    {
        #region Member Declaration
        private readonly IAdminContext _adminService;
        private readonly IErrorLogContext _errLogService;
        #endregion

        #region Constructor
        public AdminController(IAdminContext adminService, IErrorLogContext errLogService)
        {
            _adminService = adminService;
            _errLogService = errLogService;
        }
        #endregion

        #region Common Filter Criteria
        public DataPagingModel CommonFilterCriteria(DataPagingModel details, string SearchParameterSTR)
        {
            try
            {
                if (SearchParameterSTR != null)
                {
                    var parameters = SearchParameterSTR.Trim('{', '}').Split(',');
                    details.SearchParameter = new Dictionary<string, string>();

                    foreach (string parameter in parameters)
                    {
                        var keyValue = parameter.Split(':');
                        if (keyValue.Length > 1)
                        {
                            string key = keyValue[0].Trim();
                            string value = keyValue[1];

                            if (!string.IsNullOrEmpty(value) && value != "0")
                            {
                                switch (key)
                                {
                                    case "SearchText":
                                        details.SearchParameter.Add("SearchText", value);
                                        break;
                                    case "SortLength":
                                        details.SearchParameter.Add("SortLength", value);
                                        break;
                                }
                            }
                        }
                    }
                }
                return details;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        #endregion

        #region Tenant
        public IActionResult Tenant()
        {
            return View();
        }

        [HttpPost]
        public ActionResult GetTenantList(DataPagingModel Details)
        {
            string strPageSize = string.Empty;
            try
            {
                //Get filter criteria
                CommonFilterCriteria(Details, Details.SearchParameterSTR);

                //Set value for page size from PageSize filter
                strPageSize = Details.SearchParameter.Where(x => x.Key == "SortLength").Select(x => x.Value).FirstOrDefault();
                Details.PageSize = Convert.ToInt32(strPageSize);

                Details.SearchParameter.Add("ActionType", "GetAllData");
                Details.SearchParameter.Add("TenantHashId", Guid.Empty.ToString());
                var result = _adminService.GetTenantList(Details);
                if (result != null && result.Count > 0)
                {
                    ViewBag.totalRecords = result[0].TotalRecords;
                    Details.TotalRecords = result[0].TotalRecords;
                    Details.PageSize = Details.PageSize == 0 ? result[0].TotalRecords : Details.PageSize;
                }
                else
                {
                    ViewBag.totalRecords = 0;
                    Details.TotalRecords = 0;
                    Details.PageSize = 0;
                }

                ViewBag.DataPagingModel = Details;
                ViewBag.StartIndex = ((Details.PageNumber - 1) * Details.PageSize) + 1;
                return View("_TenantPartialList", result);
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "ActionResult GetTenantList(DataPagingModel Details)";
                objErrorLog.PageLocation = Request.Path;
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                _errLogService.ErrorHandle(objErrorLog);
                throw;
            }
        }

        [HttpGet]
        public JsonResult GetTenantDataById(string _TenantId)
        {
            DataPagingModel Details = new DataPagingModel();
            try
            {
                //Fetch records and show to the list
                Details.SearchParameter.Add("ActionType", "GetByID");
                Details.SearchParameter.Add("TenantHashId", _TenantId);
                var result = _adminService.GetTenantList(Details).FirstOrDefault();
                return Json(result);
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "JsonResult GetTenantDataById(string _TenantId)";
                objErrorLog.PageLocation = Request.Path;
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                _errLogService.ErrorHandle(objErrorLog);
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddEditTenant(TenantEntity tenantEntity)
        {
            DBExecutionEntity executionEntity = new DBExecutionEntity();
            try
            {                
                var dbResult = _adminService.AddEditTenant(tenantEntity);
                if (dbResult != null && dbResult.Status)
                {
                    executionEntity.IsSuccess = true;
                    executionEntity.Status = dbResult.Status;
                    executionEntity.Message = dbResult.SuccessMSG;
                }
                else
                {
                    executionEntity.IsSuccess = true;
                    executionEntity.Status = dbResult.Status;
                    executionEntity.Message = dbResult.ErrorMSG;
                }
            }
            catch (Exception ex)
            {
                executionEntity.IsSuccess = false;
                executionEntity.Message = ex.Message;

                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "Task<IActionResult> AddEditTenant(TenantEntity tenantEntity)";
                objErrorLog.PageLocation = Request.Path;
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                _errLogService.ErrorHandle(objErrorLog);
                throw;
            }
            return Json(executionEntity);
        }
        #endregion

        #region Module
        public IActionResult Module()
        {
            return View();
        }

        [HttpPost]
        public ActionResult GetModuleList(DataPagingModel Details)
        {
            string strPageSize = string.Empty;
            try
            {
                //Get filter criteria
                CommonFilterCriteria(Details, Details.SearchParameterSTR);

                //Set value for page size from PageSize filter
                strPageSize = Details.SearchParameter.Where(x => x.Key == "SortLength").Select(x => x.Value).FirstOrDefault();
                Details.PageSize = Convert.ToInt32(strPageSize);

                Details.SearchParameter.Add("ActionType", "GetAllData");
                Details.SearchParameter.Add("ModuleHashId", Guid.Empty.ToString());
                var result = _adminService.GetModuleList(Details);
                if (result != null && result.Count > 0)
                {
                    ViewBag.totalRecords = result[0].TotalRecords;
                    Details.TotalRecords = result[0].TotalRecords;
                    Details.PageSize = Details.PageSize == 0 ? result[0].TotalRecords : Details.PageSize;
                }
                else
                {
                    ViewBag.totalRecords = 0;
                    Details.TotalRecords = 0;
                    Details.PageSize = 0;
                }

                ViewBag.DataPagingModel = Details;
                ViewBag.StartIndex = ((Details.PageNumber - 1) * Details.PageSize) + 1;
                return View("_ModulePartialList", result);
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "ActionResult GetModuleList(DataPagingModel Details)";
                objErrorLog.PageLocation = Request.Path;
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                _errLogService.ErrorHandle(objErrorLog);
                throw;
            }
        }

        [HttpGet]
        public JsonResult GetModuleDataById(string _ModuleId)
        {
            DataPagingModel Details = new DataPagingModel();
            try
            {
                //Fetch records and show to the list
                Details.SearchParameter.Add("ActionType", "GetByID");
                Details.SearchParameter.Add("ModuleHashId", _ModuleId);
                var result = _adminService.GetModuleList(Details).FirstOrDefault();
                return Json(result);
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "JsonResult GetModuleDataById(string _ModuleId)";
                objErrorLog.PageLocation = Request.Path;
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                _errLogService.ErrorHandle(objErrorLog);
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddEditModule(ModuleEntity moduleEntity)
        {
            DBExecutionEntity executionEntity = new DBExecutionEntity();
            try
            {
                var dbResult = _adminService.AddEditModule(moduleEntity);
                if (dbResult != null && dbResult.Status)
                {
                    executionEntity.IsSuccess = true;
                    executionEntity.Status = dbResult.Status;
                    executionEntity.Message = dbResult.SuccessMSG;
                }
                else
                {
                    executionEntity.IsSuccess = true;
                    executionEntity.Status = dbResult.Status;
                    executionEntity.Message = dbResult.ErrorMSG;
                }
            }
            catch (Exception ex)
            {
                executionEntity.IsSuccess = false;
                executionEntity.Message = ex.Message;

                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "Task<IActionResult> AddEditModule(ModuleEntity moduleEntity)";
                objErrorLog.PageLocation = Request.Path;
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                _errLogService.ErrorHandle(objErrorLog);
                throw;
            }
            return Json(executionEntity);
        }
        #endregion

        #region Subscription
        public IActionResult Subscription()
        {
            return View();
        }

        [HttpPost]
        public ActionResult GetSubscriptionList(DataPagingModel Details)
        {
            string strPageSize = string.Empty;
            try
            {
                //Get filter criteria
                CommonFilterCriteria(Details, Details.SearchParameterSTR);

                //Set value for page size from PageSize filter
                strPageSize = Details.SearchParameter.Where(x => x.Key == "SortLength").Select(x => x.Value).FirstOrDefault();
                Details.PageSize = Convert.ToInt32(strPageSize);

                Details.SearchParameter.Add("ActionType", "GetAllData");
                Details.SearchParameter.Add("SubscriptionHashId", Guid.Empty.ToString());
                var result = _adminService.GetSubscriptionList(Details);
                if (result != null && result.Count > 0)
                {
                    ViewBag.totalRecords = result[0].TotalRecords;
                    Details.TotalRecords = result[0].TotalRecords;
                    Details.PageSize = Details.PageSize == 0 ? result[0].TotalRecords : Details.PageSize;
                }
                else
                {
                    ViewBag.totalRecords = 0;
                    Details.TotalRecords = 0;
                    Details.PageSize = 0;
                }

                ViewBag.DataPagingModel = Details;
                ViewBag.StartIndex = ((Details.PageNumber - 1) * Details.PageSize) + 1;
                return View("_SubscriptionPartialList", result);
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "ActionResult GetSubscriptionList(DataPagingModel Details)";
                objErrorLog.PageLocation = Request.Path;
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                _errLogService.ErrorHandle(objErrorLog);
                throw;
            }
        }

        [HttpGet]
        public JsonResult GetSubscriptionDataById(string _SubscriptionId)
        {
            DataPagingModel Details = new DataPagingModel();
            try
            {
                //Fetch records and show to the list
                Details.SearchParameter.Add("ActionType", "GetByID");
                Details.SearchParameter.Add("SubscriptionHashId", _SubscriptionId);
                var result = _adminService.GetSubscriptionList(Details).FirstOrDefault();
                return Json(result);
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "JsonResult GetSubscriptionDataById(string _SubscriptionId)";
                objErrorLog.PageLocation = Request.Path;
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                _errLogService.ErrorHandle(objErrorLog);
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddEditSubscription(SubscriptionEntity subscriptionEntity)
        {
            DBExecutionEntity executionEntity = new DBExecutionEntity();
            try
            {
                var dbResult = _adminService.AddEditSubscription(subscriptionEntity);
                if (dbResult != null && dbResult.Status)
                {
                    executionEntity.IsSuccess = true;
                    executionEntity.Status = dbResult.Status;
                    executionEntity.Message = dbResult.SuccessMSG;
                }
                else
                {
                    executionEntity.IsSuccess = true;
                    executionEntity.Status = dbResult.Status;
                    executionEntity.Message = dbResult.ErrorMSG;
                }
            }
            catch (Exception ex)
            {
                executionEntity.IsSuccess = false;
                executionEntity.Message = ex.Message;

                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "Task<IActionResult> AddEditSubscription(SubscriptionEntity SubscriptionEntity)";
                objErrorLog.PageLocation = Request.Path;
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                _errLogService.ErrorHandle(objErrorLog);
                throw;
            }
            return Json(executionEntity);
        }
        #endregion

        #region Notification
        public IActionResult Notification()
        {
            return View();
        }

        [HttpPost]
        public ActionResult GetNotificationList(DataPagingModel Details)
        {
            string strPageSize = string.Empty;
            try
            {
                //Get filter criteria
                CommonFilterCriteria(Details, Details.SearchParameterSTR);

                //Set value for page size from PageSize filter
                strPageSize = Details.SearchParameter.Where(x => x.Key == "SortLength").Select(x => x.Value).FirstOrDefault();
                Details.PageSize = Convert.ToInt32(strPageSize);

                Details.SearchParameter.Add("ActionType", "GetAllData");
                Details.SearchParameter.Add("NotificationHashId", Guid.Empty.ToString());
                var result = _adminService.GetNotificationList(Details);
                if (result != null && result.Count > 0)
                {
                    ViewBag.totalRecords = result[0].TotalRecords;
                    Details.TotalRecords = result[0].TotalRecords;
                    Details.PageSize = Details.PageSize == 0 ? result[0].TotalRecords : Details.PageSize;
                }
                else
                {
                    ViewBag.totalRecords = 0;
                    Details.TotalRecords = 0;
                    Details.PageSize = 0;
                }

                ViewBag.DataPagingModel = Details;
                ViewBag.StartIndex = ((Details.PageNumber - 1) * Details.PageSize) + 1;
                return View("_NotificationPartialList", result);
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "ActionResult GetNotificationList(DataPagingModel Details)";
                objErrorLog.PageLocation = Request.Path;
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                _errLogService.ErrorHandle(objErrorLog);
                throw;
            }
        }

        [HttpGet]
        public JsonResult GetNotificationDataById(string _NotificationId)
        {
            DataPagingModel Details = new DataPagingModel();
            try
            {
                //Fetch records and show to the list
                Details.SearchParameter.Add("ActionType", "GetByID");
                Details.SearchParameter.Add("NotificationHashId", _NotificationId);
                var result = _adminService.GetNotificationList(Details).FirstOrDefault();
                return Json(result);
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "JsonResult GetNotificationDataById(string _NotificationId)";
                objErrorLog.PageLocation = Request.Path;
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                _errLogService.ErrorHandle(objErrorLog);
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddEditNotification(NotificationEntity notificationEntity)
        {
            DBExecutionEntity executionEntity = new DBExecutionEntity();
            try
            {
                var dbResult = _adminService.AddEditNotification(notificationEntity);
                if (dbResult != null && dbResult.Status)
                {
                    executionEntity.IsSuccess = true;
                    executionEntity.Status = dbResult.Status;
                    executionEntity.Message = dbResult.SuccessMSG;
                }
                else
                {
                    executionEntity.IsSuccess = true;
                    executionEntity.Status = dbResult.Status;
                    executionEntity.Message = dbResult.ErrorMSG;
                }
            }
            catch (Exception ex)
            {
                executionEntity.IsSuccess = false;
                executionEntity.Message = ex.Message;

                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "Task<IActionResult> AddEditNotification(NotificationEntity notificationEntity)";
                objErrorLog.PageLocation = Request.Path;
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                _errLogService.ErrorHandle(objErrorLog);
                throw;
            }
            return Json(executionEntity);
        }
        #endregion

        #region Permission
        public IActionResult Permission()
        {
            return View();
        }

        [HttpPost]
        public ActionResult GetTenantPermissionList(DataPagingModel Details)
        {
            string strPageSize = string.Empty;
            try
            {
                //Get filter criteria
                CommonFilterCriteria(Details, Details.SearchParameterSTR);

                //Set value for page size from PageSize filter
                strPageSize = Details.SearchParameter.Where(x => x.Key == "SortLength").Select(x => x.Value).FirstOrDefault();
                Details.PageSize = Convert.ToInt32(strPageSize);

                Details.SearchParameter.Add("ActionType", "GetAllData");
                Details.SearchParameter.Add("TenantPermissionHashId", Guid.Empty.ToString());
                var result = _adminService.GetTenantPermissionList(Details);
                if (result != null && result.Count > 0)
                {
                    ViewBag.totalRecords = result[0].TotalRecords;
                    Details.TotalRecords = result[0].TotalRecords;
                    Details.PageSize = Details.PageSize == 0 ? result[0].TotalRecords : Details.PageSize;
                }
                else
                {
                    ViewBag.totalRecords = 0;
                    Details.TotalRecords = 0;
                    Details.PageSize = 0;
                }

                ViewBag.DataPagingModel = Details;
                ViewBag.StartIndex = ((Details.PageNumber - 1) * Details.PageSize) + 1;
                return View("_TenantPermissionPartialList", result);
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "ActionResult GetTenantPermissionList(DataPagingModel Details)";
                objErrorLog.PageLocation = Request.Path;
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                _errLogService.ErrorHandle(objErrorLog);
                throw;
            }
        }

        [HttpGet]
        public JsonResult GetTenantPermissionDataById(string _PermissionId)
        {
            DataPagingModel Details = new DataPagingModel();
            try
            {
                //Fetch records and show to the list
                Details.SearchParameter.Add("ActionType", "GetByID");
                Details.SearchParameter.Add("TenantPermissionHashId", _PermissionId);
                var result = _adminService.GetTenantPermissionList(Details).FirstOrDefault();
                return Json(result);
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "JsonResult GetTenantPermissionDataById(string _PermissionId)";
                objErrorLog.PageLocation = Request.Path;
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                _errLogService.ErrorHandle(objErrorLog);
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddEditTenantPermission(TenantPermissionEntity permissionEntity)
        {
            DBExecutionEntity executionEntity = new DBExecutionEntity();
            try
            {
                var dbResult = _adminService.AddEditTenantPermission(permissionEntity);
                if (dbResult != null && dbResult.Status)
                {
                    executionEntity.IsSuccess = true;
                    executionEntity.Status = dbResult.Status;
                    executionEntity.Message = dbResult.SuccessMSG;
                }
                else
                {
                    executionEntity.IsSuccess = true;
                    executionEntity.Status = dbResult.Status;
                    executionEntity.Message = dbResult.ErrorMSG;
                }
            }
            catch (Exception ex)
            {
                executionEntity.IsSuccess = false;
                executionEntity.Message = ex.Message;

                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "Task<IActionResult> AddEditTenantPermission(TenantPermissionEntity permissionEntity)";
                objErrorLog.PageLocation = Request.Path;
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                _errLogService.ErrorHandle(objErrorLog);
                throw;
            }
            return Json(executionEntity);
        }
        #endregion
    }
}
