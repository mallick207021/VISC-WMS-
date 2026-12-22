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
        .auto-style1 {
            position: fixed;
            top: 14px;
            right: 10px;
            z-index: 9999;
            width: 27px;
            height: 28px;
        }
    </style>

</head>
               

<a href="Dashboard.aspx" title="Home" style="background:#0d6efd;color:#fff;line-height:34px;text-align:center;border-radius:50%;text-decoration:none;font-size:18px;box-shadow:0 2px 6px rgba(0,0,0,.35);" class="auto-style1">&#8962;</a>
    <a href="Logout.aspx" title="Logout" style="position:fixed;top:10px;right:56px;z-index:9999;background:#dc3545;color:#fff;width:34px;height:34px;line-height:34px;text-align:center;border-radius:50%;text-decoration:none;font-size:16px;box-shadow:0 2px 6px rgba(0,0,0,.35);">&#128682;</a>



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