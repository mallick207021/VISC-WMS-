<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Dashboard2.aspx.cs" Inherits="Myproj.Dashboard2" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Home</title>

    <style>
        body {
            margin: 0;
            font-family: Segoe UI;
            background: #e9edf2;
        }

        
        .header {
            background: #2c3e50;
            color: white;
            padding: 12px 20px;
            font-size: 18px;
            font-weight: 600;
            align-items: center;
            align-content: center;
            text-align: center;
        }

        .main {
            padding: 1px;
        }

        
        .panel {
            background: #ffffff;
            border: 1px solid #cfd6dd;
            border-radius: 6px;
            padding: 15px;
            margin-bottom: 15px;
        }

        .panel-title {
            font-weight: 600;
            margin-bottom: 10px;
            color: #2c3e50;
        }

        /* GRID LAYOUT */
        .form-grid {
            display: grid;
            grid-template-columns: 1fr 1fr 1fr 1fr auto auto;
            gap: 10px;
            align-items: end;
        }

        label {
            font-size: 13px;
            font-weight: 600;
            color: #444;
        }

        input, select {
            width: 100%;
            padding: 6px;
            border: 1px solid #cfd6dd;
            border-radius: 4px;
            font-size: 13px;
        }

        /* BUTTONS */
        .btn {
            height: 32px;
            padding: 6px 12px;
            border-radius: 4px;
            border: none;
            cursor: pointer;
            font-size: 13px;
            width: 100%;
        }

        .btn-primary {
            background: #0078d7;
            color: white;
        }

        .btn-primary:hover {
            background: #005fa3;
        }

        .btn-success {
            background: #28a745;
            color: white;
        }

        .btn-success:hover {
            background: #1e7e34;
        }

        /* GRIDVIEW */
        .grid {
            width: 100%;
            border-collapse: collapse;
            font-size: 13px;
        }

        .grid th {
            background: grey;
            border: 1px solid #cfd6dd;
            padding: 8px;
            text-align: left;
        }

        .grid td {
            border: 1px solid #cfd6dd;
            padding: 6px;
        }

        .grid tr:nth-child(even) {
            background: #fafafa;
        }

        .grid tr:hover {
            background: #e6f2ff;
        }

    </style>
</head>

<a href="Dashboard.aspx" title="Home" style="position:fixed;top:10px;right:14px;z-index:9999;background:#0d6efd;color:#fff;width:34px;height:34px;line-height:34px;text-align:center;border-radius:50%;text-decoration:none;font-size:18px;box-shadow:0 2px 6px rgba(0,0,0,.35);">&#8962;</a>
    <a href="Logout.aspx" title="Logout" style="position:fixed;top:10px;right:56px;z-index:9999;background:#dc3545;color:#fff;width:34px;height:34px;line-height:34px;text-align:center;border-radius:50%;text-decoration:none;font-size:16px;box-shadow:0 2px 6px rgba(0,0,0,.35);">&#128682;</a>

<form runat="server">

    <!-- HEADER -->
    <div class="header">
        Inventory&nbsp; View</div>

    <div class="main">

        
        <div class="panel">
            <div class="panel-title">Filters</div>

            <div class="form-grid">

                <div>
                    <label>From Date</label>
                    <asp:TextBox ID="txtFrom" runat="server" TextMode="Date"></asp:TextBox>
                </div>

                <div>
                    <label>To Date</label>
                    <asp:TextBox ID="txtTo" runat="server" TextMode="Date"></asp:TextBox>
                </div>

                <div>
                    <label>Product</label>
                    <asp:DropDownList ID="ddlProduct" runat="server"></asp:DropDownList>
                </div>

                <div>
                    <label>Warehouse</label>
                    <asp:DropDownList ID="ddlWarehouse" runat="server"></asp:DropDownList>
                </div>

                <div>
                    <asp:Button ID="btnSearch" runat="server"
                        Text="Search"
                        CssClass="btn btn-primary"
                        OnClick="btnSearch_Click" />
                </div>

                <div>
                    <asp:Button ID="btnPublish" runat="server" 
                        Text="Publish"
                        CssClass="btn btn-success"
                        OnClick="btnPublish_Click" />
                </div>

            </div>
        </div>

        <div class="panel">
            <div class="panel-title">Itemst</div>

            <asp:GridView ID="GridView1" runat="server"
                CssClass="grid"
                AutoGenerateColumns="true">
            </asp:GridView>

        </div>

    </div>

</form>

</body>
</html>