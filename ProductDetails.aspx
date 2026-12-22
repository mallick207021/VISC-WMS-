<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ProductDetails.aspx.cs" Inherits="Myproj.ProductDetails" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Product Details</title>

    <style>
        body {
            font-family: 'Segoe UI';
            background: linear-gradient(rgba(0,0,0,0.6), rgba(0,0,0,0.6)),
                        url('../Images/Datacenter.jpg') no-repeat center center fixed;
            background-size: cover;
        }

        .container {
            width: 95%;
            margin: 30px auto;
            background: rgba(255,255,255,0.95);
            padding: 20px;
            border-radius: 12px;
        }

        h2 {
            text-align: center;
            margin-bottom: 20px;
        }

        /* FILTER */
        .filters {
            display: flex;
            gap: 10px;
            margin-bottom: 15px;
        }

        .input {
            padding: 8px;
            border-radius: 6px;
            border: 1px solid #ccc;
        }

        .btn {
            padding: 8px 12px;
            background: #007bff;
            color: white;
            border: none;
            border-radius: 6px;
            cursor: pointer;
        }

        .btn:hover {
            background: #0056b3;
        }

        .btn-danger {
            background: red;
            color: white;
            border: none;
            padding: 5px 8px;
            border-radius: 4px;
            cursor: pointer;
        }

        .btn-danger:hover {
            background: darkred;
        }

        
        .grid {
            width: 100%;
            border-collapse: collapse;
        }

        th {
            background: #007bff;
            color: white;
            padding: 10px;
        }

        td {
            padding: 8px;
            border-bottom: 1px solid #ddd;
            text-align: center;
        }

        tr:hover {
            background: #f1f1f1;
        }
    </style>
</head>

<a href="Dashboard.aspx" title="Home" style="position:fixed;top:10px;right:14px;z-index:9999;background:#0d6efd;color:#fff;width:34px;height:34px;line-height:34px;text-align:center;border-radius:50%;text-decoration:none;font-size:18px;box-shadow:0 2px 6px rgba(0,0,0,.35);">&#8962;</a><a href="Logout.aspx" title="Logout" style="position:fixed;top:10px;right:56px;z-index:9999;background:#dc3545;color:#fff;width:34px;height:34px;line-height:34px;text-align:center;border-radius:50%;text-decoration:none;font-size:16px;box-shadow:0 2px 6px rgba(0,0,0,.35);">&#128682;</a>
    <a href="Logout.aspx" title="Logout" style="position:fixed;top:10px;right:56px;z-index:9999;background:#dc3545;color:#fff;width:34px;height:34px;line-height:34px;text-align:center;border-radius:50%;text-decoration:none;font-size:16px;box-shadow:0 2px 6px rgba(0,0,0,.35);">&#128682;</a>


<form runat="server">

<div class="container">

    <h2>Product List</h2>

    <!-- 🔍 SEARCH -->
    <div class="filters">
        <asp:TextBox ID="txtSearch" runat="server" CssClass="input" placeholder="Search by name"></asp:TextBox>

        <asp:Button ID="btnSearch" runat="server" Text="Search"
            CssClass="btn" OnClick="btnSearch_Click" />

        <asp:Button ID="btnReset" runat="server" Text="Reset"
            CssClass="btn" OnClick="btnReset_Click" />
    </div>

    <!-- 🔥 REPEATER -->
    <asp:Repeater ID="rptProducts" runat="server">
        <HeaderTemplate>
            <table class="grid">
                <tr>
                    <th>ID</th>
                    <th>Name</th>
                    <th>Description</th>
                    <th>Price</th>
                    <th>Action</th>
                </tr>
        </HeaderTemplate>

        <ItemTemplate>
            <tr>
                <td><%# Eval("ProductID") %></td>
                <td><%# Eval("Name") %></td>
                <td><%# Eval("Description") %></td>
                <td><%# Eval("Price") %></td>
                <td>
                    <asp:Button runat="server" Text="Delete"
                        CommandArgument='<%# Eval("ProductID") %>'
                        OnCommand="DeleteProduct"
                        CssClass="btn-danger" />
                </td>
            </tr>
        </ItemTemplate>

        <FooterTemplate>
            </table>
        </FooterTemplate>
    </asp:Repeater>

    <br />

    <asp:Button ID="btnBack" runat="server"
        Text="Add New Product"
        PostBackUrl="ProductEntry.aspx"
        CssClass="btn" />

</div>

</form>
</body>
</html>