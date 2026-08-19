using System;
using System.Data;
using System.Data.SqlClient;

namespace Myproj
{
    public partial class Dashboard2 : System.Web.UI.Page 
    {
        string cs = System.Configuration.ConfigurationManager
                    .ConnectionStrings["InventoryDb"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDropdowns();
                LoadData();
            }
        }

        void LoadDropdowns()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                // Product Dropdown
                SqlCommand cmd1 = new SqlCommand("SELECT ProductID, Name FROM Products", con);
                ddlProduct.DataSource = cmd1.ExecuteReader();
                ddlProduct.DataTextField = "Name";
                ddlProduct.DataValueField = "ProductID";
                ddlProduct.DataBind();
                ddlProduct.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- All --", "0"));

                con.Close();
                con.Open();

                // Warehouse Dropdown
                SqlCommand cmd2 = new SqlCommand("SELECT Id, Name FROM Warehouses", con);
                ddlWarehouse.DataSource = cmd2.ExecuteReader();
                ddlWarehouse.DataTextField = "Name";
                ddlWarehouse.DataValueField = "Id";
                ddlWarehouse.DataBind();
                ddlWarehouse.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- All --", "0"));
            }
        }

        void LoadData()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                SELECT 
                    p.Name AS ProductName,
                    w.Name AS WarehouseName,
                    SUM(piw.Quantity) AS TotalQuantity,
                    CONVERT(VARCHAR, MAX(piw.ProductionDate), 105) AS LatestProduction,
                    CONVERT(VARCHAR, MAX(piw.ExpiryDate), 105) AS LatestExpiry
                FROM productInWarehouses piw
                INNER JOIN Products p ON piw.ProductId = p.ProductID
                INNER JOIN Warehouses w ON piw.WarehouseId = w.Id
                WHERE 1=1";

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;

                // Date Filters
                if (!string.IsNullOrEmpty(txtFrom.Text))
                {
                    query += " AND CAST(piw.EntryDate AS DATE) >= @from";
                    cmd.Parameters.AddWithValue("@from", txtFrom.Text);
                }

                if (!string.IsNullOrEmpty(txtTo.Text))
                {
                    query += " AND CAST(piw.EntryDate AS DATE) <= @to";
                    cmd.Parameters.AddWithValue("@to", txtTo.Text);
                }

                // Product Filter
                if (ddlProduct.SelectedValue != "0")
                {
                    query += " AND piw.ProductId = @p";
                    cmd.Parameters.AddWithValue("@p", ddlProduct.SelectedValue);
                }

                // Warehouse Filter
                if (ddlWarehouse.SelectedValue != "0")
                {
                    query += " AND piw.WarehouseId = @w";
                    cmd.Parameters.AddWithValue("@w", ddlWarehouse.SelectedValue);
                }

                query += @"
                GROUP BY p.Name, w.Name
                ORDER BY p.Name, w.Name";

                cmd.CommandText = query;
                con.Open();

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                GridView1.DataSource = dt;
                GridView1.DataBind();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        protected void btnPublish_Click(object sender, EventArgs e)
        {
            Guid reportId = Guid.NewGuid();

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                INSERT INTO SavedReports
                (ReportId, ProductId, WarehouseId, FromDate, ToDate, CreatedOn)
                VALUES (@id, @p, @w, @from, @to, GETDATE())";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@id", reportId);
                cmd.Parameters.AddWithValue("@p",
                    ddlProduct.SelectedValue == "0" ? (object)DBNull.Value : ddlProduct.SelectedValue);
                cmd.Parameters.AddWithValue("@w",
                    ddlWarehouse.SelectedValue == "0" ? (object)DBNull.Value : ddlWarehouse.SelectedValue);
                cmd.Parameters.AddWithValue("@from",
                    string.IsNullOrEmpty(txtFrom.Text) ? (object)DBNull.Value : txtFrom.Text);
                cmd.Parameters.AddWithValue("@to",
                    string.IsNullOrEmpty(txtTo.Text) ? (object)DBNull.Value : txtTo.Text);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            string url = "ReportView.aspx?id=" + reportId.ToString();
            Response.Write("<script>alert('Report Published!\\nURL: " + url + "');</script>");
        }
    }
}