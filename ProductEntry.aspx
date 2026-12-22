<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ProductEntry.aspx.cs" Inherits="Myproj.ProductEntry" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Add Product</title>

    <style>
        body {
            font-family: 'Segoe UI';
            background: linear-gradient(rgba(0,0,0,0.6), rgba(0,0,0,0.6)),
                        url('../Images/Datacenter.jpg') no-repeat center center fixed;
            background-size: cover;
        }

        .container {
            width: 400px;
            margin: 70px auto;
            background: rgba(255,255,255,0.9);
            padding: 25px;
            border-radius: 12px;
            box-shadow: 0 10px 30px rgba(0,0,0,0.2);
        }

        h2 {
            text-align: center;
            margin-bottom: 20px;
        }

        input {
            width: 100%;
            padding: 10px;
            margin: 10px 0;
            border-radius: 6px;
            border: 1px solid #ccc;
        }

        .btn {
            width: 100%;
            padding: 10px;
            background: #007bff;
            color: white;
            border: none;
            border-radius: 6px;
            cursor: pointer;
        }

        .btn:hover {
            background: #0056b3;
        }
    </style>
</head>

<a href="Dashboard.aspx" title="Home" style="position:fixed;top:10px;right:14px;z-index:9999;background:#0d6efd;color:#fff;width:34px;height:34px;line-height:34px;text-align:center;border-radius:50%;text-decoration:none;font-size:18px;box-shadow:0 2px 6px rgba(0,0,0,.35);">&#8962;</a><a href="Logout.aspx" title="Logout" style="position:fixed;top:10px;right:56px;z-index:9999;background:#dc3545;color:#fff;width:34px;height:34px;line-height:34px;text-align:center;border-radius:50%;text-decoration:none;font-size:16px;box-shadow:0 2px 6px rgba(0,0,0,.35);">&#128682;</a>
<form runat="server">

<div class="container">
    <h2>Add Product</h2>

    <asp:TextBox ID="txtName" runat="server" placeholder="Product Name"></asp:TextBox>
    <asp:TextBox ID="txtDesc" runat="server" placeholder="Description"></asp:TextBox>
    <asp:TextBox ID="txtPrice" runat="server" placeholder="Price"></asp:TextBox>

    <asp:Button ID="btnAdd" runat="server" Text="Add Product"
        CssClass="btn" OnClick="btnAdd_Click" />
</div>

</form>
</body>
</html>