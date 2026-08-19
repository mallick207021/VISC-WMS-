using System;
using System.Data.SqlClient;

namespace Myproj
{
    public partial class SupplyEntry : System.Web.UI.Page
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
                con.Open();

                // 🔥 STEP 1: Insert into SupplyPermits (HEADER)
                SqlCommand cmdPermit = new SqlCommand(@"
                INSERT INTO SupplyPermits (SupplierId, PermitDate)
                VALUES (1, @date);
                SELECT SCOPE_IDENTITY();", con);

                cmdPermit.Parameters.AddWithValue("@date", DateTime.Now);

                int permitId = Convert.ToInt32(cmdPermit.ExecuteScalar());

                // 🔥 STEP 2: Insert into supplyPermitProducts
                SqlCommand cmd1 = new SqlCommand(@"
                INSERT INTO supplyPermitProducts
                (SupplyPermitId, ProductId, Quantity, ProductionDate, ExpiryDate)
                VALUES (@pid, @p, @q, @pd, @ed)", con);

                cmd1.Parameters.AddWithValue("@pid", permitId);
                cmd1.Parameters.AddWithValue("@p", ddlProduct.SelectedValue);
                cmd1.Parameters.AddWithValue("@q", Convert.ToInt32(txtQty.Text));
                cmd1.Parameters.AddWithValue("@pd", Convert.ToDateTime(txtProdDate.Text));
                cmd1.Parameters.AddWithValue("@ed", Convert.ToDateTime(txtExpDate.Text));

                cmd1.ExecuteNonQuery();

                // 🔥 STEP 3: STOCK INCREASE
                SqlCommand cmd2 = new SqlCommand(@"
                INSERT INTO productInWarehouses
                (ProductId, WarehouseId, Quantity, ProductionDate, ExpiryDate, EntryDate)
                VALUES (@p,@w,@q,@pd,@ed,@entry)", con);

                cmd2.Parameters.AddWithValue("@p", ddlProduct.SelectedValue);
                cmd2.Parameters.AddWithValue("@w", ddlWarehouse.SelectedValue);
                cmd2.Parameters.AddWithValue("@q", Convert.ToInt32(txtQty.Text));
                cmd2.Parameters.AddWithValue("@pd", Convert.ToDateTime(txtProdDate.Text));
                cmd2.Parameters.AddWithValue("@ed", Convert.ToDateTime(txtExpDate.Text));
                cmd2.Parameters.AddWithValue("@entry", DateTime.Now);

                cmd2.ExecuteNonQuery();

                con.Close();

                Response.Redirect("SupplyDetails.aspx");
            }
        }
    }
}