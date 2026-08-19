using System;
using System.Data.SqlClient;

namespace Myproj
{
    public partial class StockEntry : System.Web.UI.Page
    {
        string cs = System.Configuration.ConfigurationManager
                    .ConnectionStrings["InventoryDb"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDropdowns();
            }
        }

        void LoadDropdowns()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                // Products
                SqlCommand cmd1 = new SqlCommand("SELECT ProductID, Name FROM Products", con);
                ddlProduct.DataSource = cmd1.ExecuteReader();
                ddlProduct.DataTextField = "Name";
                ddlProduct.DataValueField = "ProductID";
                ddlProduct.DataBind();
                con.Close();

                con.Open();

                // Warehouses
                SqlCommand cmd2 = new SqlCommand("SELECT Id, Name FROM Warehouses", con);
                ddlWarehouse.DataSource = cmd2.ExecuteReader();
                ddlWarehouse.DataTextField = "Name";
                ddlWarehouse.DataValueField = "Id";
                ddlWarehouse.DataBind();

                con.Close();
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"INSERT INTO productInWarehouses
                (ProductId, WarehouseId, Quantity, ProductionDate, ExpiryDate, EntryDate)
                VALUES (@p,@w,@q,@pd,@ed,@entry)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@p", ddlProduct.SelectedValue);
                cmd.Parameters.AddWithValue("@w", ddlWarehouse.SelectedValue);
                cmd.Parameters.AddWithValue("@q", Convert.ToInt32(txtQty.Text));
                cmd.Parameters.AddWithValue("@pd", Convert.ToDateTime(txtProdDate.Text));
                cmd.Parameters.AddWithValue("@ed", Convert.ToDateTime(txtExpDate.Text));
                cmd.Parameters.AddWithValue("@entry", DateTime.Now);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                Response.Redirect("StockDetails.aspx"); // 🔥 redirect after entry
            }
        }
    }
}