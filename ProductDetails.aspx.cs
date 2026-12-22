using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace Myproj
{
    public partial class ProductDetails : EntirePage
    {
        string cs = System.Configuration.ConfigurationManager
                    .ConnectionStrings["InventoryDb"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadData();
            }
        }

        void LoadData(string search = "")
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "SELECT * FROM Products WHERE 1=1";

                if (!string.IsNullOrEmpty(search))
                    query += " AND Name LIKE @search";

                SqlCommand cmd = new SqlCommand(query, con);

                if (!string.IsNullOrEmpty(search))
                    cmd.Parameters.AddWithValue("@search", "%" + search + "%");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                rptProducts.DataSource = dt;
                rptProducts.DataBind();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadData(txtSearch.Text);
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            LoadData();
        }

        // Deletes a product only if nothing refers to it
        protected void DeleteProduct(object sender, CommandEventArgs e)
        {
            int productId = Convert.ToInt32(e.CommandArgument);

            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand(@"
                DELETE FROM Products
                WHERE ProductID = @pid
                  AND NOT EXISTS (SELECT 1 FROM productInWarehouses WHERE ProductId = @pid)
                  AND NOT EXISTS (SELECT 1 FROM transferPermitProducts WHERE ProductId = @pid)
                  AND NOT EXISTS (SELECT 1 FROM WithdrawPermitProducts WHERE ProductId = @pid)
                  AND NOT EXISTS (SELECT 1 FROM supplyPermitProducts WHERE ProductId = @pid)", con))
            {
                cmd.Parameters.AddWithValue("@pid", productId);
                con.Open();

                string message = cmd.ExecuteNonQuery() > 0
                    ? "Product deleted."
                    : "Cannot delete: this product has stock or history.";

                ClientScript.RegisterStartupScript(GetType(), "msg",
                    "alert('" + message + "');", true);
            }

            LoadData();
        }
    }
}