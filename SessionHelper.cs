using System.Web;
using System.Web.UI;

namespace Myproj
{
    public static class SessionHelper
    {
        public static bool IsLoggedIn()
        {
            return HttpContext.Current.Session["User"] != null;
        }

        public static void RequireLogin(Page page)
        {
            if (!IsLoggedIn())
            {
                page.Response.Redirect("~/Login.aspx");
            }
        }

        public static string User
        {
            get
            {
                return HttpContext.Current.Session["User"]?.ToString();
            }
        }

        public static string Role
        {
            get
            {
                return HttpContext.Current.Session["Role"]?.ToString();
            }
        }
    }
}