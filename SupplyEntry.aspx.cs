using System;
using System.Data.SqlClient;

namespace Myproj
{
    public partial class SupplyEntry : EntirePage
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
            int qty;
            DateTime prod, exp;
            if (!int.TryParse(txtQty.Text, out qty) || qty <= 0 ||
                !DateTime.TryParse(txtProdDate.Text, out prod) ||
                !DateTime.TryParse(txtExpDate.Text, out exp) || exp <= prod)
            {
                Response.Write("<script>alert('Enter a valid quantity and dates');</script>");
                return;
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                // Disposing without Commit() rolls everything back
                using (SqlTransaction tran = con.BeginTransaction())
                {
                    SqlCommand cmdPermit = new SqlCommand(@"
                        INSERT INTO SupplyPermits (SupplierId, PermitDate)
                        VALUES (1, GETDATE());
                        SELECT SCOPE_IDENTITY();", con, tran);
                    int permitId = Convert.ToInt32(cmdPermit.ExecuteScalar());

                    SqlCommand cmd = new SqlCommand(@"
                        INSERT INTO supplyPermitProducts
                            (SupplyPermitId, ProductId, Quantity, ProductionDate, ExpiryDate)
                        VALUES (@pid, @p, @q, @pd, @ed);

                        INSERT INTO productInWarehouses
                            (ProductId, WarehouseId, Quantity, ProductionDate, ExpiryDate, EntryDate)
                        VALUES (@p, @w, @q, @pd, @ed, GETDATE());", con, tran);
                    cmd.Parameters.AddWithValue("@pid", permitId);
                    cmd.Parameters.AddWithValue("@p", ddlProduct.SelectedValue);
                    cmd.Parameters.AddWithValue("@w", ddlWarehouse.SelectedValue);
                    cmd.Parameters.AddWithValue("@q", qty);
                    cmd.Parameters.AddWithValue("@pd", prod);
                    cmd.Parameters.AddWithValue("@ed", exp);
                    cmd.ExecuteNonQuery();

                    tran.Commit();
                }
            }
            Response.Redirect("SupplyDetails.aspx");
        }
    }
}
