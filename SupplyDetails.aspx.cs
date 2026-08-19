using System;
using System.Data;
using System.Data.SqlClient;

namespace Myproj
{
    public partial class SupplyDetails : System.Web.UI.Page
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
                SELECT p.Name, s.Quantity, s.ProductionDate, s.ExpiryDate
                FROM supplyPermitProducts s
                JOIN Products p ON s.ProductId = p.ProductID";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                GridView1.DataSource = dt;
                GridView1.DataBind();
            }
        }
    }
}