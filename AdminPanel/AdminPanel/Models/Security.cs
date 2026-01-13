using ModelLayer;
using Newtonsoft.Json;

namespace AdminPanel.Models
{
    public static class Security
    {
        public static UserEntity CurrentUser
        {
            get
            {
                return StaticHttpContextAccessor.Helpers.HttpSessionHelper.Get<UserEntity>(StaticHttpContextAccessor.Helpers.AppContext.Current.Session, "UserDetails");
            }
            set
            {
                StaticHttpContextAccessor.Helpers.HttpSessionHelper.Set<UserEntity>(StaticHttpContextAccessor.Helpers.AppContext.Current.Session, "UserDetails", value);
            }
        }
    }

    #region Page BreadCrumb
    public class Breadcrumb_OnPage
    {
        public string Page_Breadcrumb(string title, string subtitle)
        {
            var breadcrumData = new System.Text.StringBuilder();

            breadcrumData.Append("<ol class=\"breadcrumb m-0\">");
            breadcrumData.Append("<li class=\"breadcrumb-item\"><a href=\"/Dashboard\">Home</a></li>");
            if (!string.IsNullOrEmpty(title))
            {
                breadcrumData.Append("<li class=\"breadcrumb-item\">" + title + "</li>");
            }
            if (!string.IsNullOrEmpty(subtitle))
            {
                breadcrumData.Append("<li class=\"breadcrumb-item active\">" + subtitle + "</li>");
            }
            breadcrumData.Append("</ol>");
            return breadcrumData.ToString();
        }
    }
    #endregion
}

namespace StaticHttpContextAccessor.Helpers
{
    public static class AppContext
    {
        private static IHttpContextAccessor _httpContextAccessor;

        public static void Configure(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public static HttpContext Current => _httpContextAccessor.HttpContext;
    }

    public static class HttpSessionHelper
    {
        public static void Set<T>(this ISession session, string key, T value)
        {
            CookieOptions option = new CookieOptions { Expires = DateTime.Now.AddMinutes(20) };
            session.SetString(key, JsonConvert.SerializeObject(value));
        }

        public static T Get<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default(T) : JsonConvert.DeserializeObject<T>(value);
        }
    }
}