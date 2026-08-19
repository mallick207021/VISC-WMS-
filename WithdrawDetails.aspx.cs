using System;
using System.Data;
using System.Data.SqlClient;

namespace Myproj
{
    public partial class WithdrawDetails : System.Web.UI.Page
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

        void LoadData()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                SELECT 
                    wp.PermitID,
                    p.Name AS ProductName,
                    w.Name AS Warehouse,
                    c.Name AS Client,
                    d.Quantity,
                    wp.PermitDate
                FROM WithdrawPermitProducts d
                JOIN Products p ON d.ProductId = p.ProductID
                JOIN WithdrawPermits wp ON d.WithdrawPermitId = wp.PermitID
                JOIN Warehouses w ON wp.WarehouseId = w.Id
                JOIN Clients c ON wp.ClientId = c.ID
                ORDER BY wp.PermitID DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                GridView1.DataSource = dt;
                GridView1.DataBind();
            }
        }
    }
}