<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Warehouse.aspx.cs" Inherits="Myproj.Warehouse" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Warehouse</title>

    <style>
        body { font-family: Arial; background:#f4f6f9; }
        .container { width:500px; margin:40px auto; background:#fff; padding:20px; border-radius:10px; }
        input { width:100%; padding:8px; margin:5px 0; }
        .btn { background:#007bff; color:#fff; padding:10px; border:none; width:100%; }
        table { width:100%; margin-top:20px; border-collapse:collapse; }
        th { background:#007bff; color:#fff; padding:8px; }
        td { padding:6px; border-bottom:1px solid #ddd; }
    </style>

</head>

<a href="Dashboard.aspx" title="Home" style="position:fixed;top:10px;right:14px;z-index:9999;background:#0d6efd;color:#fff;width:34px;height:34px;line-height:34px;text-align:center;border-radius:50%;text-decoration:none;font-size:18px;box-shadow:0 2px 6px rgba(0,0,0,.35);">&#8962;</a>
<form runat="server">
    <a href="Logout.aspx" title="Logout" style="position:fixed;top:10px;right:56px;z-index:9999;background:#dc3545;color:#fff;width:34px;height:34px;line-height:34px;text-align:center;border-radius:50%;text-decoration:none;font-size:16px;box-shadow:0 2px 6px rgba(0,0,0,.35);">&#128682;</a>



<div class="container">

<h2>Warehouse</h2>

<asp:TextBox ID="txtName" runat="server" placeholder="Warehouse Name"></asp:TextBox>
<asp:TextBox ID="txtLocation" runat="server" placeholder="Location"></asp:TextBox>
<asp:TextBox ID="txtManager" runat="server" placeholder="Manager"></asp:TextBox>

<asp:Button ID="btnAdd" runat="server" Text="Add Warehouse" CssClass="btn" OnClick="btnAdd_Click" />

<asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false"
    DataKeyNames="Id"
    OnRowDeleting="GridView1_RowDeleting">

    <Columns>
        <asp:BoundField DataField="Id" HeaderText="ID" />
        <asp:BoundField DataField="Name" HeaderText="Name" />
        <asp:BoundField DataField="Location" HeaderText="Location" />
        <asp:BoundField DataField="Manager" HeaderText="Manager" />
        <asp:CommandField ShowDeleteButton="true" />
    </Columns>

</asp:GridView>

</div>

</form>
</body>
</html>