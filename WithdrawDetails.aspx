<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WithdrawDetails.aspx.cs" Inherits="Myproj.WithdrawDetails" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Withdraw Details</title>

    <style>
        body { font-family: Arial; background:#f4f6f9; }
        .container { width:90%; margin:30px auto; }
        table { width:100%; }
    </style>

</head>

<a href="Dashboard.aspx" title="Home" style="position:fixed;top:10px;right:14px;z-index:9999;background:#0d6efd;color:#fff;width:34px;height:34px;line-height:34px;text-align:center;border-radius:50%;text-decoration:none;font-size:18px;box-shadow:0 2px 6px rgba(0,0,0,.35);">&#8962;</a>
<form runat="server">

<div class="container">

<h2>Withdraw Details</h2>

<asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="true"
    HeaderStyle-BackColor="#dc3545"
    HeaderStyle-ForeColor="White">
</asp:GridView>

</div>

</form>
</body>
</html>