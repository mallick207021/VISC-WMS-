<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Stock.aspx.cs" Inherits="Myproj.Stock" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Stock</title>

    <style>
        body { font-family: Arial; background:#f4f6f9; }
        .container { width:700px; margin:40px auto; background:#fff; padding:20px; border-radius:10px; }
        select, input { width:100%; padding:8px; margin:5px 0; }
        .btn { background:#ff9800; color:#fff; padding:10px; border:none; width:100%; }
        table { width:100%; margin-top:20px; border-collapse:collapse; }
        th { background:#ff9800; color:#fff; padding:8px; }
        td { padding:6px; border-bottom:1px solid #ddd; }
    </style>

</head>

<a href="Dashboard.aspx" title="Home" style="position:fixed;top:10px;right:14px;z-index:9999;background:#0d6efd;color:#fff;width:34px;height:34px;line-height:34px;text-align:center;border-radius:50%;text-decoration:none;font-size:18px;box-shadow:0 2px 6px rgba(0,0,0,.35);">&#8962;</a>
<form runat="server">

<div class="container">

<h2>Stock Entry</h2>

<asp:DropDownList ID="ddlProduct" runat="server"></asp:DropDownList>
<asp:DropDownList ID="ddlWarehouse" runat="server"></asp:DropDownList>

<asp:TextBox ID="txtQty" runat="server" placeholder="Quantity"></asp:TextBox>
<asp:TextBox ID="txtProdDate" runat="server" placeholder="Production Date (yyyy-mm-dd)"></asp:TextBox>
<asp:TextBox ID="txtExpDate" runat="server" placeholder="Expiry Date (yyyy-mm-dd)"></asp:TextBox>

<asp:Button ID="btnAdd" runat="server" Text="Add Stock" CssClass="btn" OnClick="btnAdd_Click" />

<asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false">

    <Columns>
        <asp:BoundField DataField="ProductName" HeaderText="Product" />
        <asp:BoundField DataField="WarehouseName" HeaderText="Warehouse" />
        <asp:BoundField DataField="Quantity" HeaderText="Qty" />
        <asp:BoundField DataField="ProductionDate" HeaderText="Production" />
        <asp:BoundField DataField="ExpiryDate" HeaderText="Expiry" />
        <asp:BoundField DataField="EntryDate" HeaderText="Entry" />
    </Columns>

</asp:GridView>

</div>

</form>
</body>
</html>