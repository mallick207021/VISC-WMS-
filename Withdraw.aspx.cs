using System;
using System.Data.SqlClient;

namespace Myproj
{
    public partial class Withdraw : System.Web.UI.Page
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
                con.Open();

                // Clients (Agar Client dropdown hai toh)
                SqlCommand cmd3 = new SqlCommand("SELECT ID, Name FROM Clients", con);
                ddlClient.DataSource = cmd3.ExecuteReader();
                ddlClient.DataTextField = "Name";
                ddlClient.DataValueField = "ID";
                ddlClient.DataBind();
            }
        }

        protected void btnWithdraw_Click(object sender, EventArgs e)
        {
            try
            {
                int productId = Convert.ToInt32(ddlProduct.SelectedValue);
                int warehouseId = Convert.ToInt32(ddlWarehouse.SelectedValue);
                int clientId = Convert.ToInt32(ddlClient.SelectedValue);
                int qty = Convert.ToInt32(txtQty.Text);

                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    SqlTransaction transaction = con.BeginTransaction();

                    try
                    {
                        // 🔥 STEP 1: CHECK AVAILABLE STOCK
                        SqlCommand checkCmd = new SqlCommand(@"
                            SELECT SUM(Quantity) 
                            FROM productInWarehouses 
                            WHERE ProductId = @p AND WarehouseId = @w", con, transaction);

                        checkCmd.Parameters.AddWithValue("@p", productId);
                        checkCmd.Parameters.AddWithValue("@w", warehouseId);

                        object result = checkCmd.ExecuteScalar();
                        int available = result == DBNull.Value ? 0 : Convert.ToInt32(result);

                        if (available < qty)
                        {
                            lblMsg.Text = "❌ Not enough stock! Available: " + available;
                            lblMsg.CssClass = "error";
                            transaction.Rollback();
                            return;
                        }

                        // 🔥 STEP 2: INSERT INTO WithdrawPermits (Main Permit)
                        string permitQuery = @"
                            INSERT INTO WithdrawPermits (WarehouseId, ClientId, PermitDate)
                            VALUES (@warehouseId, @clientId, GETDATE());
                            SELECT SCOPE_IDENTITY();";

                        SqlCommand permitCmd = new SqlCommand(permitQuery, con, transaction);
                        permitCmd.Parameters.AddWithValue("@warehouseId", warehouseId);
                        permitCmd.Parameters.AddWithValue("@clientId", clientId);

                        int newPermitId = Convert.ToInt32(permitCmd.ExecuteScalar());

                        // 🔥 STEP 3: GET StockId from productInWarehouses
                        SqlCommand getStockCmd = new SqlCommand(@"
                            SELECT TOP 1 StockId 
                            FROM productInWarehouses 
                            WHERE ProductId = @p AND WarehouseId = @w AND Quantity > 0
                            ORDER BY EntryDate", con, transaction);

                        getStockCmd.Parameters.AddWithValue("@p", productId);
                        getStockCmd.Parameters.AddWithValue("@w", warehouseId);

                        int stockId = Convert.ToInt32(getStockCmd.ExecuteScalar());

                        // 🔥 STEP 4: INSERT INTO WithdrawPermitProducts
                        SqlCommand insertCmd = new SqlCommand(@"
                            INSERT INTO WithdrawPermitProducts (WithdrawPermitId, StockID, ProductId, Quantity)
                            VALUES (@permitId, @stockId, @productId, @qty)", con, transaction);

                        insertCmd.Parameters.AddWithValue("@permitId", newPermitId);
                        insertCmd.Parameters.AddWithValue("@stockId", stockId);
                        insertCmd.Parameters.AddWithValue("@productId", productId);
                        insertCmd.Parameters.AddWithValue("@qty", qty);

                        insertCmd.ExecuteNonQuery();

                        // 🔥 STEP 5: UPDATE STOCK (Reduce quantity)
                        SqlCommand updateCmd = new SqlCommand(@"
                            UPDATE productInWarehouses
                            SET Quantity = Quantity - @qty
                            WHERE StockId = @stockId AND Quantity >= @qty", con, transaction);

                        updateCmd.Parameters.AddWithValue("@qty", qty);
                        updateCmd.Parameters.AddWithValue("@stockId", stockId);

                        int rowsAffected = updateCmd.ExecuteNonQuery();

                        if (rowsAffected == 0)
                        {
                            throw new Exception("Insufficient stock for this batch");
                        }

                        
                        transaction.Commit();

                        lblMsg.Text = "✅ Withdraw successful! Permit ID: " + newPermitId;
                        lblMsg.CssClass = "success";

                        
                        txtQty.Text = "";
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        lblMsg.Text = "❌ Error: " + ex.Message;
                        lblMsg.CssClass = "error";
                    }
                }
            }
            catch (Exception ex)
            {
                lblMsg.Text = "❌ Connection Error: " + ex.Message;
                lblMsg.CssClass = "error";
            }
        }
    }
}