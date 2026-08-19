<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="Myproj.Dashboard" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <title>Dash-board</title>
    
    <style>
        body {
            font-family: Arial;
            background: #f4f6f9;
                        background: linear-gradient(rgba(0,0,0,0.55), rgba(0,0,0,0.55)),
            url('../Images/Data.jpg') no-repeat center center fixed;
background-size: cover;
        }

        h1 {
            text-align: center;
            margin-top: -7px;
            background-color: lightpink;

        }

        .grid {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 90px;
            padding: 30px;
        }

        .card {
            background: grey;
            padding: 25px;
            border-radius: 12px;
            text-align: center;
            cursor: pointer;
            transition: 0.3s;
            animation: fadeUp 0.4s ease;
        }

        .card:hover {
            transform: translateY(-10px);
            box-shadow: 0 10px 20px rgba(0,0,0,0.2);
        }

        .card h3 {
            margin: 10px 0;
        }

        @keyframes fadeUp {
            from {opacity:0; transform: translateY(30px);}
            to {opacity:1;}
        }
    </style>

</head>

<body>
<form runat="server">

<h1>Viscon Home🚀</h1>

<div class="grid">

    <div class="card" onclick="location.href='ProductDetails.aspx'">
        <h3>📦 Products</h3>
        <p>Manage Products</p>
    </div>

    <div class="card" onclick="location.href='SupplyDetails.aspx'">
        <h3>🏢 Suppliers</h3>
        <p>Supplier Details</p>
    </div>

    <div class="card" onclick="location.href='WarehouseDetails.aspx'">
        <h3>🏭 Warehouses</h3>
        <p>Manage Warehouses</p>
    </div>

    <div class="card" onclick="location.href='StockDetails.aspx'">
        <h3>📊 Stock</h3>
        <p>View Stock</p>
    </div>

    <div class="card" onclick="location.href='TransferDetails.aspx'">
        <h3>⬇️ Transfer Details</h3>
        <p>Transfer Details</p>
    </div>

    <div class="card" onclick="location.href='Withdraw.aspx'">
        <h3>⬆️ Withdraw</h3>
        <p>Outward Entry</p>
    </div>

</div>

</form>
</body>
</html>