<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="LoginPage.aspx.vb" Inherits="appro_kpi.LoginPage" %>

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
            <asp:RequiredFieldValidator ID="rfvUsername" runat="server" ControlToValidate="txtUsername" ErrorMessage="User name is required." Display="Dynamic" CssClass="login-validation" />
        </div>

        <div class="login-field">
            <asp:Label ID="lblPassword" runat="server" AssociatedControlID="txtPassword" CssClass="login-label" Text="Password" />
            <asp:TextBox ID="txtPassword" runat="server" CssClass="login-input" TextMode="Password" />
            <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword" ErrorMessage="Password is required." Display="Dynamic" CssClass="login-validation" />
        </div>

        <asp:Button ID="btnLogin" runat="server" CssClass="login-button" Text="Login" OnClick="btnLogin_Click" />
        <asp:Label ID="lblMessage" runat="server" CssClass="login-message" />
    </form>
</body>
</html>
