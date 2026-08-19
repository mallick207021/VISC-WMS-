using System;
using System.Data.SqlClient;

namespace Myproj
{
    public partial class WithdrawEntry : EntirePage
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

                // Warehouse
                ddlWarehouse.DataSource = new SqlCommand("SELECT Id, Name FROM Warehouses", con).ExecuteReader();
                ddlWarehouse.DataTextField = "Name";
                ddlWarehouse.DataValueField = "Id";
                ddlWarehouse.DataBind();
                con.Close();

                con.Open();
                // Client
                ddlClient.DataSource = new SqlCommand("SELECT ID, Name FROM Clients", con).ExecuteReader();
                ddlClient.DataTextField = "Name";
                ddlClient.DataValueField = "ID";
                ddlClient.DataBind();
                con.Close();

                con.Open();
                // Product
                ddlProduct.DataSource = new SqlCommand("SELECT ProductID, Name FROM Products", con).ExecuteReader();
                ddlProduct.DataTextField = "Name";
                ddlProduct.DataValueField = "ProductID";
                ddlProduct.DataBind();
                con.Close();

                con.Open();
                // Stock
                ddlStock.DataSource = new SqlCommand("SELECT StockId FROM productInWarehouses", con).ExecuteReader();
                ddlStock.DataTextField = "StockId";
                ddlStock.DataValueField = "StockId";
                ddlStock.DataBind();

                con.Close();
            }
        }

        protected void btnWithdraw_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                // ✅ SAFE QUANTITY PARSE
                int qty;
                if (!int.TryParse(txtQty.Text, out qty) || qty <= 0)
                {
                    Response.Write("<script>alert('Enter valid quantity');</script>");
                    return;
                }

                // 🔥 STEP 1: CHECK AVAILABLE STOCK
                SqlCommand check = new SqlCommand(
                    "SELECT Quantity FROM productInWarehouses WHERE StockId=@id", con);

                check.Parameters.AddWithValue("@id", ddlStock.SelectedValue);

                object result = check.ExecuteScalar();

                if (result == null)
                {
                    Response.Write("<script>alert('Invalid stock selected');</script>");
                    return;
                }

                int available = Convert.ToInt32(result);

                if (available < qty)
                {
                    Response.Write("<script>alert('Not enough stock');</script>");
                    return;
                }

                // 🔥 STEP 2: INSERT INTO WithdrawPermits (HEADER)
                SqlCommand cmdPermit = new SqlCommand(@"
                INSERT INTO WithdrawPermits (WarehouseId, ClientId, PermitDate)
                VALUES (@w, @c, @date);
                SELECT SCOPE_IDENTITY();", con);

                cmdPermit.Parameters.AddWithValue("@w", ddlWarehouse.SelectedValue);
                cmdPermit.Parameters.AddWithValue("@c", ddlClient.SelectedValue);
                cmdPermit.Parameters.AddWithValue("@date", DateTime.Now);

                int permitId = Convert.ToInt32(cmdPermit.ExecuteScalar());

                // 🔥 STEP 3: INSERT INTO WithdrawPermitProducts (DETAIL)
                SqlCommand cmd1 = new SqlCommand(@"
                INSERT INTO WithdrawPermitProducts
                (WithdrawPermitId, StockID, ProductId, Quantity)
                VALUES (@pid, @stock, @p, @q)", con);

                cmd1.Parameters.AddWithValue("@pid", permitId);
                cmd1.Parameters.AddWithValue("@stock", ddlStock.SelectedValue);
                cmd1.Parameters.AddWithValue("@p", ddlProduct.SelectedValue);
                cmd1.Parameters.AddWithValue("@q", qty);

                cmd1.ExecuteNonQuery();

                // 🔥 STEP 4: UPDATE STOCK (MINUS)
                SqlCommand cmd2 = new SqlCommand(@"
                UPDATE productInWarehouses
                SET Quantity = Quantity - @q
                WHERE StockId = @stock", con);

                cmd2.Parameters.AddWithValue("@q", qty);
                cmd2.Parameters.AddWithValue("@stock", ddlStock.SelectedValue);

                cmd2.ExecuteNonQuery();

                con.Close();

                Response.Redirect("WithdrawDetails.aspx");
            }
        }
    }
}