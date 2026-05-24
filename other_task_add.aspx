<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="other_task_add.aspx.vb" Inherits="appro_kpi.other_task_add" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
        </div>
        <asp:AdRotator ID="AdRotator1" runat="server" />
        <asp:DataList ID="DataList1" runat="server" BackColor="LightGoldenrodYellow" BorderColor="Tan" BorderWidth="1px" CellPadding="2" DataSourceID="dsUsers" ForeColor="Black">
            <AlternatingItemStyle BackColor="PaleGoldenrod" />
            <FooterStyle BackColor="Tan" />
            <HeaderStyle BackColor="Tan" Font-Bold="True" />
            <ItemTemplate>
                UserLoginID:
                <asp:Label ID="UserLoginIDLabel" runat="server" Text='<%# Eval("UserLoginID") %>' />
                &nbsp;UserName:
                <asp:Label ID="UserNameLabel" runat="server" Text='<%# Eval("UserName") %>' />
                &nbsp;Dropped:
                <asp:Label ID="DroppedLabel" runat="server" Text='<%# Eval("Dropped") %>' />
            </ItemTemplate>
            <SelectedItemStyle BackColor="DarkSlateBlue" ForeColor="GhostWhite" />
        </asp:DataList>
        <asp:SqlDataSource ID="dsUsers" runat="server" ConnectionString="<%$ ConnectionStrings:cnLocal_dedupe %>" SelectCommand="SELECT [UserLoginID], [UserName], [Dropped] FROM [USERS]"></asp:SqlDataSource>
    </form>
</body>
</html>
