<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="StockEntry.aspx.cs" Inherits="Myproj.StockEntry" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Stock Entry</title>

    <style>
        body { font-family: Arial; background:#f4f6f9; }

        .container { width:600px; margin:40px auto; background:#fff; padding:20px; border-radius:10px; }
        select, input { width:100%; padding:8px; margin:5px 0; }
        .btn { background:#28a745; color:#fff; padding:10px; border:none; width:100%; }
    </style>

</head>
               

<body>

<form runat="server">

<div class="container">

<h2>Stock Entry</h2>

<asp:DropDownList ID="ddlProduct" runat="server"></asp:DropDownList>
<asp:DropDownList ID="ddlWarehouse" runat="server"></asp:DropDownList>

<asp:TextBox ID="txtQty" runat="server" placeholder="Quantity"></asp:TextBox>
<asp:TextBox ID="txtProdDate" runat="server" placeholder="Production Date (yyyy-mm-dd)"></asp:TextBox>
<asp:TextBox ID="txtExpDate" runat="server" placeholder="Expiry Date (yyyy-mm-dd)"></asp:TextBox>

<asp:Button ID="btnAdd" runat="server" Text="Add Stock" CssClass="btn" OnClick="btnAdd_Click" />

</div>

</form>
</body>
</html>