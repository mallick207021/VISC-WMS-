using System;
using System.Data.SqlClient;

namespace Myproj
{
    public partial class TransferEntry : System.Web.UI.Page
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
            // 🔥 SOURCE WAREHOUSES
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlCommand cmdSrc = new SqlCommand("SELECT Id, Name FROM Warehouses ORDER BY Name", con);
                ddlSource.DataSource = cmdSrc.ExecuteReader();
                ddlSource.DataTextField = "Name";
                ddlSource.DataValueField = "Id";
                ddlSource.DataBind();
                con.Close();  // ✅ Force close
            }

            // 🔥 DESTINATION WAREHOUSES
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlCommand cmdDest = new SqlCommand("SELECT Id, Name FROM Warehouses ORDER BY Name", con);
                ddlDestination.DataSource = cmdDest.ExecuteReader();
                ddlDestination.DataTextField = "Name";
                ddlDestination.DataValueField = "Id";
                ddlDestination.DataBind();
                con.Close();
            }

           
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlCommand cmdProd = new SqlCommand("SELECT ProductID, Name FROM Products ORDER BY Name", con);
                ddlProduct.DataSource = cmdProd.ExecuteReader();
                ddlProduct.DataTextField = "Name";
                ddlProduct.DataValueField = "ProductID";
                ddlProduct.DataBind();
                ddlProduct.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select Product --", "0"));
                con.Close();
            }

            // 🔥 STOCK DROPDOWN (Initially empty)
            ddlStock.Items.Clear();
            ddlStock.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select Product First --", "0"));
        }

        // 🔥 Load available stocks when product changes
        protected void ddlProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlProduct.SelectedValue != "0" && ddlSource.SelectedValue != "")
            {
                LoadAvailableStocks();
            }
        }

        // 🔥 Load available stocks when source warehouse changes
        protected void ddlSource_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlProduct.SelectedValue != "0" && ddlSource.SelectedValue != "")
            {
                LoadAvailableStocks();
            }
        }

        void LoadAvailableStocks()
        {
            int productId = Convert.ToInt32(ddlProduct.SelectedValue);
            int sourceId = Convert.ToInt32(ddlSource.SelectedValue);

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(@"
                    SELECT StockId, Quantity 
                    FROM productInWarehouses 
                    WHERE ProductId = @p AND WarehouseId = @w AND Quantity > 0
                    ORDER BY EntryDate", con);

                cmd.Parameters.AddWithValue("@p", productId);
                cmd.Parameters.AddWithValue("@w", sourceId);

                ddlStock.DataSource = cmd.ExecuteReader();
                ddlStock.DataTextField = "Quantity";
                ddlStock.DataValueField = "StockId";
                ddlStock.DataBind();

                if (ddlStock.Items.Count > 0)
                {
                    ddlStock.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select Stock Batch --", "0"));
                }
                else
                {
                    ddlStock.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- No Stock Available --", "0"));
                }
                con.Close();
            }
        }

        protected void btnTransfer_Click(object sender, EventArgs e)
        {
            int qty;

            if (!int.TryParse(txtQty.Text, out qty) || qty <= 0)
            {
                Response.Write("<script>alert('Enter valid quantity');</script>");
                return;
            }

            if (ddlSource.SelectedValue == ddlDestination.SelectedValue)
            {
                Response.Write("<script>alert('Source and Destination cannot be same');</script>");
                return;
            }

            if (ddlStock.SelectedValue == "0")
            {
                Response.Write("<script>alert('Please select a stock batch');</script>");
                return;
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlTransaction tran = con.BeginTransaction();

                try
                {
                    // 🔥 STEP 1: CHECK STOCK AVAILABILITY
                    SqlCommand check = new SqlCommand(
                        "SELECT Quantity FROM productInWarehouses WHERE StockId = @id", con, tran);
                    check.Parameters.AddWithValue("@id", ddlStock.SelectedValue);
                    int available = Convert.ToInt32(check.ExecuteScalar());

                    if (available < qty)
                    {
                        throw new Exception($"Not enough stock! Available: {available}");
                    }

                    // 🔥 STEP 2: GET A VALID SUPPLIER ID
                    SqlCommand getSupplier = new SqlCommand(
                        "SELECT TOP 1 ID FROM Suppliers", con, tran);
                    object supplierResult = getSupplier.ExecuteScalar();

                    if (supplierResult == null)
                    {
                        throw new Exception("No supplier found. Please add a supplier first.");
                    }

                    int supplierId = Convert.ToInt32(supplierResult);

                    // 🔥 STEP 3: INSERT INTO TransferPermits
                    SqlCommand cmdPermit = new SqlCommand(@"
                        INSERT INTO TransferPermits 
                        (SupplierID, SourceWarehouseId, DestinationWarehouseId, PermitDate)
                        VALUES (@supplierId, @src, @dest, @date);
                        SELECT SCOPE_IDENTITY();", con, tran);

                    cmdPermit.Parameters.AddWithValue("@supplierId", supplierId);
                    cmdPermit.Parameters.AddWithValue("@src", ddlSource.SelectedValue);
                    cmdPermit.Parameters.AddWithValue("@dest", ddlDestination.SelectedValue);
                    cmdPermit.Parameters.AddWithValue("@date", DateTime.Now);

                    int permitId = Convert.ToInt32(cmdPermit.ExecuteScalar());

                    // 🔥 STEP 4: INSERT INTO transferPermitProducts
                    SqlCommand cmd1 = new SqlCommand(@"
                        INSERT INTO transferPermitProducts
                        (TransferPermitId, StockID, ProductId, Quantity, ProductionDate, ExpiryDate)
                        SELECT 
                            @pid, StockId, ProductId, @q, ProductionDate, ExpiryDate
                        FROM productInWarehouses
                        WHERE StockId = @stock", con, tran);

                    cmd1.Parameters.AddWithValue("@pid", permitId);
                    cmd1.Parameters.AddWithValue("@q", qty);
                    cmd1.Parameters.AddWithValue("@stock", ddlStock.SelectedValue);
                    cmd1.ExecuteNonQuery();

                    // 🔥 STEP 5: DECREASE FROM SOURCE
                    SqlCommand cmd2 = new SqlCommand(@"
                        UPDATE productInWarehouses
                        SET Quantity = Quantity - @q
                        WHERE StockId = @stock", con, tran);

                    cmd2.Parameters.AddWithValue("@q", qty);
                    cmd2.Parameters.AddWithValue("@stock", ddlStock.SelectedValue);
                    cmd2.ExecuteNonQuery();

                    // 🔥 STEP 6: INCREASE IN DESTINATION
                    SqlCommand checkDest = new SqlCommand(@"
                        SELECT StockId FROM productInWarehouses 
                        WHERE ProductId = (SELECT ProductId FROM productInWarehouses WHERE StockId = @stock)
                        AND WarehouseId = @dest", con, tran);

                    checkDest.Parameters.AddWithValue("@stock", ddlStock.SelectedValue);
                    checkDest.Parameters.AddWithValue("@dest", ddlDestination.SelectedValue);

                    object existingStock = checkDest.ExecuteScalar();

                    if (existingStock != null)
                    {
                        SqlCommand cmdUpdate = new SqlCommand(@"
                            UPDATE productInWarehouses
                            SET Quantity = Quantity + @q
                            WHERE StockId = @destStockId", con, tran);

                        cmdUpdate.Parameters.AddWithValue("@q", qty);
                        cmdUpdate.Parameters.AddWithValue("@destStockId", Convert.ToInt32(existingStock));
                        cmdUpdate.ExecuteNonQuery();
                    }
                    else
                    {
                        SqlCommand cmd3 = new SqlCommand(@"
                            INSERT INTO productInWarehouses
                            (ProductId, WarehouseId, Quantity, ProductionDate, ExpiryDate, EntryDate)
                            SELECT 
                                ProductId,
                                @dest,
                                @q,
                                ProductionDate,
                                ExpiryDate,
                                GETDATE()
                            FROM productInWarehouses
                            WHERE StockId = @stock", con, tran);

                        cmd3.Parameters.AddWithValue("@dest", ddlDestination.SelectedValue);
                        cmd3.Parameters.AddWithValue("@q", qty);
                        cmd3.Parameters.AddWithValue("@stock", ddlStock.SelectedValue);
                        cmd3.ExecuteNonQuery();
                    }

                    tran.Commit();

                    Response.Write("<script>alert('✅ Transfer successful! " + qty + " units moved.'); window.location='TransferEntry.aspx';</script>");
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    Response.Write("<script>alert('❌ Error: " + ex.Message.Replace("'", "\\'") + "');</script>");
                }
            }
        }
    }
}