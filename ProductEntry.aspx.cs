using System;
using System.Configuration;
using System.Data.SqlClient;

namespace Myproj
{
    public partial class ProductEntry : System.Web.UI.Page
    {
        private readonly string cs =
            ConfigurationManager
                .ConnectionStrings["InventoryDb"]
                .ConnectionString;

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string description = txtDesc.Text.Trim();

            decimal price;

            if (string.IsNullOrWhiteSpace(name))
            {
                Response.Write(
                    "<script>alert('Please enter product name.');</script>");
                return;
            }

            if (!decimal.TryParse(txtPrice.Text.Trim(), out price))
            {
                Response.Write(
                    "<script>alert('Enter a valid price.');</script>");
                return;
            }

            if (price < 0)
            {
                Response.Write(
                    "<script>alert('Price cannot be negative.');</script>");
                return;
            }

            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                string query = @"
                    INSERT INTO Products
                    (
                        Name,
                        Description,
                        Price
                    )
                    VALUES
                    (
                        @Name,
                        @Description,
                        @Price
                    )";

                using (SqlCommand cmd =
                       new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@Name",
                        name);

                    cmd.Parameters.AddWithValue(
                        "@Description",
                        description);

                    cmd.Parameters.AddWithValue(
                        "@Price",
                        price);

                    con.Open();

                    int rows =
                        cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        Response.Redirect(
                            "ProductDetails.aspx?msg=added",
                            false);

                        Context.ApplicationInstance
                            .CompleteRequest();
                    }
                    else
                    {
                        Response.Write(
                            "<script>alert('Error adding product.');</script>");
                    }
                }
            }
        }
    }
}