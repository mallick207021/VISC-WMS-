using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.Security;

namespace Myproj
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ClearLoginMessage();

                if (User.Identity.IsAuthenticated &&
                    Session["User"] != null)
                {
                    Response.Redirect(
                        "Dashboard2.aspx",
                        false);

                    Context.ApplicationInstance
                        .CompleteRequest();
                }
            }
        }


        protected void btnLogin_Click(
            object sender,
            EventArgs e)
        {
            ClearLoginMessage();

            string username =
                txtUser.Text.Trim();

            string password =
                txtPass.Text;


            if (string.IsNullOrWhiteSpace(username))
            {
                ShowLoginMessage(
                    "Please enter your username.");

                return;
            }


            if (string.IsNullOrWhiteSpace(password))
            {
                ShowLoginMessage(
                    "Please enter your password.");

                return;
            }


            string cs =
                ConfigurationManager
                .ConnectionStrings["InventoryDb"]
                .ConnectionString;


            try
            {
                using (SqlConnection con =
                    new SqlConnection(cs))
                {
                    const string query = @"
                        SELECT TOP 1
                            UserId,
                            Username,
                            Password,
                            Role
                        FROM Users
                        WHERE Username = @Username";


                    using (SqlCommand cmd =
                        new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add(
                            "@Username",
                            SqlDbType.NVarChar,
                            50).Value = username;


                        con.Open();


                        using (SqlDataReader dr =
                            cmd.ExecuteReader())
                        {
                            if (!dr.Read())
                            {
                                ShowLoginMessage(
                                    "Invalid username or password.");

                                return;
                            }


                            int userId =
                                Convert.ToInt32(
                                    dr["UserId"]);


                            string dbUsername =
                                dr["Username"].ToString();


                            string dbPassword =
                                dr["Password"] == DBNull.Value
                                    ? ""
                                    : dr["Password"].ToString();


                            string role =
                                dr["Role"] == DBNull.Value
                                    ? ""
                                    : dr["Role"].ToString();


                            bool passwordValid = false;


                            // ---------------------------------
                            // NEW HASHED PASSWORD
                            // ---------------------------------

                            if (PasswordHasher.IsHashed(
                                    dbPassword))
                            {
                                passwordValid =
                                    PasswordHasher.VerifyPassword(
                                        password,
                                        dbPassword);
                            }


                            // ---------------------------------
                            // OLD PLAINTEXT PASSWORD
                            // ---------------------------------

                            else
                            {
                                passwordValid =
                                    string.Equals(
                                        password,
                                        dbPassword,
                                        StringComparison.Ordinal);

                                if (passwordValid)
                                {
                                    // Upgrade old password
                                    // to secure PBKDF2 hash.

                                    string newHash =
                                        PasswordHasher
                                        .HashPassword(password);

                                    dr.Close();


                                    UpgradePassword(
                                        userId,
                                        newHash,
                                        cs);
                                }
                            }


                            if (!passwordValid)
                            {
                                ShowLoginMessage(
                                    "Invalid username or password.");

                                return;
                            }


                            if (string.IsNullOrWhiteSpace(role))
                            {
                                ShowLoginMessage(
                                    "Your account does not have a valid role.");

                                return;
                            }



                            Session["UserId"] =
                                userId;

                            Session["User"] =
                                dbUsername;

                            Session["Role"] =
                                role;

                            Session["LoginTime"] =
                                DateTime.UtcNow;


                            FormsAuthentication.SetAuthCookie(
                                dbUsername,
                                false);


                            Response.Redirect(
                                "Dashboard2.aspx",
                                false);

                            Context.ApplicationInstance
                                .CompleteRequest();
                        }
                    }
                }
            }
            catch (SqlException)
            {
                ShowLoginMessage(
                    "Unable to sign in right now. Please try again.");
            }
            catch (Exception)
            {
                ShowLoginMessage(
                    "Unable to sign in right now. Please try again.");
            }
        }


        private void UpgradePassword(
            int userId,
            string newHash,
            string connectionString)
        {
            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                const string query = @"
                    UPDATE Users
                    SET Password = @Password
                    WHERE UserId = @UserId";


                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.Add(
                        "@Password",
                        SqlDbType.NVarChar,
                        100).Value = newHash;

                    cmd.Parameters.Add(
                        "@UserId",
                        SqlDbType.Int).Value = userId;

                    con.Open();

                    cmd.ExecuteNonQuery();
                }
            }
        }


        private void ShowLoginMessage(
            string message)
        {
            lblMsg.Text =
                HttpUtility.HtmlEncode(message);

            lblMsg.Visible = true;
        }


        private void ClearLoginMessage()
        {
            lblMsg.Text = "";
            lblMsg.Visible = false;
        }
    }
}