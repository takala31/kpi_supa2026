<%@ Page Language="vb" MasterPageFile="~/Site.Master" AutoEventWireup="false" CodeBehind="WebForm1.aspx.vb" Inherits="appro_kpi.WebForm1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
        <div>
            <table class="auto-style1" dir="ltr">
                <tr>
                    <td class="auto-style4" colspan="3">Entry Form</td>
                </tr>
                <tr>
                    <td class="auto-style2">Name</td>
                    <td class="auto-style3">
                        <asp:TextBox ID="TextBox1" runat="server" BorderStyle="Solid" BorderWidth="1px" ForeColor="Red"></asp:TextBox>
                    </td>
                    <td>&nbsp;</td>
                </tr>
                <tr>
                    <td class="auto-style2">Adress</td>
                    <td class="auto-style3">
                        <asp:TextBox ID="TextBox2" runat="server" BorderStyle="Solid" BorderWidth="1px" ForeColor="Red"></asp:TextBox>
                    </td>
                    <td>&nbsp;</td>
                </tr>
                <tr>
                    <td class="auto-style2">Mobile;</td>
                    <td class="auto-style3">
                        <asp:TextBox ID="TextBox3" runat="server" BorderStyle="Solid" BorderWidth="1px" ForeColor="Red"></asp:TextBox>
                    </td>
                    <td>&nbsp;</td>
                </tr>
                <tr>
                    <td class="auto-style2">CreatedOn</td>
                    <td class="auto-style3">
                        <asp:TextBox ID="TextBox4" runat="server" BorderStyle="Solid" BorderWidth="1px" ForeColor="Red"></asp:TextBox>
                    </td>
                    <td>&nbsp;</td>
                </tr>
                <tr>
                    <td class="auto-style2">CreatedBy</td>
                    <td class="auto-style3">
                        <asp:TextBox ID="TextBox5" runat="server" BorderStyle="Solid" BorderWidth="1px" ForeColor="Red"></asp:TextBox>
                    </td>
                    <td>
                        <asp:Button ID="Users" runat="server" Text="Users Form" />
                    </td>
                </tr>
            </table>
        </div>
 </asp:Content>
