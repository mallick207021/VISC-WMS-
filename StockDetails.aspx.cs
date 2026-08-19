using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Script.Serialization;
using My_proj;

namespace Myproj
{
    public partial class StockDetails : EntirePage
    {
        private string ConStr
        {
            get
            {
                return ConfigurationManager
                    .ConnectionStrings["InventoryDb"]
                    .ConnectionString;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadStockData();
            }
        }

        private void LoadStockData()
        {
            using (SqlConnection con = new SqlConnection(ConStr))
            {
                string query = @"
                    SELECT 
                        piw.StockId,
                        p.Name AS ProductName,
                        w.Name AS WarehouseName,
                        piw.Quantity,
                        CONVERT(VARCHAR(10), piw.ProductionDate, 23) AS ProductionDate,
                        CONVERT(VARCHAR(10), piw.ExpiryDate, 23) AS ExpiryDate
                    FROM productInWarehouses piw
                    JOIN Products p 
                        ON piw.ProductId = p.ProductId
                    JOIN Warehouses w 
                        ON piw.WarehouseId = w.Id";

                SqlDataAdapter da = new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                var rows = new List<Dictionary<string, object>>();

                foreach (DataRow dr in dt.Rows)
                {
                    var row = new Dictionary<string, object>();

                    foreach (DataColumn col in dt.Columns)
                    {
                        row[col.ColumnName] = dr[col];
                    }

                    rows.Add(row);
                }

                string json = new JavaScriptSerializer()
                    .Serialize(rows);

                hdnData.Value = json;
            }
        }


        // =========================================================
        // DELETE STOCK
        // =========================================================

        [System.Web.Services.WebMethod(EnableSession = true)]
        public static string DeleteStock(int stockId)
        {
            try
            {
                string conStr = ConfigurationManager
                    .ConnectionStrings["InventoryDb"]
                    .ConnectionString;

                using (SqlConnection con = new SqlConnection(conStr))
                {
                    con.Open();

                    string query = @"
                        DELETE FROM productInWarehouses
                        WHERE StockId = @id
                        AND NOT EXISTS
                        (
                            SELECT 1
                            FROM transferPermitProducts tpp
                            WHERE tpp.StockID = @id
                        )";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = stockId;

                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            return "success";
                        }

                        return "fail";
                    }
                }
            }
            catch (Exception ex)
            {
                return "ERROR: " + ex.Message;
            }
        }
    }
}