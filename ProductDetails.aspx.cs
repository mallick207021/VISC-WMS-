using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace Myproj
{
    public partial class ProductDetails : EntirePage 

    {
        string cs = System.Configuration.ConfigurationManager
                    .ConnectionStrings["InventoryDb"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            {
                if (Session["User"] == null)
                {
                    Response.Redirect("Login.aspx");
                } 
            }
            if (!IsPostBack)


            {
                LoadData();
            }
        }

        void LoadData(string search = "")
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "SELECT * FROM Products WHERE 1=1";

                if (!string.IsNullOrEmpty(search))
                    query += " AND Name LIKE @search";

                SqlCommand cmd = new SqlCommand(query, con);

                if (!string.IsNullOrEmpty(search))
                    cmd.Parameters.AddWithValue("@search", "%" + search + "%");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                rptProducts.DataSource = dt;
                rptProducts.DataBind();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadData(txtSearch.Text);
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            LoadData();
        }

        // 🔥 SAFE DELETE (FINAL)
        protected void DeleteProduct(object sender, CommandEventArgs e)
        {
            int productId = Convert.ToInt32(e.CommandArgument);

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlTransaction tran = con.BeginTransaction();

                try
                {
                    // Step 1: get stock ids
                    SqlCommand getStock = new SqlCommand(
                        "SELECT StockID FROM productInWarehouses WHERE ProductID=@pid",
                        con, tran);

                    getStock.Parameters.AddWithValue("@pid", productId);

                    SqlDataReader dr = getStock.ExecuteReader();

                    List<int> stockIds = new List<int>();

                    while (dr.Read())
                    {
                        stockIds.Add(Convert.ToInt32(dr["StockID"]));
                    }

                    dr.Close();

                    // Step 2: delete child
                    foreach (int sid in stockIds)
                    {
                        SqlCommand cmd1 = new SqlCommand(
                            "DELETE FROM transferPermitProducts WHERE StockID=@sid",
                            con, tran);

                        cmd1.Parameters.AddWithValue("@sid", sid);
                        cmd1.ExecuteNonQuery();
                    }

                    // Step 3: delete stock
                    SqlCommand cmd2 = new SqlCommand(
                        "DELETE FROM productInWarehouses WHERE ProductID=@pid",
                        con, tran);

                    cmd2.Parameters.AddWithValue("@pid", productId);
                    cmd2.ExecuteNonQuery();

                    // Step 4: delete product
                    SqlCommand cmd3 = new SqlCommand(
                        "DELETE FROM Products WHERE ProductID=@pid",
                        con, tran);

                    cmd3.Parameters.AddWithValue("@pid", productId);
                    cmd3.ExecuteNonQuery();

                    tran.Commit();
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
                }
            }

            LoadData();
        }
    }
}