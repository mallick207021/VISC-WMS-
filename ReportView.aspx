<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ReportView.aspx.cs" Inherits="Myproj.ReportView" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Report View</title>

    <style>
        body {
            margin: 0;
            font-family: "Segoe UI", Tahoma;
            background: #eef1f5;
        }

        /* 🔥 TOP HEADER (ERP STYLE) */
        .header {
            background: linear-gradient(90deg, #2f3e4e, #1c2733);
            color: white;
            padding: 14px 25px;
            font-size: 20px;
            font-weight: 600;
            letter-spacing: 0.5px;
            box-shadow: 0 2px 6px rgba(0,0,0,0.2);
        }

        /* MAIN CONTAINER */
        .container {
            padding: 20px;
        }

        /* CARD STYLE */
        .card {
            background: white;
            border-radius: 8px;
            padding: 15px;
            box-shadow: 0 3px 8px rgba(0,0,0,0.08);
        }

        /* TITLE */
        .title {
            font-size: 18px;
            font-weight: 600;
            margin-bottom: 15px;
            color: #333;
        }

        /* GRIDVIEW STYLE */
        .grid {
            width: 100%;
            border-collapse: collapse;
            font-size: 14px;
        }

        .grid th {
            background: #2f3e4e;
            color: white;
            padding: 10px;
            text-align: left;
            border-right: 1px solid #44596e;
        }

        .grid td {
            padding: 10px;
            border-bottom: 1px solid #ddd;
            color: #333;
        }

        .grid tr:nth-child(even) {
            background: #f7f9fb;
        }

        .grid tr:hover {
            background: #e6f0ff;
        }

        /* STATUS BADGE */
        .badge {
            padding: 4px 8px;
            border-radius: 5px;
            font-size: 12px;
            font-weight: bold;
        }

        .in-stock {
            background: #d4edda;
            color: #155724;
        }

        .out-stock {
            background: #f8d7da;
            color: #721c24;
        }

        /* BUTTON (optional future use) */
        .btn {
            padding: 8px 14px;
            border: none;
            border-radius: 6px;
            cursor: pointer;
            background: #007bff;
            color: white;
            transition: 0.3s;
        }

        .btn:hover {
            background: #0056b3;
        }

    </style>
</head>

<a href="Dashboard.aspx" title="Home" style="position:fixed;top:10px;right:14px;z-index:9999;background:#0d6efd;color:#fff;width:34px;height:34px;line-height:34px;text-align:center;border-radius:50%;text-decoration:none;font-size:18px;box-shadow:0 2px 6px rgba(0,0,0,.35);">&#8962;</a>

<form runat="server">

    <!-- 🔥 HEADER -->
    <div class="header">
        📊 Inventory ERP - Published Report
    </div>

    <div class="container">

        <div class="card">

            <div class="title">
                📦 Stock Report Details
            </div>

            <!-- 🔥 GRID -->
            <asp:GridView ID="GridView1" runat="server" CssClass="grid" AutoGenerateColumns="true">
            </asp:GridView>

        </div>

    </div>

</form>

</body>
</html>