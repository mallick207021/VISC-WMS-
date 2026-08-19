using System;
using System.Data;
using System.Data.SqlClient;

namespace Myproj
{
    public partial class TransferDetails : EntirePage 
    {
        string cs = System.Configuration.ConfigurationManager
                    .ConnectionStrings["InventoryDb"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadTransfers();
            }
        }

        void LoadTransfers()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
SELECT 
    tp.PermitID,
    sw.Name AS SourceWarehouse,
    dw.Name AS DestinationWarehouse,
    p.ProductId,
    p.Name AS ProductName,
    tpp.Quantity,
    CONVERT(VARCHAR(10), tpp.ProductionDate, 23) AS ProductionDate,
    CONVERT(VARCHAR(10), tpp.ExpiryDate, 23) AS ExpiryDate,
    CONVERT(VARCHAR(10), tp.PermitDate, 23) AS PermitDate
FROM TransferPermits tp
LEFT JOIN Warehouses sw ON tp.SourceWarehouseId = sw.Id
LEFT JOIN Warehouses dw ON tp.DestinationWarehouseId = dw.Id
LEFT JOIN transferPermitProducts tpp ON tp.PermitID = tpp.TransferPermitId
LEFT JOIN Products p ON tpp.ProductId = p.ProductId
ORDER BY tp.PermitID DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                GridView1.DataSource = dt;
                GridView1.DataBind();
            }
        }
    }
}