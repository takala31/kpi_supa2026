<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="LoginPage3.aspx.vb" Inherits="appro_kpi.LoginPage3" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login</title>
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link rel="stylesheet" type="text/css" href="<%= ResolveUrl("~/Content/Site.css?v=2") %>" />
<%--    <style type="text/css">
        body.login-page { background: red !important; }
    </style>--%>
</head>
<body class="login-page">
    <form id="form1" runat="server" class="login-card">
        <div class="login-header">
            <h1 class="login-title">Sign in</h1>
            <p class="login-subtitle">Use your account to continue</p>
        </div>

        <div class="login-field">
            <asp:Label ID="lblUsername" runat="server" AssociatedControlID="txtUsername" CssClass="login-label" Text="User name" />
            <asp:TextBox ID="txtUsername" runat="server" CssClass="login-input" />
            <%--<asp:RequiredFieldValidator ID="rfvUsername" runat="server" ControlToValidate="txtUsername" ErrorMessage="User name is required." Display="Dynamic" CssClass="login-validation" />--%>
        </div>

        <div class="login-field">
            <asp:Label ID="lblPassword" runat="server" AssociatedControlID="txtPassword" CssClass="login-label" Text="Password" />
            <asp:TextBox ID="txtPassword" runat="server" CssClass="login-input" TextMode="Password" />
            <%--<asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword" ErrorMessage="Password is required." Display="Dynamic" CssClass="login-validation" />--%>
        </div>

        <asp:Button ID="btnLogin" runat="server" CssClass="login-button" Text="Login" OnClick="btnLogin_Click" />
        <asp:Label ID="lblMessage" runat="server" CssClass="login-message" />

        <br />
        <br />
        <br />

        <div class="login-field">
            <asp:Label ID="Label1" runat="server" AssociatedControlID="txtUsername" CssClass="login-label" Text="User name" />
            <asp:DropDownList ID="drpUsers" runat="server" CssClass="login-input" AutoPostBack="True"> </asp:DropDownList>
            <asp:Button ID="Button1" runat="server" Text="Pick user" />
        </div>
    </form>
</body>
</html>


<style>
    body {
        text-align: center;
        margin-top: 10rem;
        padding-bottom: 10px;
    }

    form {
        border: solid;
        border-color: mediumpurple;
        margin-left: 35%;
        margin-right: 35%;
        padding-bottom: 40px;
    }

    div {
        padding: 5px;
    }
    .btn-login {
        margin-left: 15%;
    }

    .btn-cancel {
        margin-left: 10px;
    }

    .checkbox {
        margin-left: 20%;
        font-size: 1.5rem;
    }

    #Label1 {
        margin-left: 12%;
    }
</style>
