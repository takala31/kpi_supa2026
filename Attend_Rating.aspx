<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Attend_Rating.aspx.vb" Inherits="appro_kpi.Attend_Rating" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
        <div class="att-page">
        <div class="att-header">
            <div class="att-header-title">Attendance Rating</div>
            <div class="att-header-subtitle">Filter and review daily attendance status</div>
            <asp:Label ID="SessionID" runat="server" Text="--" Font-Size="Smaller"></asp:Label>
        </div>

        <div class="att-content">
            <div class="att-filters">
                <table class="auto-style69">
                    <tr>
                        <td class="auto-style67">
                            <asp:DropDownList ID="ddManager_search" runat="server" CssClass="form-input search-ddl" AutoPostBack="True"></asp:DropDownList>
                        </td>
                        <td style="margin-left: 40px">
                            <asp:DropDownList ID="ddTeam_search" runat="server" CssClass="form-input search-ddl" AutoPostBack="True"></asp:DropDownList>
                        </td>
                        <td class="auto-style1">
                            <asp:DropDownList ID="ddProfession_search" runat="server" CssClass="form-input search-ddl" AutoPostBack="True" Visible="False"></asp:DropDownList>
                        </td>
                        <td style="margin-left: 40px">
                            <asp:DropDownList ID="ddStatus_search" runat="server" CssClass="form-input search-ddl" AutoPostBack="True"></asp:DropDownList>
                        </td>
                        <td style="margin-left: 40px">
                            <asp:DropDownList ID="ddProduct_search" runat="server" CssClass="form-input search-ddl" AutoPostBack="True"></asp:DropDownList>
                        </td>
                        <td class="auto-style66">
                            <asp:DropDownList ID="ddYearMonth" runat="server" CssClass="form-input search-ddl" AutoPostBack="True"></asp:DropDownList>
                        </td>
                        <td class="auto-style66">
                            <asp:TextBox ID="name_search" runat="server" Width="100px" Height="20px" placeholder="name search" CssClass="form-input" AutoPostBack="True"> </asp:TextBox>
                        </td>
                        <td>
                            <asp:TextBox ID="user_id_search" runat="server" Width="10px" Height="20px" placeholder="user id search" CssClass="form-input" TextMode="Number" Visible="False"></asp:TextBox>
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
                            <asp:Label ID="lblTeam" runat="server" ForeColor="Green" Height="10px" CssClass="auto-style71" Width="30px" />
                        <td>
                            <asp:Label ID="lblMessage" runat="server" ForeColor="Green" Height="10px" CssClass="auto-style71" Width="300px" />
                        </td>
                    </tr>
                </table>
            </div>

            <br />
            <div class="att-grid-full">

                <asp:GridView
                    ID="gvAttend"
                    runat="server"
                    AutoGenerateColumns="True"
                    AllowPaging="True"
                    PageSize="20"
                    GridLines="None"
                    BorderStyle="None"
                    BorderWidth="0"
                    CellPadding="0"
                    CellSpacing="0"
                    CssClass="att-grid"
                    OnRowDataBound="gvAttend_RowDataBound" />
            </div>
        </div>
    </div>
</asp:Content>
