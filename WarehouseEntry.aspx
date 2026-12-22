<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WarehouseEntry.aspx.cs" Inherits="Myproj.WarehouseEntry" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Warehouse Entry</title>

    <style>
        body { font-family: Arial; background:#f4f6f9; }
        .container { width:500px; margin:40px auto; background:#fff; padding:20px; border-radius:10px; }
        input { width:100%; padding:8px; margin:5px 0; }
        .btn { background:#007bff; color:#fff; padding:10px; border:none; width:100%; }
    </style>

</head>

<a href="Dashboard.aspx" title="Home" style="position:fixed;top:10px;right:14px;z-index:9999;background:#0d6efd;color:#fff;width:34px;height:34px;line-height:34px;text-align:center;border-radius:50%;text-decoration:none;font-size:18px;box-shadow:0 2px 6px rgba(0,0,0,.35);">&#8962;</a>
<form runat="server">

<div class="container">

<h2>Add Warehouse</h2>

<asp:TextBox ID="txtName" runat="server" placeholder="Warehouse Name"></asp:TextBox>
<asp:TextBox ID="txtLocation" runat="server" placeholder="Location"></asp:TextBox>
<asp:TextBox ID="txtManager" runat="server" placeholder="Manager"></asp:TextBox>

<asp:Button ID="btnAdd" runat="server" Text="Add Warehouse" CssClass="btn" OnClick="btnAdd_Click" />

</div>

</form>
</body>
</html>