<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Picklist.aspx.cs" Inherits="Myproj.Picklist" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Picklist</title>

    <style>
        body {
            font-family: Segoe UI;
            background: #f4f6f9;
            padding: 20px;
        }

        .box {
            background: white;
            padding: 20px;
            border-radius: 10px;
            width: 600px;
            margin: auto;
        }

        input, select {
            width: 100%;
            padding: 8px;
            margin: 10px 0;
        }

        .btn {
            padding: 10px;
            background: #007bff;
            color: white;
            border: none;
            width: 100%;
        }

        .grid {
            margin-top: 20px;
            width: 100%;
            border-collapse: collapse;
        }

        .grid th {
            background: #007bff;
            color: white;
            padding: 8px;
        }

        .grid td {
            padding: 8px;
            border: 1px solid #ddd;
        }
    </style>
</head>

<a href="Dashboard.aspx" title="Home" style="position:fixed;top:10px;right:14px;z-index:9999;background:#0d6efd;color:#fff;width:34px;height:34px;line-height:34px;text-align:center;border-radius:50%;text-decoration:none;font-size:18px;box-shadow:0 2px 6px rgba(0,0,0,.35);">&#8962;</a><a href="Logout.aspx" title="Logout" style="position:fixed;top:10px;right:56px;z-index:9999;background:#dc3545;color:#fff;width:34px;height:34px;line-height:34px;text-align:center;border-radius:50%;text-decoration:none;font-size:16px;box-shadow:0 2px 6px rgba(0,0,0,.35);">&#128682;</a>
<form runat="server">

<div class="box">
    <h2>Picklist (FIFO)</h2>

    
    <asp:DropDownList ID="ddlProduct" runat="server"></asp:DropDownList>

    <!-- Required Qty -->
    <asp:TextBox ID="txtQty" runat="server" placeholder="Enter Required Quantity"></asp:TextBox>

    <!-- Button -->
    <asp:Button ID="btnGenerate" runat="server" Text="Generate Picklist"
        CssClass="btn" OnClick="btnGenerate_Click" />

    <!-- Grid -->
    <asp:GridView ID="GridView1" runat="server" CssClass="grid" AutoGenerateColumns="true"></asp:GridView>

</div>

</form>
</body>
</html>