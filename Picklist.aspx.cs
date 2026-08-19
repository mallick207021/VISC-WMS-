using System;
using System.Data;
using System.Data.SqlClient;

namespace Myproj
{
    public partial class Picklist : System.Web.UI.Page
    {
        string cs = System.Configuration.ConfigurationManager
                    .ConnectionStrings["InventoryDb"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadProducts();
            }
        }

        // 🔥 Load Products
        void LoadProducts()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("SELECT ProductID, Name FROM Products", con);
                con.Open();

                ddlProduct.DataSource = cmd.ExecuteReader();
                ddlProduct.DataTextField = "Name";
                ddlProduct.DataValueField = "ProductID";
                ddlProduct.DataBind();
            }
        }

        // 🔥 Generate Picklist (FIFO)
        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            int requiredQty = Convert.ToInt32(txtQty.Text);

            DataTable stockTable = new DataTable();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(@"
                SELECT StockId, Quantity, EntryDate
                FROM productInWarehouses
                WHERE ProductId = @pid AND Quantity > 0
                ORDER BY EntryDate ASC", con);

                cmd.Parameters.AddWithValue("@pid", ddlProduct.SelectedValue);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(stockTable);
            }

            DataTable pickTable = new DataTable();
            pickTable.Columns.Add("StockId");
            pickTable.Columns.Add("PickQty");

            foreach (DataRow row in stockTable.Rows)
            {
                if (requiredQty <= 0) break;

                int available = Convert.ToInt32(row["Quantity"]);

                if (available <= requiredQty)
                {
                    pickTable.Rows.Add(row["StockId"], available);
                    requiredQty -= available;
                }
                else
                {
                    pickTable.Rows.Add(row["StockId"], requiredQty);
                    requiredQty = 0;
                }
            }

            GridView1.DataSource = pickTable;
            GridView1.DataBind();
        }
    }
}