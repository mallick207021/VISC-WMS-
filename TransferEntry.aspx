<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TransferEntry.aspx.cs" Inherits="Myproj.TransferEntry" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Transfer Entry</title>

    <style>
        body { font-family: Arial; background:#f4f6f9; }

        
        .container { width:500px; margin:40px auto; background:#fff; padding:20px; border-radius:10px; }
        select, input { width:100%; padding:8px; margin:8px 0; }
        .btn { background:#007bff; color:#fff; padding:10px; border:none; width:100%; }

body {
    background: #f4f6f9;
    background: linear-gradient(rgba(0,0,0,0.55), rgba(0,0,0,0.55)), url('../Images/Data.jpg') no-repeat center center fixed;
    background-size: cover;
}
    </style>
</head>

<a href="Dashboard.aspx" title="Home" style="position:fixed;top:10px;right:14px;z-index:9999;background:#0d6efd;color:#fff;width:34px;height:34px;line-height:34px;text-align:center;border-radius:50%;text-decoration:none;font-size:18px;box-shadow:0 2px 6px rgba(0,0,0,.35);">&#8962;</a>
<form runat="server">

<div class="container">

<h2>Transfer Stock</h2>

<asp:DropDownList ID="ddlSource" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlSource_SelectedIndexChanged"></asp:DropDownList>
<asp:DropDownList ID="ddlDestination" runat="server"></asp:DropDownList>
<asp:DropDownList ID="ddlProduct" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlProduct_SelectedIndexChanged"></asp:DropDownList>
<asp:DropDownList ID="ddlStock" runat="server"></asp:DropDownList>

<asp:TextBox ID="txtQty" runat="server" TextMode="Number" placeholder="Quantity"></asp:TextBox>

<asp:Button ID="btnTransfer" runat="server" Text="Transfer" CssClass="btn" OnClick="btnTransfer_Click" />

</div>

</form>
</body>
</html>