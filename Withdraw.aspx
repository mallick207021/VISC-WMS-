<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Withdraw.aspx.cs" Inherits="Myproj.Withdraw" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Withdraw Product</title>

    <style>
        body {
            font-family: 'Segoe UI';
            background: #eef2f7;
            margin: 0;
        }

        .header {
            background: #1f2d3d;
            color: white;
            padding: 15px;
            font-size: 20px;
        }

        .container {
            width: 500px;
            margin: 40px auto;
            background: white;
            padding: 25px;
            border-radius: 10px;
            box-shadow: 0 5px 15px rgba(0,0,0,0.1);
        }

        label {
            font-weight: 600;
        }

        input, select {
            width: 100%;
            padding: 10px;
            margin-top: 5px;
            margin-bottom: 15px;
            border-radius: 5px;
            border: 1px solid #ccc;
        }

        .btn {
            width: 100%;
            padding: 12px;
            border: none;
            background: #dc3545;
            color: white;
            font-weight: bold;
            border-radius: 5px;
            cursor: pointer;
        }

        .btn:hover {
            background: #c82333;
        }

        .success {
            color: green;
            font-weight: bold;
        }

        .error {
            color: red;
            font-weight: bold;
        }
    </style>
</head>

<a href="Dashboard.aspx" title="Home" style="position:fixed;top:10px;right:14px;z-index:9999;background:#0d6efd;color:#fff;width:34px;height:34px;line-height:34px;text-align:center;border-radius:50%;text-decoration:none;font-size:18px;box-shadow:0 2px 6px rgba(0,0,0,.35);">&#8962;</a>

<form runat="server">

<div class="header">
    🔻 Withdraw Product
</div>

<div class="container">

    <label>Product</label>
    <asp:DropDownList ID="ddlProduct" runat="server"></asp:DropDownList>

    <div>
    <label>Client</label>
    <asp:DropDownList ID="ddlClient" runat="server"></asp:DropDownList>
</div>

    <label>Warehouse</label>
    <asp:DropDownList ID="ddlWarehouse" runat="server"></asp:DropDownList>

    <label>Quantity</label>
    <asp:TextBox ID="txtQty" runat="server" TextMode="Number"></asp:TextBox>

    <asp:Button ID="btnWithdraw" runat="server" Text="Withdraw" CssClass="btn" OnClick="btnWithdraw_Click" />

    <br />
    <asp:Label ID="lblMsg" runat="server"></asp:Label>

</div>

</form>

</body>
</html>