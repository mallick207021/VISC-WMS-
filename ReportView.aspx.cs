using System;
using System.Data;
using System.Data.SqlClient;


namespace Myproj
{
    public partial class ReportView : System.Web.UI.Page
    {
        string cs = System.Configuration.ConfigurationManager
                    .ConnectionStrings["InventoryDb"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string id = Request.QueryString["id"];
                if (!string.IsNullOrEmpty(id))
                {
                    LoadReport(id);
                }
            }
        }

        void LoadReport(string reportId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                
                SqlCommand cmd = new SqlCommand("SELECT * FROM SavedReports WHERE ReportId=@id", con);
                cmd.Parameters.AddWithValue("@id", reportId);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    string query = @"
                    SELECT 
                        p.Name AS Product,
                        w.Name AS Warehouse,
                        piw.Quantity,
                        piw.ProductionDate,
                        piw.ExpiryDate
                    FROM productInWarehouses piw
                    JOIN Products p ON piw.ProductId = p.ProductId
                    JOIN Warehouses w ON piw.WarehouseId = w.Id
                    WHERE 1=1";

                    SqlCommand dataCmd = new SqlCommand();
                    dataCmd.Connection = con;

                    if (dr["ProductId"] != DBNull.Value)
                    {
                        query += " AND piw.ProductId=@p";
                        dataCmd.Parameters.AddWithValue("@p", dr["ProductId"]);
                    }

                    if (dr["WarehouseId"] != DBNull.Value)
                    {
                        query += " AND piw.WarehouseId=@w";
                        dataCmd.Parameters.AddWithValue("@w", dr["WarehouseId"]);
                    }

                    if (dr["FromDate"] != DBNull.Value)
                    {
                        query += " AND piw.EntryDate >= @from";
                        dataCmd.Parameters.AddWithValue("@from", dr["FromDate"]);
                    }

                    if (dr["ToDate"] != DBNull.Value)
                    {
                        query += " AND piw.EntryDate <= @to";
                        dataCmd.Parameters.AddWithValue("@to", dr["ToDate"]);
                    }

                    dr.Close();

                    dataCmd.CommandText = query;

                    SqlDataAdapter da = new SqlDataAdapter(dataCmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    GridView1.DataSource = dt;
                    GridView1.DataBind();
                }
            }
        }
    }
}