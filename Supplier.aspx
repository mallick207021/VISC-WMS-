<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Supplier.aspx.cs" Inherits="Myproj.Supplier" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Supplier</title>

    <style>
    
    body {
        font-family: 'Segoe UI', Tahoma, sans-serif;
        margin: 0;
        padding: 0;
        background: linear-gradient(-45deg, #eef2f7, #f5f7fb, #e9f0ff, #f8fbff);
        background-size: 400% 400%;
        animation: gradientBG 12s ease infinite;

                    background: #f4f6f9;
                        background: linear-gradient(rgba(0,0,0,0.55), rgba(0,0,0,0.55)),
            url('../Images/Data.jpg') no-repeat center center fixed;
background-size: cover;
    }

    /* BACKGROUND ANIMATION */
    @keyframes gradientBG {
        0% { background-position: 0% 50%; }
        50% { background-position: 100% 50%; }
        100% { background-position: 0% 50%; }
    }

    /* ===== FORM CONTAINER ===== */
    .container {
        width: 420px;
        margin: 60px auto;
        background: rgba(255, 255, 255, 0.95);
        padding: 30px;
        border-radius: 16px;
        box-shadow: 0 20px 50px rgba(0,0,0,0.12);
        backdrop-filter: blur(10px);
        animation: fadeUp 0.8s ease;
        transition: transform 0.3s ease;
    }

    .container:hover {
        transform: translateY(-3px);
    }

    @keyframes fadeUp {
        from {
            opacity: 0;
            transform: translateY(25px);
        }
        to {
            opacity: 1;
            transform: translateY(0);
        }
    }

    /* ===== TITLE ===== */
    h2 {
        text-align: center;
        margin-bottom: 20px;
        color: #2c3e50;
        font-size: 26px;
        letter-spacing: 0.5px;
        font-weight: 600;
        position: relative;
    }

    h2::after {
        content: '';
        width: 60px;
        height: 3px;
        background: linear-gradient(90deg, #007bff, #00c6ff);
        display: block;
        margin: 8px auto 0;
        border-radius: 5px;
    }

    /* ===== INPUT FIELDS ===== */
    input {
        width: 100%;
        padding: 12px 14px;
        margin: 10px 0;
        border: 1px solid #e0e6ed;
        border-radius: 10px;
        outline: none;
        font-size: 14px;
        transition: all 0.3s ease;
        background: #f9fbff;
    }

    input:focus {
        border-color: #007bff;
        box-shadow: 0 0 10px rgba(0,123,255,0.2);
        transform: scale(1.02);
        background: #fff;
    }

    /* ===== BUTTON ===== */
    .btn {
        width: 100%;
        padding: 12px;
        margin-top: 10px;
        background: linear-gradient(90deg, #28a745, #1e7e34);
        color: white;
        border: none;
        border-radius: 10px;
        font-size: 15px;
        cursor: pointer;
        transition: all 0.3s ease;
        position: relative;
        overflow: hidden;
    }

    /* BUTTON HOVER GLOW */
    .btn:hover {
        transform: translateY(-2px);
        box-shadow: 0 10px 25px rgba(40,167,69,0.35);
    }

    /* BUTTON CLICK EFFECT */
    .btn:active {
        transform: scale(0.97);
    }

    /* RIPPLE EFFECT */
    .btn::after {
        content: "";
        position: absolute;
        top: 50%;
        left: 50%;
        width: 0;
        height: 0;
        background: rgba(255,255,255,0.4);
        border-radius: 50%;
        transform: translate(-50%, -50%);
        transition: width 0.6s ease, height 0.6s ease;
    }

    .btn:active::after {
        width: 300px;
        height: 300px;
    }

    /* ===== RESPONSIVE ===== */
    @media (max-width: 600px) {
        .container {
            width: 90%;
            margin: 30px auto;
        }
    }
</style>
</head>

<a href="Dashboard.aspx" title="Home" style="position:fixed;top:10px;right:14px;z-index:9999;background:#0d6efd;color:#fff;width:34px;height:34px;line-height:34px;text-align:center;border-radius:50%;text-decoration:none;font-size:18px;box-shadow:0 2px 6px rgba(0,0,0,.35);">&#8962;</a>
<form runat="server">

<div class="container">

<h2>Add Supplier</h2>

<asp:TextBox ID="txtName" runat="server" placeholder="Name"></asp:TextBox>
<asp:TextBox ID="txtEmail" runat="server" placeholder="Email"></asp:TextBox>
<asp:TextBox ID="txtPhone" runat="server" placeholder="Phone Number"></asp:TextBox>
<asp:TextBox ID="txtFax" runat="server" placeholder="Fax"></asp:TextBox>
<asp:TextBox ID="txtWebsite" runat="server" placeholder="Website"></asp:TextBox>

<asp:Button ID="btnAdd" runat="server" Text="Add Supplier" CssClass="btn" OnClick="btnAdd_Click" />

</div>

</form>
</body>
</html>