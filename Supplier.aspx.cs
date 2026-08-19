using System;
using System.Data.SqlClient;

namespace Myproj
{
    public partial class Supplier : System.Web.UI.Page
    {
        string cs = System.Configuration.ConfigurationManager
                    .ConnectionStrings["InventoryDb"].ConnectionString;

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"INSERT INTO Suppliers 
                (Name, Email, PhoneNumber, Fax, Website) 
                VALUES (@n, @e, @p, @f, @w);
                SELECT SCOPE_IDENTITY();";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@n", txtName.Text);
                cmd.Parameters.AddWithValue("@e", txtEmail.Text);
                cmd.Parameters.AddWithValue("@p", txtPhone.Text);
                cmd.Parameters.AddWithValue("@f", txtFax.Text);
                cmd.Parameters.AddWithValue("@w", txtWebsite.Text);

                con.Open();

                int newId = Convert.ToInt32(cmd.ExecuteScalar());

                con.Close();

                Response.Redirect("SupplierDetails.aspx?id=" + newId);
            }
        }
    }
}