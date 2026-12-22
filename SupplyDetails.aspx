<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="SupplierDetails.aspx.cs"
    Inherits="Myproj.SupplierDetails" %>

<!DOCTYPE html>

<html>
<head runat="server">

    <title>Supplier Details</title>

    <style>
        body {
            font-family: 'Segoe UI', Arial, sans-serif;
            background: #f4f6f8;
            margin: 0;
            padding: 30px;
        }

        .container {
            width: 95%;
            max-width: 1100px;
            margin: auto;
            background: white;
            padding: 25px;
            border-radius: 12px;
            box-shadow: 0 8px 25px rgba(0,0,0,.10);
        }

        h2 {
            margin-top: 0;
            color: #1f2937;
        }

        .table {
            width: 100%;
            border-collapse: collapse;
        }

        .table th {
            background: #007bff;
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

    </style>

</head>

<a href="Dashboard.aspx" title="Home" style="position:fixed;top:10px;right:14px;z-index:9999;background:#0d6efd;color:#fff;width:34px;height:34px;line-height:34px;text-align:center;border-radius:50%;text-decoration:none;font-size:18px;box-shadow:0 2px 6px rgba(0,0,0,.35);">&#8962;</a>

<form id="form1" runat="server">

    <div class="container">

        <h2>Supplier Details</h2>

        <asp:GridView
            ID="GridView1"
            runat="server"
            AutoGenerateColumns="False"
            CssClass="table">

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

    </div>

</form>

</body>
</html>