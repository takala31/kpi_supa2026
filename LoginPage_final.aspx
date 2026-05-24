<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="LoginPage_final.aspx.vb" Inherits="appro_kpi.LoginPage_final" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="Label1" runat="server" Text="Login Form" Font-Size="XX-Large" Font-Bold="true" ForeColor="#9900CC"></asp:Label>

        </div>
        <div>
            <asp:Label ID="Label2" runat="server" Text="Username:" Font-Bold="True" Font-Size="Large"></asp:Label>
            <asp:TextBox ID="txtUserName" runat="server" Height="25px" Width="180px"></asp:TextBox>
        </div>
        <div>
            <asp:Label ID="Label3" runat="server" Text="Password: " Font-Bold="True" Font-Size="Large"></asp:Label>
            <asp:TextBox ID="txtPWD" runat="server" TextMode="Password" Width="180px" Height="25px"></asp:TextBox>
        </div>
        <input class="checkbox" type="checkbox" onchange="document.getElementById('txtPWD').type=this.checked? 'text': 'password'" />Show Password
        <div>
            <asp:Button CssClass="btn-login" Font-Size="Large" ID="btnLogin" runat="server" Text="Login" ForeColor="White" BackColor="#33CC33" Height="30px" Width="90px" OnClick="btnLogin_Click" />
            <asp:Button CssClass="btn-cancel" ID="Button2" runat="server" Font-Size="Large" Text="Cancel" ForeColor="White" BackColor="Red" Height="30px" Width="90px" />
            <br />
            <asp:Label ID="lblMessage" runat="server" Text="..."></asp:Label>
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
