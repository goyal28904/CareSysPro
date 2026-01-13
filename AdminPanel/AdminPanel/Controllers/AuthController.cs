using AdminPanel.Models;
using InterfaceLayer;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using ModelLayer;
using System.Security.Claims;

namespace AdminPanel.Controllers
{
    public class AuthController : Controller
    {
        #region Member Declaration
        private readonly IAuthContext _authService;
        private readonly IErrorLogContext _errLogService;
        #endregion

        #region Constructor
        public AuthController(IAuthContext authService, IErrorLogContext errLogService)
        {
            _authService = authService;
            _errLogService = errLogService;
        }
        #endregion

        #region Platform Super Admin Login
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(AuthEntity authEntity)
        {
            try
            {                
                var logResult = _authService.CheckUserLogin(authEntity);
                if (logResult == null || logResult.Count == 0)
                {
                    return Json("Error");
                }
                else
                {
                    //HttpContext.Session.SetString("UserId", logResult[0].UserId.ToString());
                    UserEntity userEntity = new UserEntity();
                    userEntity.UserHashId = logResult[0].UserHashId;
                    userEntity.UserId = logResult[0].UserId;
                    userEntity.FullName = logResult[0].FullName;
                    Security.CurrentUser = userEntity;

                    //Create claims
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.NameIdentifier, logResult[0].UserId.ToString()),
                        new Claim(ClaimTypes.Name, logResult[0].Email ?? logResult[0].Email),
                        new Claim(ClaimTypes.Email, logResult[0].Email ?? ""),
                    };

                    var claimsIdentity = new ClaimsIdentity(
                        claims,
                        CookieAuthenticationDefaults.AuthenticationScheme
                    );
                    var authProperties = new AuthenticationProperties
                    {
                        IsPersistent = authEntity.RememberMe,
                        ExpiresUtc = authEntity.RememberMe
                        ? DateTimeOffset.UtcNow.AddDays(7)   // Remember Me
                        : DateTimeOffset.UtcNow.AddHours(8)  // Session login
                    };

                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(claimsIdentity),
                        authProperties
                    );

                    return Json(userEntity);
                }
            }
            catch (Exception ex)
            {
                ErrorLogEntity objErrorLog = new ErrorLogEntity();
                objErrorLog.FunctionName = "IActionResult Login(AuthEntity authEntity)";
                objErrorLog.PageLocation = Request.Path;
                objErrorLog.ExceptionMessage = ex.Message;
                objErrorLog.StackTrace = ex.StackTrace;
                _errLogService.ErrorHandle(objErrorLog);
                throw;
            }
        }
        #endregion

        #region Tenant Login
        public IActionResult TenantLogin()
        {
            return View();
        }
        #endregion

        #region Registered Manager(CQC) Login
        public IActionResult CQCLogin()
        {
            return View();
        }
        #endregion

        #region HR Login
        public IActionResult HRLogin()
        {
            return View();
        }
        #endregion

        #region Finance Login
        public IActionResult FinanceLogin()
        {
            return View();
        }
        #endregion
    }
}
