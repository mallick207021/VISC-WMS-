<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WithdrawEntry.aspx.cs" Inherits="Myproj.WithdrawEntry" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Withdraw Entry</title>

    <style>
        body {
            font-family: 'Segoe UI', Tahoma, sans-serif;
            margin: 0;
            padding: 0;

            background: linear-gradient(rgba(0,0,0,0.55), rgba(0,0,0,0.55)),
                        url('../Images/Data.jpg') no-repeat center center fixed;
            background-size: cover;
        }

        /* CONTAINER (GLASS EFFECT) */
        .container {
            width: 100%;
            max-width: 450px;
            margin: 80px auto;

            padding: 30px;
            border-radius: 16px;

            background: rgba(255, 255, 255, 0.1);
            backdrop-filter: blur(12px);

            box-shadow: 0 10px 30px rgba(0,0,0,0.4);
            color: #fff;
        }

        h2 {
            text-align: center;
            margin-bottom: 20px;
            font-weight: 600;
        }

        /* INPUTS */
        select, input {
            width: 100%;
            padding: 12px;
            margin: 10px 0;

            border-radius: 8px;
            border: none;
            outline: none;

            font-size: 14px;

            background: rgba(255,255,255,0.2);
            color: #fff;
        }

        input::placeholder {
            color: #ddd;
        }

        select option {
            color: black;
        }

        /* BUTTON */
        .btn {
            margin-top: 15px;
            padding: 12px;

            background: linear-gradient(90deg, #ff4d4d, #dc3545);
            color: white;

            border: none;
            border-radius: 8px;

            font-size: 15px;
            font-weight: 600;

            cursor: pointer;
            transition: 0.3s;
        }

        .btn:hover {
            background: linear-gradient(90deg, #dc3545, #ff4d4d);
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(220,53,69,0.4);
        }

        /* FOCUS EFFECT */
        select:focus, input:focus {
            border: 1px solid #fff;
            box-shadow: 0 0 8px rgba(255,255,255,0.5);
        }

        /* MESSAGE LABEL */
        .msg {
            text-align: center;
            margin-top: 10px;
            font-weight: bold;
        }

        /* RESPONSIVE */
        @media (max-width: 500px) {
            .container {
                margin: 40px 10px;
                padding: 20px;
            }
        }
    </style>
</head>

<a href="Dashboard.aspx" title="Home" style="position:fixed;top:10px;right:14px;z-index:9999;background:#0d6efd;color:#fff;width:34px;height:34px;line-height:34px;text-align:center;border-radius:50%;text-decoration:none;font-size:18px;box-shadow:0 2px 6px rgba(0,0,0,.35);">&#8962;</a>

<form runat="server">

<div class="container">

    <h2>Withdraw Entry</h2>

    <!-- DROPDOWNS -->
    <asp:DropDownList ID="ddlWarehouse" runat="server"></asp:DropDownList>

    <asp:DropDownList ID="ddlClient" runat="server"></asp:DropDownList>

    <asp:DropDownList ID="ddlProduct" runat="server"></asp:DropDownList>

    <asp:DropDownList ID="ddlStock" runat="server"></asp:DropDownList>

    
    <asp:TextBox ID="txtQty" runat="server" TextMode="Number" placeholder="Enter Quantity"></asp:TextBox>

    
    <asp:Button ID="btnWithdraw" runat="server" Text="Withdraw" CssClass="btn"
        OnClick="btnWithdraw_Click" />

    <!-- MESSAGE -->
    <asp:Label ID="lblMsg" runat="server" CssClass="msg"></asp:Label>

</div>

</form>

</body>
</html>