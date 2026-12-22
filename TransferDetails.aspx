<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TransferDetails.aspx.cs" Inherits="Myproj.TransferDetails" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Transfer Details</title>

    <!-- jQuery -->
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>

    <style>
        body {
            font-family: Arial;
            background: linear-gradient(rgba(0,0,0,0.6), rgba(0,0,0,0.6)),
                        url('../Images/Data.jpg') no-repeat center center fixed;
            background-size: cover;
        }

        .container {
            width: 100%;
            margin: 0;
            background: #fff;
            padding: 0;
            border-radius: 12px;
        }

        h2 { text-align: center; }

        .search-box {
            margin-bottom: 15px;
        }

        .search-box input {
            padding: 8px;
            margin-right: 10px;
            border-radius: 6px;
            border: 1px solid #ccc;
        }

        .grid {
            width: 100%;
            border-collapse: collapse;
        }

        .grid th {
            background: black;
            color: white;
            padding: 10px;
        }

        .grid td {
            padding: 8px;
            border-bottom: 1px solid #ddd;
        }

        .grid tr:hover {
            background: #f1f1f1;
        }
    </style>

    <!-- 🔥 FINAL FILTER SCRIPT -->
    <script>
        $(document).ready(function () {

            $("#txtSearchProduct, #txtSearchWarehouse, #txtFromDate, #txtToDate")
                .on("keyup change", function () {

                    var product = $("#txtSearchProduct").val().toLowerCase();
                    var warehouse = $("#txtSearchWarehouse").val().toLowerCase();
                    var fromDate = $("#txtFromDate").val();
                    var toDate = $("#txtToDate").val();

                    $("#<%= GridView1.ClientID %> tr").each(function (index) {

                        if (index === 0) return;

                        var row = $(this);

                        // 🔥 Correct column mapping
                        var source = row.find("td:eq(1)").text().toLowerCase();
                        var destination = row.find("td:eq(2)").text().toLowerCase();
                        var productName = row.find("td:eq(4)").text().toLowerCase();
                        var dateText = row.find("td:eq(8)").text().trim();

                        var show = true;

                        // Product filter
                        if (product && productName.indexOf(product) === -1)
                            show = false;

                        // Warehouse filter
                        if (warehouse &&
                            source.indexOf(warehouse) === -1 &&
                            destination.indexOf(warehouse) === -1)
                            show = false;

                        // Date filter
                        if (dateText) {
                            var rowDate = new Date(dateText);

                            if (fromDate) {
                                var from = new Date(fromDate);
                                if (rowDate < from) show = false;
                            }

                            if (toDate) {
                                var to = new Date(toDate);
                                if (rowDate > to) show = false;
                            }
                        }

                        if (show) row.show();
                        else row.hide();
                    });
                });

        });
    </script>

</head>

<a href="Dashboard.aspx" title="Home" style="position:fixed;top:10px;right:14px;z-index:9999;background:#0d6efd;color:#fff;width:34px;height:34px;line-height:34px;text-align:center;border-radius:50%;text-decoration:none;font-size:18px;box-shadow:0 2px 6px rgba(0,0,0,.35);">&#8962;</a>

<form runat="server">

<div class="container">

<h2>Transfer Details</h2>

<!-- 🔍 FILTERS -->
<div class="search-box">
    <input type="text" id="txtSearchProduct" placeholder="Search Product..." />
    <input type="text" id="txtSearchWarehouse" placeholder="Search Warehouse..." />
    <input type="date" id="txtFromDate" />
    <input type="date" id="txtToDate" />
</div>

<!-- 📊 GRID -->
<asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false" CssClass="grid">
    <Columns>
        <asp:BoundField DataField="PermitID" HeaderText="Transfer ID" />
        <asp:BoundField DataField="SourceWarehouse" HeaderText="From" />
        <asp:BoundField DataField="DestinationWarehouse" HeaderText="To" />
        <asp:BoundField DataField="ProductId" HeaderText="Product ID" />
        <asp:BoundField DataField="ProductName" HeaderText="Product" />
        <asp:BoundField DataField="Quantity" HeaderText="Qty" />
        <asp:BoundField DataField="ProductionDate" HeaderText="Production" />
        <asp:BoundField DataField="ExpiryDate" HeaderText="Expiry" />
        <asp:BoundField DataField="PermitDate" HeaderText="Date" />
    </Columns>
</asp:GridView>

</div>

</form>

</body>
</html>