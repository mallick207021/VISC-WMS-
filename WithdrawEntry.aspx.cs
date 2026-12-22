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
            int qty;
            if (!int.TryParse(txtQty.Text, out qty) || qty <= 0)
            {
                Response.Write("<script>alert('Enter valid quantity');</script>");
                return;
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                // Disposing without Commit() rolls everything back
                using (SqlTransaction tran = con.BeginTransaction())
                {
                    // Check and subtract in one statement. The batch must also
                    // match the chosen product and warehouse.
                    SqlCommand update = new SqlCommand(@"
                        UPDATE productInWarehouses
                        SET Quantity = Quantity - @q
                        WHERE StockId = @stock AND ProductId = @p
                          AND WarehouseId = @w AND Quantity >= @q", con, tran);
                    update.Parameters.AddWithValue("@q", qty);
                    update.Parameters.AddWithValue("@stock", ddlStock.SelectedValue);
                    update.Parameters.AddWithValue("@p", ddlProduct.SelectedValue);
                    update.Parameters.AddWithValue("@w", ddlWarehouse.SelectedValue);

                    if (update.ExecuteNonQuery() == 0)
                    {
                        Response.Write("<script>alert('Not enough stock, or this batch does not match the product and warehouse');</script>");
                        return;
                    }

                    SqlCommand cmdPermit = new SqlCommand(@"
                        INSERT INTO WithdrawPermits (WarehouseId, ClientId, PermitDate)
                        VALUES (@w, @c, GETDATE());
                        SELECT SCOPE_IDENTITY();", con, tran);
                    cmdPermit.Parameters.AddWithValue("@w", ddlWarehouse.SelectedValue);
                    cmdPermit.Parameters.AddWithValue("@c", ddlClient.SelectedValue);
                    int permitId = Convert.ToInt32(cmdPermit.ExecuteScalar());

                    SqlCommand detail = new SqlCommand(@"
                        INSERT INTO WithdrawPermitProducts
                            (WithdrawPermitId, StockID, ProductId, Quantity)
                        VALUES (@pid, @stock, @p, @q)", con, tran);
                    detail.Parameters.AddWithValue("@pid", permitId);
                    detail.Parameters.AddWithValue("@stock", ddlStock.SelectedValue);
                    detail.Parameters.AddWithValue("@p", ddlProduct.SelectedValue);
                    detail.Parameters.AddWithValue("@q", qty);
                    detail.ExecuteNonQuery();

                    tran.Commit();
                }
            }
            Response.Redirect("WithdrawDetails.aspx");
        }
    }
}
