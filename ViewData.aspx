<%--<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="ViewData.aspx.vb" Inherits="appro_kpi.ViewData" %>--%>

<%@ Page Language="vb" MasterPageFile="~/Site.Master" AutoEventWireup="false" CodeBehind="ViewData.aspx.vb" Inherits="appro_kpi.ViewData" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
        <asp:GridView ID="GridView1" runat="server" DataSourceID="SqlDataSource1" AllowSorting="True" AutoGenerateSelectButton="True" RowHeaderColumn="UserLoginID" CellPadding="4" ForeColor="#333333" AllowPaging="True" BorderStyle="Solid" Font-Names="Calibri Light" Font-Size="Small" ShowHeaderWhenEmpty="True" Width="100%">
            <AlternatingRowStyle BackColor="White" />
            <Columns>
                <asp:BoundField DataField="UserLoginID" HeaderText="UserLoginID" SortExpression="UserLoginID" />
                <asp:BoundField DataField="UserName" HeaderText="UserName" SortExpression="UserName" />
                <asp:BoundField DataField="Emp_ID" HeaderText="Emp_ID" SortExpression="Emp_ID" />
                <asp:BoundField DataField="DirManager" HeaderText="DirManager" SortExpression="DirManager" />
                <asp:BoundField DataField="Team" HeaderText="Team" SortExpression="Team" />
                <asp:BoundField DataField="UserLevel" HeaderText="UserLevel" SortExpression="UserLevel" />
                <asp:BoundField DataField="Dropped" HeaderText="Dropped" SortExpression="Dropped" />
                <asp:BoundField DataField="EmailAddress" HeaderText="EmailAddress" SortExpression="EmailAddress" />
            </Columns>
            <EditRowStyle BackColor="#2461BF" />
            <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
            <RowStyle BackColor="#EFF3FB" />
            <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
            <SortedAscendingCellStyle BackColor="#F5F7FB" />
            <SortedAscendingHeaderStyle BackColor="#6D95E1" />
            <SortedDescendingCellStyle BackColor="#E9EBEF" />
            <SortedDescendingHeaderStyle BackColor="#4870BE" />
        </asp:GridView>
        <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:cnLocal_dedupe %>" ProviderName="<%$ ConnectionStrings:cnLocal_dedupe.ProviderName %>" SelectCommand="SELECT  [UserLoginID], [UserName], [EmpID] AS Emp_ID, [DirManager], [Team], [UserLevel], [Dropped], [EmailAddress] FROM [USERS]  order by username"></asp:SqlDataSource>
        <br />
        <br />
        <asp:GridView ID="GridView2" runat="server" DataSourceID="SqlDataSource2" AllowSorting="True" AutoGenerateSelectButton="True" RowHeaderColumn="UserLoginID" CellPadding="4" ForeColor="#333333" AllowPaging="True" BorderStyle="Solid" Font-Names="Calibri Light" Font-Size="Small" ShowHeaderWhenEmpty="True" Width="100%">
            <AlternatingRowStyle BackColor="White" />
            <Columns>
                <asp:BoundField DataField="UserLoginID" HeaderText="UserLoginID" SortExpression="UserLoginID" />
                <asp:BoundField DataField="UserName" HeaderText="UserName" SortExpression="UserName" />
                <asp:BoundField DataField="Emp_ID" HeaderText="Emp_ID" SortExpression="Emp_ID" />
                <asp:BoundField DataField="DirManager" HeaderText="DirManager" SortExpression="DirManager" />
                <asp:BoundField DataField="Team" HeaderText="Team" SortExpression="Team" />
                <asp:BoundField DataField="UserLevel" HeaderText="UserLevel" SortExpression="UserLevel" />
                <asp:BoundField DataField="Dropped" HeaderText="Dropped" SortExpression="Dropped" />
                <asp:BoundField DataField="EmailAddress" HeaderText="EmailAddress" SortExpression="EmailAddress" />
            </Columns>
            <FooterStyle BackColor="#990000" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#990000" Font-Bold="True" ForeColor="White" />
            <PagerStyle BackColor="#FFCC66" ForeColor="#333333" HorizontalAlign="Center" />
            <RowStyle BackColor="#FFFBD6" ForeColor="#333333" />
            <SelectedRowStyle BackColor="#FFCC66" Font-Bold="True" ForeColor="Navy" />
            <SortedAscendingCellStyle BackColor="#FDF5AC" />
            <SortedAscendingHeaderStyle BackColor="#4D0000" />
            <SortedDescendingCellStyle BackColor="#FCF6C0" />
            <SortedDescendingHeaderStyle BackColor="#820000" />
        </asp:GridView>
        <asp:Label ID="lblMessage" runat="server" ForeColor="Red" />
        <%--        <asp:SqlDataSource ID="SqlDataSource2" runat="server" 
            ConnectionString="<%$ ConnectionStrings:cnLocal_dedupe %>" 
            ProviderName="<%$ ConnectionStrings:cnLocal_dedupe.ProviderName %>" 
            SelectCommand="SELECT TOP (10) UserLoginID, UserName, [EmpID] AS Emp_ID, DirManager, Team, UserLevel, Dropped, EmailAddress FROM USERS">
        </asp:SqlDataSource>--%>

        <asp:SqlDataSource ID="SqlDataSource2" runat="server"
            ConnectionString="<%$ ConnectionStrings:cnLocal_dedupe %>"
            ProviderName="<%$ ConnectionStrings:cnLocal_dedupe.ProviderName %>"
            SelectCommand="SELECT UserLoginID, UserName, [EmpID] AS Emp_ID, DirManager, Team, UserLevel, Dropped, EmailAddress FROM USERS">
            <SelectParameters>
                <asp:Parameter Name="DirManager" Type="String" DefaultValue="" />
            </SelectParameters>
        </asp:SqlDataSource>
        <asp:Label ID="lblCount" runat="server" ForeColor="Green" />

</asp:Content>

