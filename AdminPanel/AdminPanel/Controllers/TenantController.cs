using InterfaceLayer;
using Microsoft.AspNetCore.Mvc;
using ModelLayer;

namespace AdminPanel.Controllers
{
    public class TenantUserController : Controller
    {
        #region Member Declaration
        private readonly ITenantContext _tenantService;
        private readonly IMasterContext _masterService;
        private readonly IErrorLogContext _errLogService;
        #endregion

        #region Constructor
        public TenantUserController(ITenantContext tenantService,
            IMasterContext masterService, IErrorLogContext errLogService)
        {
            _tenantService = tenantService;
            _masterService = masterService;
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

        #region User
        public IActionResult UserList()
        {
            return View();
        }

        [HttpPost]
        public ActionResult GetTenantUserList(DataPagingModel Details)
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
                Details.SearchParameter.Add("TenantUserHashId", Guid.Empty.ToString());
                var result = _tenantService.GetTenantUserList(Details);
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
                return View("_TenantUserPartialList", result);
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "ActionResult GetTenantUserList(DataPagingModel Details)";
                objErrorLog.PageLocation = Request.Path;
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                _errLogService.ErrorHandle(objErrorLog);
                throw;
            }
        }

        [HttpGet]
        public JsonResult GetTenantUserDataById(string _TenantUserId)
        {
            DataPagingModel Details = new DataPagingModel();
            try
            {
                //Fetch records and show to the list
                Details.SearchParameter.Add("ActionType", "GetByID");
                Details.SearchParameter.Add("TenantUserHashId", _TenantUserId);
                var result = _tenantService.GetTenantUserList(Details).FirstOrDefault();
                return Json(result);
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "JsonResult GetTenantUserDataById(string _TenantUserId)";
                objErrorLog.PageLocation = Request.Path;
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                _errLogService.ErrorHandle(objErrorLog);
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddEditTenantUser(TenantUserEntity tenantUserEntity)
        {
            DBExecutionEntity executionEntity = new DBExecutionEntity();
            try
            {
                var dbResult = _tenantService.AddEditTenantUser(tenantUserEntity);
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
                objErrorLog.FunctionName = "Task<IActionResult> AddEditTenantUser(TenantUserEntity tenantUserEntity)";
                objErrorLog.PageLocation = Request.Path;
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                _errLogService.ErrorHandle(objErrorLog);
                throw;
            }
            return Json(executionEntity);
        }
        #endregion

        #region Role
        public IActionResult RoleList()
        {
            return View();
        }

        [HttpPost]
        public ActionResult GetTenantRoleList(DataPagingModel Details)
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
                Details.SearchParameter.Add("TenantRoleHashId", Guid.Empty.ToString());
                var result = _masterService.GetTenantRoleList(Details);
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
                return View("_TenantRolePartialList", result);
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "ActionResult GetTenantRoleList(DataPagingModel Details)";
                objErrorLog.PageLocation = Request.Path;
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                _errLogService.ErrorHandle(objErrorLog);
                throw;
            }
        }

        [HttpGet]
        public JsonResult GetTenantRoleDataById(string _TenantRoleId)
        {
            DataPagingModel Details = new DataPagingModel();
            try
            {
                //Fetch records and show to the list
                Details.SearchParameter.Add("ActionType", "GetByID");
                Details.SearchParameter.Add("TenantRoleHashId", _TenantRoleId);
                var result = _masterService.GetTenantRoleList(Details).FirstOrDefault();
                return Json(result);
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "JsonResult GetTenantRoleDataById(string _TenantRoleId)";
                objErrorLog.PageLocation = Request.Path;
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                _errLogService.ErrorHandle(objErrorLog);
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddEditTenantRole(TenantRoleEntity tenantRoleEntity)
        {
            DBExecutionEntity executionEntity = new DBExecutionEntity();
            try
            {
                var dbResult = _masterService.AddEditTenantRole(tenantRoleEntity);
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
                objErrorLog.FunctionName = "Task<IActionResult> AddEditTenantRole(TenantRoleEntity tenantRoleEntity)";
                objErrorLog.PageLocation = Request.Path;
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                _errLogService.ErrorHandle(objErrorLog);
                throw;
            }
            return Json(executionEntity);
        }
        #endregion

        #region Role Permission
        public IActionResult RolePermission()
        {
            return View();
        }

        [HttpPost]
        public ActionResult GetTenantUserPermissionList(DataPagingModel Details)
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
                Details.SearchParameter.Add("TenantRolePermissionHashId", Guid.Empty.ToString());
                var result = _tenantService.GetTenantUserPermissionList(Details);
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
                return View("_TenantUserPermissionPartialList", result);
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "ActionResult GetTenantUserPermissionList(DataPagingModel Details)";
                objErrorLog.PageLocation = Request.Path;
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                _errLogService.ErrorHandle(objErrorLog);
                throw;
            }
        }

        [HttpGet]
        public JsonResult GetTenantUserPermissionDataById(string _TenantRolePermissionHashId)
        {
            DataPagingModel Details = new DataPagingModel();
            try
            {
                //Fetch records and show to the list
                Details.SearchParameter.Add("ActionType", "GetByID");
                Details.SearchParameter.Add("TenantRolePermissionHashId", _TenantRolePermissionHashId);
                var result = _tenantService.GetTenantUserPermissionList(Details).FirstOrDefault();
                return Json(result);
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "JsonResult GetTenantUserPermissionDataById(string _TenantRolePermissionHashId)";
                objErrorLog.PageLocation = Request.Path;
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                _errLogService.ErrorHandle(objErrorLog);
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddEditTenantUserPermission(TenantUserPermissionEntity permissionEntity)
        {
            DBExecutionEntity executionEntity = new DBExecutionEntity();
            try
            {
                var dbResult = _tenantService.AddEditTenantUserPermission(permissionEntity);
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
                objErrorLog.FunctionName = "Task<IActionResult> AddEditTenantUserPermission(TenantUserPermissionEntity permissionEntity)";
                objErrorLog.PageLocation = Request.Path;
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                _errLogService.ErrorHandle(objErrorLog);
                throw;
            }
            return Json(executionEntity);
        }
        #endregion

        #region Team
        public IActionResult TeamList()
        {
            return View();
        }

        [HttpPost]
        public ActionResult GetDepartmentList(DataPagingModel Details)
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
                Details.SearchParameter.Add("DepartmentHashId", Guid.Empty.ToString());
                var result = _tenantService.GetDepartmentList(Details);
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
                return View("_DepartmentPartialList", result);
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "ActionResult GetDepartmentList(DataPagingModel Details)";
                objErrorLog.PageLocation = Request.Path;
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                _errLogService.ErrorHandle(objErrorLog);
                throw;
            }
        }

        [HttpGet]
        public JsonResult GetDepartmentDataById(string _DepartmentId)
        {
            DataPagingModel Details = new DataPagingModel();
            try
            {
                //Fetch records and show to the list
                Details.SearchParameter.Add("ActionType", "GetByID");
                Details.SearchParameter.Add("DepartmentHashId", _DepartmentId);
                var result = _tenantService.GetDepartmentList(Details).FirstOrDefault();
                return Json(result);
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "JsonResult GetDepartmentDataById(string _DepartmentId)";
                objErrorLog.PageLocation = Request.Path;
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                _errLogService.ErrorHandle(objErrorLog);
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddEditDepartment(DepartmentEntity departmentEntity)
        {
            DBExecutionEntity executionEntity = new DBExecutionEntity();
            try
            {
                var dbResult = _tenantService.AddEditDepartment(departmentEntity);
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
                objErrorLog.FunctionName = "Task<IActionResult> AddEditDepartment(DepartmentEntity departmentEntity)";
                objErrorLog.PageLocation = Request.Path;
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                _errLogService.ErrorHandle(objErrorLog);
                throw;
            }
            return Json(executionEntity);
        }
        #endregion

        #region Location
        public IActionResult LocationList()
        {
            return View();
        }

        [HttpPost]
        public ActionResult GetLocationList(DataPagingModel Details)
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
                Details.SearchParameter.Add("LocationHashId", Guid.Empty.ToString());
                var result = _tenantService.GetLocationList(Details);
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
                return View("_LocationPartialList", result);
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "ActionResult GetLocationList(DataPagingModel Details)";
                objErrorLog.PageLocation = Request.Path;
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                _errLogService.ErrorHandle(objErrorLog);
                throw;
            }
        }

        [HttpGet]
        public JsonResult GetLocationDataById(string _LocationId)
        {
            DataPagingModel Details = new DataPagingModel();
            try
            {
                //Fetch records and show to the list
                Details.SearchParameter.Add("ActionType", "GetByID");
                Details.SearchParameter.Add("LocationHashId", _LocationId);
                var result = _tenantService.GetLocationList(Details).FirstOrDefault();
                return Json(result);
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "JsonResult GetLocationDataById(string _LocationId)";
                objErrorLog.PageLocation = Request.Path;
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                _errLogService.ErrorHandle(objErrorLog);
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddEditLocation(LocationEntity locationEntity)
        {
            DBExecutionEntity executionEntity = new DBExecutionEntity();
            try
            {
                var dbResult = _tenantService.AddEditLocation(locationEntity);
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
                objErrorLog.FunctionName = "Task<IActionResult> AddEditLocation(LocationEntity locationEntity)";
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
