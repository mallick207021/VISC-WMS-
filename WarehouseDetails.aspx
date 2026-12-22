<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WarehouseDetails.aspx.cs" Inherits="Myproj.WarehouseDetails" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Warehouse Details</title>

    <style>
        body { font-family: Arial; background:#f4f6f9; }
        .container { width:700px; margin:40px auto; background:#fff; padding:20px; border-radius:10px; }

        table { width:100%; border-collapse:collapse; }
        th { background:black; color:#fff; padding:10px; }
        td { padding:8px; border-bottom:1px solid #ddd; }

        .btn {
            margin-top: 15px;
            padding: 10px;
            background: #28a745;
            color: white;
            border: none;
        }
    </style>

</head>

<a href="Dashboard.aspx" title="Home" style="position:fixed;top:10px;right:14px;z-index:9999;background:#0d6efd;color:#fff;width:34px;height:34px;line-height:34px;text-align:center;border-radius:50%;text-decoration:none;font-size:18px;box-shadow:0 2px 6px rgba(0,0,0,.35);">&#8962;</a>
<form runat="server">

<div class="container">

<h2>Warehouse Details</h2>

<asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false">

    <Columns>
        <asp:BoundField DataField="Id" HeaderText="ID" />
        <asp:BoundField DataField="Name" HeaderText="Name" />
        <asp:BoundField DataField="Location" HeaderText="Location" />
        <asp:BoundField DataField="Manager" HeaderText="Manager" />
    </Columns>

</asp:GridView>

<asp:Button ID="btnBack" runat="server" Text="Add New Warehouse"
    CssClass="btn" PostBackUrl="WarehouseEntry.aspx" />

</div>

</form>
</body>
</html>