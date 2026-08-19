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

<body>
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