<%@ Page Title="PerformanceLog" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PerformanceLog.aspx.vb" Inherits="appro_kpi.PerformanceLog" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">


    <%--<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PerformanceLog.aspx.vb" Inherits="appro_kpi.PerformanceLog" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Performance Log</title>
    <style type="text/css">
        .auto-style1 {
            width: 2047px;
            height: 541px;
            margin-left: 0px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">--%>
    <div style="font-family: Segoe UI; margin-right: auto; margin-top: 20px; margin-bottom: 20px;">
        <h2><strong>Performance Log</strong></h2>
        <table class="ww">
            <tr>
                <td class="text-end">
                    <asp:Label ID="Label1" runat="server" Text="Employee Name:" AssociatedControlID="drpStaffID" CssClass="my-label" /></td>
                <td>
                    <asp:TextBox ID="txtStaffName" runat="server" CssClass="my-textbox_disabled" Enabled="False" />
                </td>
                <td class="text-end" style="width: 48px">&nbsp;</td>
                <td >
                    <asp:TextBox ID="UserLoginID" runat="server" CssClass="my-textbox_disabled" Enabled="False" />
                </td>
                <td>
                    <asp:TextBox ID="SessionID" runat="server" CssClass="my-textbox_disabled" Enabled="False" />
                </td>
                <td style="width: 43px">&nbsp;</td>
                <td class="text-end" cssclass="my-label">
                    <asp:Label runat="server" Text="Rec ID" AssociatedControlID="txtReferenceNo" CssClass="my-label" />
                </td>
                <td>
                    <asp:TextBox ID="Rec_ID" runat="server" CssClass="my-textbox_disabled" Enabled="False" />
                </td>
                <td></td>
                <td>
                    <asp:TextBox ID="Counter" runat="server" CssClass="my-textbox_disabled" Enabled="False" />
                </td>
            </tr>
            <tr>
                <td class="text-end">
                    <asp:Label runat="server" Text="Login Date:" AssociatedControlID="txtLoginDate" CssClass="my-label" /></td>
                <td>
                    <asp:TextBox ID="txtLoginDate" runat="server" CssClass="my-textbox" /></td>
                <td class="text-end" style="width: 48px">&nbsp;</td>
                <td class="text-end">
                    <asp:Label runat="server" Text="Booking Date:" AssociatedControlID="txtBookingDate" CssClass="my-label" /></td>
                <td>
                    <asp:TextBox ID="txtBookingDate" runat="server" CssClass="my-textbox" /></td>
                <td style="width: 43px">&nbsp;</td>
                <td class="text-end">
                    <asp:Label runat="server" Text="Reference No:" AssociatedControlID="txtReferenceNo" CssClass="my-label" /></td>
                <td>
                    <asp:TextBox ID="txtReferenceNo" runat="server" CssClass="my-textbox" /></td>
            </tr>
            <tr>
                <td class="text-end">
                    <asp:Label runat="server" Text="Customer Name:" AssociatedControlID="txtCustomerName" CssClass="my-label" /></td>
                <td>
                    <asp:TextBox ID="txtCustomerName" runat="server" CssClass="my-textbox" /></td>
                <td class="text-end" style="width: 48px">&nbsp;</td>
                <td class="text-end">
                    <asp:Label runat="server" Text="Contact Email:" AssociatedControlID="txtContactEmail" CssClass="my-label" /></td>
                <td>
                    <asp:TextBox ID="txtContactEmail" runat="server" CssClass="my-textbox" /></td>
                <td style="width: 43px">&nbsp;</td>
                <td class="text-end">
                    <asp:Label runat="server" Text="Card Type:" AssociatedControlID="txtCardType" CssClass="my-label" /></td>
                <td>
                    <asp:TextBox ID="txtCardType" runat="server" CssClass="my-textbox" /></td>
            </tr>
            <tr>
                <td class="text-end">
                    <asp:Label runat="server" Text="Salary:" AssociatedControlID="txtSalary" CssClass="my-label" /></td>
                <td>
                    <asp:TextBox ID="txtSalary" runat="server" CssClass="my-textbox" /></td>
                <td class="text-end" style="width: 48px">&nbsp;</td>
                <td class="text-end">
                    <asp:Label runat="server" Text="Employer:" AssociatedControlID="txtEmployer" CssClass="my-label" /></td>
                <td>
                    <asp:TextBox ID="txtEmployer" runat="server" CssClass="my-textbox" /></td>
                <td style="width: 43px">&nbsp;</td>
                <td class="text-end">
                    <asp:Label runat="server" Text="Application Type:" AssociatedControlID="txtApplicationType" CssClass="my-label" /></td>
                <td>
                    <asp:TextBox ID="txtApplicationType" runat="server" CssClass="my-textbox" /></td>
            </tr>
            <tr>
                <td class="text-end">
                    <asp:Label runat="server" Text="Appro Status:" AssociatedControlID="txtAttendStatus_General" CssClass="my-label" /></td>
                <td>
                    <asp:DropDownList ID="txtAttendStatus_General" runat="server" CssClass="my-textbox" DataTextField="Code" DataValueField="Code">
                    </asp:DropDownList></td>
                <td class="text-end" style="width: 48px">&nbsp;</td>
                <td class="text-end">
                    <asp:Label runat="server" Text="Bank:" AssociatedControlID="txtBank" CssClass="my-label" /></td>
                <td>
                    <asp:DropDownList ID="txtBank" runat="server" CssClass="my-textbox">
                        <asp:ListItem Text="CITI" Value="CITI" />
                        <asp:ListItem Text="HSBC" Value="HSBC" />
                        <asp:ListItem Text="---" Value="--" />
                    </asp:DropDownList>
                </td>
  
                <td style="width: 43px">&nbsp;</td>
                <td class="text-end">
                    <asp:Label runat="server" Text="Agent:" AssociatedControlID="txtAgents" CssClass="my-label" /></td>
                <td>
                    <asp:TextBox ID="txtAgents" runat="server" CssClass="my-textbox" /></td>

                <td style="width: 43px">&nbsp;</td>


            </tr>
            <tr>
                <td class="text-end">
                    <asp:Label runat="server" Text="TL Name:" AssociatedControlID="txtTLName" CssClass="my-label" /></td>
                <td>
                    <asp:TextBox ID="txtTLName" runat="server" CssClass="my-textbox" /></td>
                <td class="text-end" style="width: 48px">&nbsp;</td>
                <td class="text-end">
                    <asp:Label runat="server" Text="Agent Call:" AssociatedControlID="txtAgentCall" CssClass="my-label" /></td>
                <td>
                    <asp:TextBox ID="txtAgentCall" runat="server" CssClass="my-textbox" /></td>
                <td style="width: 43px">&nbsp;</td>
                <td class="text-end">
                    <asp:Label runat="server" Text="TL Call:" AssociatedControlID="txtTLCall" CssClass="my-label" /></td>
                <td>
                    <asp:TextBox ID="txtTLCall" runat="server" CssClass="my-textbox" /></td>
                <td class="text-end">
                    &nbsp;</td>
                <td>
                    &nbsp;</td>
            </tr>
            <tr>
                <td class="text-end">
                    <asp:Label runat="server" Text="Created On:" AssociatedControlID="txtCreatedOn" CssClass="my-label_disabled" /></td>
                <td>
                    <asp:TextBox ID="txtCreatedOn" runat="server" CssClass="my-textbox_disabled" Enabled="False" /></td>
                <td class="text-end" style="width: 48px"></td>
                <td class="text-end">
                    <asp:Label runat="server" Text="Modified On:" AssociatedControlID="txtModifiedOn" CssClass="my-label_disabled" Height="16px" /></td>
                <td>
                    <asp:TextBox ID="txtModifiedOn" runat="server" CssClass="my-textbox_disabled" Enabled="False" /></td>
                <td style="width: 43px"></td>
                <td class="text-end">
                    <asp:Label runat="server" Text="Remarks:" AssociatedControlID="txtRemarks" CssClass="my-label" /></td>
                <td>
                   
                    <asp:TextBox ID="txtRemarks" runat="server" CssClass="my-textbox" TextMode="MultiLine" Rows="1" Height="25px" Width="271px" />
                   
                </td>
            </tr>
            <tr>
                <td class="text-end">
                    <asp:Label runat="server" Text="Modified By:" AssociatedControlID="txtModifiedBy" CssClass="my-label_disabled" /></td>
                <td>
                    <asp:TextBox ID="txtModifiedBy" runat="server" CssClass="my-textbox_disabled" Enabled="False" /></td>
                <td class="text-end" style="width: 48px">&nbsp;</td>
                <td class="text-end">
                    <asp:Label runat="server" Text="Created By:" AssociatedControlID="txtCreatedBy" CssClass="my-label_disabled" /></td>
                <td>
                    <asp:TextBox ID="txtCreatedBy" runat="server" CssClass="my-textbox_disabled" Enabled="False" /></td>
                <td style="width: 43px">&nbsp;</td>
                <td class="text-end" cssclass="my-label">&nbsp;&nbsp;</td>
                <td>&nbsp;</td>

            </tr>
        </table>
        <asp:Button ID="cmdNew" CssClass="kt_btn" runat="server" Text="New" />
        <asp:Button ID="btnAdd" CssClass="kt_btn" runat="server" Text="Save New" OnClick="btnAdd_Click" Visible="False" />
        <asp:Button ID="btnSaveChanges" CssClass="kt_btn" runat="server" Text="Save Changes" OnClick="btnSaveChanges_Click" Visible="False" />
        <asp:Button ID="btnFillData" CssClass="kt_btn" runat="server" Text="Fetch Data" />
        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="kt_btn" OnClick="btnDelete_Click" OnClientClick="return confirm('Are you sure you want to delete this record?');" />
        <asp:Button ID="btnLogout" runat="server" Text="Logout" CssClass="kt_btn" OnClick="btnLogout_Click" OnClientClick="return confirm('Are you sure you want to logout?');" Visible="False" />
        <asp:CheckBox ID="chkInitialValues" runat="server" Checked="True" Font-Size="X-Small" />
        <asp:Label ID="lblMessage" runat="server" ForeColor="Green" Style="margin-left: 20px;" Font-Size="X-Small" />
        <br />
        <asp:Label runat="server" Text="Agent: " AssociatedControlID="drpStaffID" CssClass="my-label" Height="16px" Width="40px"/>
        <asp:DropDownList ID="drpStaffID" runat="server" CssClass="my-textbox" AutoPostBack="True" Style="color: #669900"></asp:DropDownList>

        <asp:Label runat="server" Text="Manager:" AssociatedControlID="ddManagers" CssClass="my-label" Width="85px"/>
        <asp:DropDownList ID="ddManagers" runat="server" Width="80px" Height="20px" Style="margin-left: 0px" AutoPostBack="True"></asp:DropDownList>

        <asp:Label runat="server" Text="Status:" AssociatedControlID="ddStatus" CssClass="my-label" Width="77px"/>
        <asp:DropDownList ID="ddStatus" runat="server" Width="140px" Height="20px" Style="margin-left: 0px" AutoPostBack="True">
            <asp:ListItem Text="-- Select Status --" Value="-- Select Status --" />
            <asp:ListItem Text="Absent" Value="Absent" />
            <asp:ListItem Text="Justified Leave" Value="Justified Leave" />
            <asp:ListItem Text="Late" Value="Late" />
            <asp:ListItem Text="On Duty" Value="On Duty" />
            <asp:ListItem Text="OnTime" Value="OnTime" />
            <asp:ListItem Text="Saturday" Value="Saturday" />
            <asp:ListItem Text="Un-Justified Leave" Value="Un-Justified Leave" />
            <asp:ListItem Text="Waived" Value="Waived" />

        </asp:DropDownList>

        <asp:Label runat="server" Text=" Range" AssociatedControlID="txtDate_from" CssClass="my-label" Height="16px" Width="120px"/>
        <asp:DropDownList ID="ddDateRange" runat="server" Width="80px" Height="20px" Style="margin-left: 0px" AutoPostBack="True"></asp:DropDownList>
        <asp:Label runat="server" Text="From:" AssociatedControlID="txtDate_from" CssClass="my-label" Height="16px" Width="51px"/>
        <asp:TextBox ID="txtDate_from" runat="server" Width="86px" Height="20px" Style="margin-left: 0px" AutoPostBack="True"></asp:TextBox>

        <asp:Label runat="server" Text="To:" AssociatedControlID="txtDate_to" CssClass="my-label" Width="36px"/>
        <asp:TextBox ID="txtDate_to" runat="server" Width="73px" Height="20px" Style="margin-left: 0px" AutoPostBack="True"></asp:TextBox>

        <asp:SqlDataSource ID="dsStatus" runat="server" ConnectionString="<%$ ConnectionStrings:dedupe_be_lcl %>" SelectCommand="SELECT [EmployeeID], [UserName], [theDate], [Attendance], [Productivity], [AttendStatus_General], [YearMonth], [Team] FROM [KPI_Detailed_qry]"></asp:SqlDataSource>

        <asp:GridView ID="gvPerformanceLog" 
            runat="server"
            AllowPaging="True" 
            PageSize="20"
            DataKeyNames="EmployeeID"
            OnSelectedIndexChanged="gvPerformanceLog_SelectedIndexChanged"
            OnPageIndexChanging="gvPerformanceLog_PageIndexChanging"
            CssClass="gridview" 
            Font-Size="Small"
            width= 100% AutoGenerateSelectButton="True">

        </asp:GridView>
    </div>
    <%--    </form>
</body>
</html>--%>
</asp:Content>
