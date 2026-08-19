using System;
using System.Data;
using System.Data.SqlClient;

namespace Myproj
{
    public partial class Stock : System.Web.UI.Page
    {
        string cs = System.Configuration.ConfigurationManager
                    .ConnectionStrings["InventoryDb"].ConnectionString;
    
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDropdowns();
                LoadStock();
            }
        }

        // 🔥 Load Dropdowns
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

                // Warehouses (UPDATED)
                SqlCommand cmd2 = new SqlCommand("SELECT Id, Name FROM Warehouses", con);
                ddlWarehouse.DataSource = cmd2.ExecuteReader();
                ddlWarehouse.DataTextField = "Name";
                ddlWarehouse.DataValueField = "Id";
                ddlWarehouse.DataBind();

                con.Close();
            }
        }

        // 🔥 Load Stock Data
        void LoadStock()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                SELECT p.Name AS ProductName,
                       w.Name AS WarehouseName,
                       s.Quantity,
                       s.ProductionDate,
                       s.ExpiryDate,
                       s.EntryDate
                FROM productInWarehouses s
                JOIN Products p ON s.ProductId = p.ProductID
                JOIN Warehouses w ON s.WarehouseId = w.Id";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                GridView1.DataSource = dt;
                GridView1.DataBind();
            }
        }

        // 🔥 INSERT STOCK
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                int qty = Convert.ToInt32(txtQty.Text);
                DateTime prodDate = Convert.ToDateTime(txtProdDate.Text);
                DateTime expDate = Convert.ToDateTime(txtExpDate.Text);
                DateTime entryDate = DateTime.Now;

                string query = @"INSERT INTO productInWarehouses
                (ProductId, WarehouseId, Quantity, ProductionDate, ExpiryDate, EntryDate)
                VALUES (@p,@w,@q,@pd,@ed,@entry)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@p", ddlProduct.SelectedValue);
                cmd.Parameters.AddWithValue("@w", ddlWarehouse.SelectedValue);
                cmd.Parameters.AddWithValue("@q", qty);
                cmd.Parameters.AddWithValue("@pd", prodDate);
                cmd.Parameters.AddWithValue("@ed", expDate);
                cmd.Parameters.AddWithValue("@entry", entryDate);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                txtQty.Text = "";
                txtProdDate.Text = "";
                txtExpDate.Text = "";

                LoadStock();
            }
        }
    }
}