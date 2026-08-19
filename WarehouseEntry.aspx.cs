using System;
using System.Data.SqlClient;

namespace Myproj
{
    public partial class WarehouseEntry : System.Web.UI.Page
    {
        string cs = System.Configuration.ConfigurationManager
                    .ConnectionStrings["InventoryDb"].ConnectionString;

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "INSERT INTO Warehouses (Name, Location, Manager) VALUES (@n,@l,@m)";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@n", txtName.Text);
                cmd.Parameters.AddWithValue("@l", txtLocation.Text);
                cmd.Parameters.AddWithValue("@m", txtManager.Text);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                // 🔥 Redirect to details page
                Response.Redirect("WarehouseDetails.aspx");
            }
        }
    }
}