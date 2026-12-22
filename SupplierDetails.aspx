<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="SupplierDetails.aspx.cs"
    Inherits="Myproj.SupplierDetails" %>

<!DOCTYPE html>

<html>
<head runat="server">

    <title>Supplier Details</title>

    <style>
        body {
            margin: 0;
            padding: 30px;
            font-family: 'Segoe UI', Arial, sans-serif;
            background: #f4f6f8;
        }

        .container {
            width: 95%;
            margin: auto;
            background: white;
            padding: 25px;
            border-radius: 12px;
            box-shadow: 0 8px 25px rgba(0,0,0,0.10);
        }

        h2 {
            margin-top: 0;
            color: #1f2937;
        }

        .subtitle {
            color: #6b7280;
            margin-bottom: 20px;
        }

        .table {
            width: 100%;
            border-collapse: collapse;
        }

        .table th {
            background: black;
            color: white;
            padding: 12px;
            text-align: center;
        }

        .table td {
            padding: 10px;
            border-bottom: 1px solid #ddd;
            text-align: center;
        }

        .table tr:hover {
            background: #f5f5f5;
        }

        .empty {
            padding: 20px;
            text-align: center;
            color: #777;
        }

        .back-btn {
            display: inline-block;
            margin-top: 20px;
            padding: 10px 18px;
            background: #343a40;
            color: white;
            text-decoration: none;
            border-radius: 6px;
        }
    </style>

</head>

<a href="Dashboard.aspx" title="Home" style="position:fixed;top:10px;right:14px;z-index:9999;background:#0d6efd;color:#fff;width:34px;height:34px;line-height:34px;text-align:center;border-radius:50%;text-decoration:none;font-size:18px;box-shadow:0 2px 6px rgba(0,0,0,.35);">&#8962;</a>

<form id="form1" runat="server">

    <div class="container">

        <h2>Supplier Details</h2>

        <div class="subtitle">
            Complete list of suppliers registered in the WMS.
        </div>

        <asp:GridView
            ID="GridView1"
            runat="server"
            AutoGenerateColumns="False"
            CssClass="table"
            EmptyDataText="No suppliers found." OnSelectedIndexChanged="GridView1_SelectedIndexChanged">

            <Columns>

                <asp:BoundField
                    DataField="ID"
                    HeaderText="Supplier ID" />

                <asp:BoundField
                    DataField="Name"
                    HeaderText="Supplier Name" />

                <asp:BoundField
                    DataField="Email"
                    HeaderText="Email" />

                <asp:BoundField
                    DataField="PhoneNumber"
                    HeaderText="Phone" />

                <asp:BoundField
                    DataField="Fax"
                    HeaderText="Fax" />

                <asp:BoundField
                    DataField="Website"
                    HeaderText="Website" />

                <asp:BoundField
                    DataField="CreatedDate"
                    HeaderText="Created Date"
                    DataFormatString="{0:dd-MMM-yyyy hh:mm tt}" />

            </Columns>

        </asp:GridView>

        <a href="Dashboard2.aspx" class="back-btn">
            ← Back to Dashboard
        </a>

    </div>

</form>

</body>
</html>