using System;
using System.Web.Security;

namespace Myproj
{
    public class EntirePage : System.Web.UI.Page
    {
        protected virtual string[] AllowedRoles
        {
            get
            {
                return null;
            }
        }

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

            // Login page / public pages ko EntirePage inherit nahi karna chahiye.
            // Protected page ke liye session check.
            if (Session["User"] == null)
            {
                RedirectToLogin();
                return;
            }

            string[] roles = AllowedRoles;

            if (roles != null && roles.Length > 0)
            {
                string currentRole =
                    Convert.ToString(Session["Role"]);

                bool allowed = false;

                foreach (string role in roles)
                {
                    if (string.Equals(
                        role,
                        currentRole,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        allowed = true;
                        break;
                    }
                }

                if (!allowed)
                {
                    Response.Redirect(
                        "~/AccessDenied.aspx",
                        false);

                    Context.ApplicationInstance
                        .CompleteRequest();

                    return;
                }
            }
        }

        private void RedirectToLogin()
        {
            FormsAuthentication.SignOut();

            Session.Clear();

            Response.Redirect(
                "~/Login.aspx",
                false);

            Context.ApplicationInstance
                .CompleteRequest();
        }
    }
}