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

<body>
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