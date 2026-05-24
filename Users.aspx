<%@ Page Language="vb" MasterPageFile="~/Site.Master" AutoEventWireup="false" CodeBehind="Users.aspx.vb" Inherits="appro_kpi.Users" %>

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
            width: 75%;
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
            width: 100%;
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

    <fieldset class="users-frame">
        <legend class="users-frame-title">User Details</legend>

        <table border="1" class="auto-style50">
            <tr>
                <td class="auto-style47">Emp ID</td>
                <td class="auto-style58">
                    <asp:TextBox ID="EmpID" runat="server" Width="100%" TextMode="Number" CssClass="form-input" ReadOnly="True" />
                </td>
                <td class="auto-style59">&nbsp;</td>
                <td class="auto-style47">Windows ID</td>
                <td class="auto-style58">
                    <asp:TextBox ID="WindowsID" runat="server" Width="100%" CssClass="form-input" ReadOnly="True" />
                </td>
                <td></td>
                <td>
                    <asp:Button ID="btnNew" runat="server" Text="    New    " CssClass="action-btn" />
                </td>
            </tr>
            <tr>
                <td class="auto-style57">User Name</td>
                <td class="auto-style58">
                    <asp:TextBox ID="UserName" runat="server" Width="100%" MaxLength="100" CssClass="form-input" />
                </td>
                <td class="auto-style59">&nbsp;</td>
                <td class="auto-style47">UHRS #</td>
                <td class="auto-style58">
                    <asp:TextBox ID="ProfileCode_Full" runat="server" Width="100%" CssClass="form-input" />
                </td>
                <td></td>
                <td>
                    <asp:Button ID="btnSave" runat="server" Text="Save New" OnClick="btnSave_Click" CssClass="action-btn" />
                </td>
            </tr>
            <tr>
                <td class="auto-style47">Door Access</td>
                <td style="margin-left: 80px" class="auto-style56">
                    <asp:TextBox ID="DoorAccess" runat="server" Width="100%" CssClass="form-input" />
                </td>
                <td style="color: #2a6eb2; margin-left: 40px;" class="auto-style51">&nbsp;</td>
                <td class="auto-style47">Gender</td>
                <td class="auto-style56">

                    <asp:DropDownList ID="Sex" runat="server" Width="100%" CssClass="form-input">
                        <asp:ListItem Text="Select" Value="" />
                        <asp:ListItem Text="Male" Value="M" />
                        <asp:ListItem Text="Female" Value="F" />
                    </asp:DropDownList>

                </td>
                <td></td>
                <td>
                    <asp:Button ID="btnUpdate" runat="server" Text="  Update  " OnClick="btnUpdate_Click" CssClass="action-btn" /></td>
            </tr>
            <tr>
                <td class="auto-style47">Email</td>
                <td style="margin-left: 80px" class="auto-style56">
                    <asp:TextBox ID="EmailAddress" runat="server" Width="100%" CssClass="form-input" />
                </td>
                <td style="color: #2a6eb2; margin-left: 40px;" class="auto-style51">&nbsp;</td>
                <td class="auto-style47">Product</td>
                <td class="auto-style56">
                    <asp:DropDownList ID="Product" runat="server" Width="100%" CssClass="form-input"></asp:DropDownList>
                </td>
                <td></td>
                <td>
                    <%--<asp:Button ID="cmdFill" runat="server" Text="Fill Grid &amp; Drp" CssClass="action-btn action-btn-accent" Visible="False" />--%>
                </td>
            </tr>
            <tr>
                <td class="auto-style47">Date of Birth</td>
                <td class="auto-style56">
                    <asp:TextBox ID="dob" runat="server" Width="100%" TextMode="Date" CssClass="form-input" />
                </td>
                <td class="auto-style51">&nbsp;</td>
                <td style="text-align: right;" class="auto-style47">UserLevel</td>
                <td class="auto-style56">
                    <asp:DropDownList ID="UserLevel" runat="server" Width="100%" CssClass="form-input">
                    </asp:DropDownList>
                </td>
                <td></td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style47">Team</td>
                <td class="auto-style56">

                    <asp:DropDownList ID="Team" runat="server" Width="100%" CssClass="form-input">
                    </asp:DropDownList>

                </td>
                <td class="auto-style51">&nbsp;</td>
                <td class="auto-style47">Mobile No
                </td>
                <td class="auto-style56">

                    <asp:TextBox ID="NegativeList_Role" runat="server" Width="100%" CssClass="form-input" />
                </td>
                <td></td>
                <td></td>
            </tr>
            <tr>
                <td class="auto-style47">Profession
                </td>
                <td class="auto-style56">

                    <asp:DropDownList ID="Team_org" runat="server" Width="100%" CssClass="form-input">
                    </asp:DropDownList>

                </td>
                <td class="auto-style51">&nbsp;</td>
                <td class="auto-style47">Salary</td>
                <td class="auto-style56">
                    <asp:TextBox ID="ProfileDesc_Full" runat="server" Width="100%" TextMode="Number" CssClass="form-input" />
                </td>
                <td></td>
                <td></td>
            </tr>
            <tr>
                <td class="auto-style47">Manager
                </td>
                <td class="auto-style56">

                    <asp:DropDownList ID="ddManager" runat="server" Width="100%" CssClass="form-input" AutoPostBack="True">
                    </asp:DropDownList>

                </td>
                <td style="color: #2a6eb2;" class="auto-style51">&nbsp;</td>
                <td class="auto-style53">Exit Date</td>
                <td class="auto-style56">
                    <asp:TextBox ID="ExitDate" runat="server" Width="100%" TextMode="Date" CssClass="form-input" />
                </td>
                <td></td>
                <td>
                    <asp:Button ID="btnRetrieve" runat="server" Text="Retrieve" CssClass="action-btn action-btn-primary" Visible="False" />
                    </td>
            </tr>
            <tr>
                <td class="auto-style47">Status
                </td>
                <td class="auto-style56">

                    <asp:DropDownList ID="ddStatus" runat="server" Width="100%" CssClass="form-input">
                    </asp:DropDownList>

                </td>
                <td style="color: #2a6eb2;" class="auto-style51">&nbsp;</td>
                <td class="auto-style56">

                </td>
                <td>
                    <asp:TextBox ID="UserLoginID" runat="server" Width="100%" CssClass="form-input" Visible="False" />
                    </td>
                <td></td>
            </tr>
            <tr>
                <td class="auto-style47">Remarks
                </td>
                <td class="auto-style56">

                    <asp:TextBox ID="Remarks" runat="server" Width="100%" CssClass="form-input" TextMode="MultiLine" Rows="2" />
                </td>
                <td style="color: #2a6eb2;" class="auto-style51">&nbsp;</td>
                <td class="auto-style49"></td>
                <td class="auto-style56"></td>
                <td></td>
                <td>
                    <asp:Button ID="btnDelete" runat="server" Text="Delete" OnClick="btnUpdate_Click" CssClass="action-btn" />
                </td>
            </tr>
            <tr>
                <td class="auto-style47">&nbsp;</td>
                <td class="text-start"></td>
                <td style="color: #2a6eb2;" class="auto-style51"></td>
                <td class="auto-style49"></td>
                <td class="text-start"></td>
                <td></td>
                <td></td>
            </tr>
            <tr>
                <td class="auto-style47">Created On
                </td>
                <td class="auto-style56">

                    <asp:TextBox ID="CreatedOn" runat="server" BorderStyle="None" ReadOnly="True" Width="100%" CssClass="form-readonly"></asp:TextBox>

                </td>
                <td class="auto-style51">&nbsp;</td>
                <td class="auto-style47">Modified On</td>
                <td class="auto-style56">
                    <asp:TextBox ID="ModifiedOn" runat="server" BorderStyle="None" ReadOnly="True" Width="100%" CssClass="form-readonly"></asp:TextBox>
                </td>
                <td></td>
                <td>
                    <asp:TextBox ID="SessionID" runat="server" CssClass="my-textbox_disabled" Enabled="False" Width="100%" />
                </td>
            </tr>
            <tr>
                <td class="auto-style47">Created By
                </td>
                <td class="auto-style56">

                    <asp:TextBox ID="CreatedBy" runat="server" BorderStyle="None" ReadOnly="True" Width="100%" CssClass="form-readonly"></asp:TextBox>

                </td>
                <td class="auto-style51">&nbsp;</td>
                <td class="auto-style47">Modified By</td>
                <td class="auto-style56">
                    <asp:TextBox ID="ModifiedBy" runat="server" BorderStyle="None" ReadOnly="True" Width="100%" CssClass="form-readonly"></asp:TextBox>
                </td>
                <td></td>
                <td></td>
            </tr>

        </table>
    </fieldset>

    <table class="auto-style69">
        <tr>
            <td class="auto-style67">
                <asp:DropDownList ID="ddManager_search" runat="server" CssClass="form-input search-ddl" AutoPostBack="True"></asp:DropDownList>
            </td>
            <td style="margin-left: 40px">
                <asp:DropDownList ID="ddTeam_search" runat="server" CssClass="form-input search-ddl" AutoPostBack="True">
                </asp:DropDownList>
            </td>
            <td style="margin-left: 40px">
                <asp:DropDownList ID="ddProfession_search" runat="server" CssClass="form-input search-ddl" AutoPostBack="True">
                </asp:DropDownList>
            </td>
            <td style="margin-left: 40px">&nbsp;</td>
            <td style="margin-left: 40px">
                <asp:DropDownList ID="ddStatus_search" runat="server" CssClass="form-input search-ddl" AutoPostBack="True">
                </asp:DropDownList>
            </td>
            <td style="margin-left: 40px">
                <asp:DropDownList ID="ddProduct_search" runat="server" CssClass="form-input search-ddl" AutoPostBack="True"></asp:DropDownList>
            </td>
            <td class="auto-style66">
                <asp:DropDownList ID="ddUserLevel_search" runat="server" CssClass="form-input search-ddl" AutoPostBack="True">
                </asp:DropDownList>
            </td>
            <td class="auto-style66">
                <asp:TextBox ID="name_search" runat="server" Width="100px" Height="20px" placeholder="name search" CssClass="form-input"> </asp:TextBox>
            </td>
            <td>
                <asp:TextBox ID="user_id_search" runat="server" Width="100px" Height="20px" placeholder="user id search" CssClass="form-input" TextMode="Number"></asp:TextBox>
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
    <asp:GridView ID="gvUsers" runat="server"
        CssClass="gvUsers"
        AllowPaging="True"
        PageSize="20"
        AllowSorting="True"
        CellPadding="0"
        Font-Names="Calibri Light"
        Font-Size="Small"
        ForeColor="#333333"
        Width="100%"
        AutoGenerateSelectButton="True"
        Caption="Users List"
        DataKeyNames="Windows_ID">
        <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
        <EditRowStyle BackColor="#999999" />
        <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
        <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
        <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Left" />
        <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
        <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
        <SortedAscendingCellStyle BackColor="#E9E7E2" />
        <SortedAscendingHeaderStyle BackColor="#506C8C" />
        <SortedDescendingCellStyle BackColor="#FFFDF8" />
        <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
    </asp:GridView>
</asp:Content>
