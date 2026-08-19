using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Myproj
{
    public partial class SupplierDetails : System.Web.UI.Page
    {
        private readonly string cs =
            ConfigurationManager
                .ConnectionStrings["InventoryDb"]
                .ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadSuppliers();
            }
        }

        private void LoadSuppliers()
        {
            try
            {
                using (SqlConnection con =
                       new SqlConnection(cs))
                {
                    string query = @"
                        SELECT
                            ID,
                            Name,
                            Email,
                            PhoneNumber,
                            Fax,
                            Website,
                            CreatedDate
                        FROM Suppliers
                        ORDER BY CreatedDate DESC";

                    using (SqlDataAdapter da =
                           new SqlDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();

                        da.Fill(dt);

                        GridView1.DataSource = dt;
                        GridView1.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                Response.Write(
                    "<script>alert('Error loading suppliers: " +
                    Server.HtmlEncode(ex.Message) +
                    "');</script>");
            }
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}