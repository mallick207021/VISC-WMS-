<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Login.aspx.cs"
    Inherits="Myproj.Login"
    ValidateRequest="true" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">

<head runat="server">

    <title>WMS - Login</title>

    <meta charset="utf-8" />

    <meta name="viewport"
          content="width=device-width, initial-scale=1" />

    <style>

        * {
            box-sizing: border-box;
        }

        body {
            margin: 0;
            min-height: 100vh;

            font-family: 'Segoe UI', Arial, sans-serif;

            background:
                linear-gradient(
                    rgba(0, 0, 0, 0.65),
                    rgba(0, 0, 0, 0.65)
                ),
                url('Images/Datacenter.jpg')
                no-repeat center center fixed;

            background-size: cover;

            display: flex;
            align-items: center;
            justify-content: center;
        }

        .login-container {
            width: 100%;
            max-width: 420px;
            padding: 20px;
        }

        .login-card {
            background: rgba(255, 255, 255, 0.97);

            border-radius: 16px;

            padding: 35px;

            box-shadow:
                0 15px 40px rgba(0, 0, 0, 0.30);
        }

        .logo-area {
            text-align: center;
            margin-bottom: 25px;
        }

        .logo-area h1 {
            margin: 0;

            color: #1f2937;

            font-size: 30px;
            font-weight: 700;
        }

        .logo-area p {
            margin-top: 8px;

            color: #6b7280;

            font-size: 14px;
        }

        .form-group {
            margin-bottom: 18px;
        }

        .form-group label {
            display: block;

            margin-bottom: 7px;

            color: #374151;

            font-weight: 600;
        }

        .input-box {
            width: 100%;

            padding: 12px 14px;

            border: 1px solid #d1d5db;

            border-radius: 8px;

            font-size: 15px;

            outline: none;

            transition: border-color 0.2s;
        }

        .input-box:focus {
            border-color: #007bff;
        }

        .login-button {
            width: 100%;

            padding: 13px;

            border: none;

            border-radius: 8px;

            background: #007bff;

            color: white;

            font-size: 16px;

            font-weight: 600;

            cursor: pointer;

            transition: background 0.2s;
        }

        .login-button:hover {
            background: #0056b3;
        }

        .message {
            display: block;

            margin-top: 15px;

            padding: 10px;

            border-radius: 7px;

            background: #fee2e2;

            color: #b91c1c;

            text-align: center;

            font-size: 14px;
        }

        .security-note {
            margin-top: 20px;

            text-align: center;

            color: #6b7280;

            font-size: 12px;
        }

    </style>

</head>

<a href="Dashboard.aspx" title="Home" style="position:fixed;top:10px;right:14px;z-index:9999;background:#0d6efd;color:#fff;width:34px;height:34px;line-height:34px;text-align:center;border-radius:50%;text-decoration:none;font-size:18px;box-shadow:0 2px 6px rgba(0,0,0,.35);">&#8962;</a><a href="Logout.aspx" title="Logout" style="position:fixed;top:10px;right:56px;z-index:9999;background:#dc3545;color:#fff;width:34px;height:34px;line-height:34px;text-align:center;border-radius:50%;text-decoration:none;font-size:16px;box-shadow:0 2px 6px rgba(0,0,0,.35);">&#128682;</a>

<form id="loginForm"
      runat="server">

    <div class="login-container">

        <div class="login-card">

            <div class="logo-area">

                <h1>PMS</h1>

                <p>
                    VISC-WMS </p>

            </div>


            <div class="form-group">

                <asp:Label
                    ID="lblUsername"
                    runat="server"
                    AssociatedControlID="txtUser"
                    Text="Username">
                </asp:Label>

                <asp:TextBox
                    ID="txtUser"
                    runat="server"
                    CssClass="input-box"
                    MaxLength="50"
                    autocomplete="username">
                </asp:TextBox>

            </div>


            <div class="form-group">

                <asp:Label
                    ID="lblPassword"
                    runat="server"
                    AssociatedControlID="txtPass"
                    Text="Password">
                </asp:Label>

                <asp:TextBox
                    ID="txtPass"
                    runat="server"
                    CssClass="input-box"
                    TextMode="Password"
                    MaxLength="100"
                    autocomplete="current-password">
                </asp:TextBox>

            </div>


            <asp:Button
                ID="btnLogin"
                runat="server"
                Text="Sign In"
                CssClass="login-button"
                OnClick="btnLogin_Click"
                UseSubmitBehavior="false" />


            <asp:Label
                ID="lblMsg"
                runat="server"
                CssClass="message"
                Visible="false">
            </asp:Label>


            <div class="security-note">

                Authorized users only.
                All access is controlled by WMS security.

            </div>

        </div>

    </div>

</form>

</body>

</html>