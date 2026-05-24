<%@ Page Language="vb" MasterPageFile="~/Site.Master" AutoEventWireup="false" CodeBehind="bve.aspx.vb" Inherits="appro_kpi.bve" %>

<script runat="server">

</script>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <%--    <title>Users Entry Form</title>--%>
    <style type="text/css">
        .auto-style47 {
            width: 103px;
            font-size: 11px;
            text-align: right;
            font-family: Segoe UI, Arial, sans-serif;
        }

        .auto-style49 {
            width: 88px;
            text-align: right;
        }

        .auto-style50 {
            width: 82%;
            font-size: 11px;
        }

        .auto-style51 {
            width: 156px;
        }

        .auto-style53 {
            width: 88px;
            text-align: right;
            font-size: 11px;
        }

        .auto-style56 {
            text-align: left;
        }

        .auto-style57 {
            width: 103px;
            font-size: 11px;
            text-align: right;
            height: 32px;
        }

        .auto-style58 {
            text-align: left;
            height: 32px;
        }

        .auto-style59 {
            width: 156px;
            height: 32px;
        }

        .auto-style66 {
            margin-left: 80px;
        }

        .users-frame {
            width: 70%;
            border: 1px solid #BFBFBF;
            padding: 5px;
            margin-bottom: 15px;
            background-color: #FAFAFA;
            border-radius: 6px;
            box-shadow: 0 1px 4px rgba(0, 0, 0, 0.08);
        }

        .users-frame-title {
            font-size: 16px;
            font-weight: bold;
            color: #2A6EB2;
            padding: 0 8px;
        }

        .form-input {
            width: 100%;
            height: 24px;
            box-sizing: border-box;
            font-size: 11px;
            color: #CC3300;
            font-family: Segoe UI, Arial, sans-serif;
            padding: 2px 4px;
        }

        .form-readonly {
            width: 100%;
            height: 24px;
            box-sizing: border-box;
            font-size: 11px;
            color: #808080;
            background-color: #CCCCCC;
            border: 1px solid #C0C0C0;
            font-family: Segoe UI, Arial, sans-serif;
            padding: 2px 4px;
        }

        select.form-input,
        input.form-input,
        textarea.form-input {
            font-size: 11px;
            font-family: Segoe UI, Arial, sans-serif;
        }

        .action-btn {
            min-width: 100px;
            height: 30px;
            padding: 0 14px;
            border: 1px solid #9AA7B4;
            border-radius: 4px;
            background: linear-gradient(#FFFFFF, #E9EEF4);
            color: #1F1F1F;
            font-size: 11px;
            font-family: Segoe UI, Arial, sans-serif;
            cursor: pointer;
            box-shadow: 0 1px 2px rgba(0, 0, 0, 0.08);
        }

            .action-btn:hover {
                background: linear-gradient(#F8FBFF, #DCE8F5);
                border-color: #6C8FB1;
            }

            .action-btn:active {
                background: linear-gradient(#DCE8F5, #F8FBFF);
            }

        .action-btn-primary {
            color: #005BCE;
            font-weight: bold;
        }

        .action-btn-accent {
            color: #7A1F1F;
            font-weight: bold;
        }

        .gridview {
            width: 100%;
            table-layout: fixed;
        }

            .gridview th,
            .gridview td {
                white-space: nowrap;
                overflow: hidden;
                text-overflow: ellipsis;
                vertical-align: middle;
                padding: 1px 4px;
                line-height: 14px;
            }

        .auto-style67 {
            width: 197px;
            margin-left: 80px;
        }

        .auto-style68 {
            margin-left: 200px;
            width: 119px;
        }

        .auto-style69 {
            width: 47%;
        }

        .search-ddl {
            height: 20px;
            width: 105px;
            font-size: 10px;
            color: #666666;
            background-color: #FFFFFF;
            border: 1px solid #BFBFBF;
            padding: 1px 2px;
        }
        .auto-style70 {
            margin-left: 40px;
        }
        .auto-style71 {
            box-sizing: border-box;
            font-size: 11px;
            color: #CC3300;
            font-family: Segoe UI, Arial, sans-serif;
            padding: 2px 4px;
        }
    </style>

  
    <table class="auto-style69">
        <tr>
            <td class="auto-style67">
                <asp:DropDownList ID="ddSource_search" runat="server" CssClass="form-input search-ddl" AutoPostBack="True"></asp:DropDownList>
            </td>
            <td style="margin-left: 40px">
                <asp:DropDownList ID="ddLegalType_search" runat="server" CssClass="form-input search-ddl" AutoPostBack="True">
                </asp:DropDownList>
            </td>
            <td style="margin-left: 40px">
                <asp:DropDownList ID="ddTL_Status_search" runat="server" CssClass="form-input search-ddl" AutoPostBack="True">
                </asp:DropDownList>
            </td>
            <td style="margin-left: 40px">&nbsp;</td>
            <td style="margin-left: 40px">
                <asp:DropDownList ID="ddActivity_eng_search" runat="server" placeholder = "Activity eng search" CssClass="form-input search-ddl" AutoPostBack="True">
                </asp:DropDownList>
            </td>
            <td style="margin-left: 40px">
                <asp:DropDownList ID="ddEconomicDept_search" runat="server"  CssClass="form-input search-ddl" AutoPostBack="True"></asp:DropDownList>
            </td>
            <td class="auto-style66">
                <asp:TextBox ID="name_eng_search" runat="server" Width="100px" Height="20px" placeholder = "name_eng search" CssClass="form-input"></asp:TextBox>
            </td>
            <td class="auto-style66">
                <asp:TextBox ID="name_ara_search" runat="server" Width="100px" Height="20px" placeholder = "name_ara search" CssClass="form-input"></asp:TextBox>
            </td>
            <td class="auto-style66">
                <asp:TextBox ID="licenseNo_search" runat="server" Width="100px" Height="20px" placeholder = "license no search" CssClass="form-input"> </asp:TextBox>
            </td>
            <td class="auto-style68">
                <asp:Button ID="btnApplySearch" runat="server" Text="Search" CssClass="action-btn action-btn-primary" Height="20px" />
            </td>
            <td class="auto-style66">
                <asp:Button ID="btnClearFilter" runat="server" Text="Clear" CssClass="action-btn action-btn-primary" Height="20px" />
            </td>
            <td class="auto-style70">
                <asp:CheckBox ID="chkImm" runat="server" Width="75px" CssClass="form-input" Text="Imm" Checked="true" />
            </td>
            <td>
                <asp:Label ID="lblMessage" runat="server" ForeColor="Green" Height="10px" CssClass="auto-style71" Width="300px" />

            </td>
        </tr>
    </table>
    <asp:GridView ID="GridView1" runat="server"
        CssClass="gridview"
        AllowPaging="True"
        PageSize="40"
        AllowSorting="True"
        CellPadding="0"
        Font-Names="Calibri Light"
        Font-Size="Small"
        ForeColor="#333333"
        Width="100%"
        AutoGenerateSelectButton="True"
        Caption="Users List"
        DataKeyNames="id">
        <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
        <EditRowStyle BackColor="#999999" />
        <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
        <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
        <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
        <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
        <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
        <SortedAscendingCellStyle BackColor="#E9E7E2" />
        <SortedAscendingHeaderStyle BackColor="#506C8C" />
        <SortedDescendingCellStyle BackColor="#FFFDF8" />
        <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
    </asp:GridView>
</asp:Content>
