<%@ Page Title="performance_entries" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="performance_entries.aspx.vb" Inherits="appro_kpi.Contact" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

        <asp:SqlDataSource ID="sqlds_performance_entries" runat="server" ConnectionString="<%$ ConnectionStrings:cnLocal_dedupe %>" DeleteCommand="DELETE FROM [performance_entries] WHERE [recid] = @recid" InsertCommand="INSERT INTO [performance_entries] ([staff_id], [task_date], [task_type], [task_count], [task_hours], [remarks], [authorized], [mgrremarks], [creat_dt], [modify_dt], [creat_user], [modify_user]) VALUES (@staff_id, @task_date, @task_type, @task_count, @task_hours, @remarks, @authorized, @mgrremarks, @creat_dt, @modify_dt, @creat_user, @modify_user)" SelectCommand="SELECT * FROM [performance_entries]" UpdateCommand="UPDATE [performance_entries] SET [staff_id] = @staff_id, [task_date] = @task_date, [task_type] = @task_type, [task_count] = @task_count, [task_hours] = @task_hours, [remarks] = @remarks, [authorized] = @authorized, [mgrremarks] = @mgrremarks, [creat_dt] = @creat_dt, [modify_dt] = @modify_dt, [creat_user] = @creat_user, [modify_user] = @modify_user WHERE [recid] = @recid">
            <DeleteParameters>
                <asp:Parameter Name="recid" Type="Int64" />
            </DeleteParameters>
            <InsertParameters>
                <asp:Parameter Name="staff_id" Type="String" />
                <asp:Parameter DbType="Date" Name="task_date" />
                <asp:Parameter Name="task_type" Type="String" />
                <asp:Parameter Name="task_count" Type="Int32" />
                <asp:Parameter Name="task_hours" Type="Decimal" />
                <asp:Parameter Name="remarks" Type="String" />
                <asp:Parameter Name="authorized" Type="String" />
                <asp:Parameter Name="mgrremarks" Type="String" />
                <asp:Parameter DbType="DateTime2" Name="creat_dt" />
                <asp:Parameter DbType="DateTime2" Name="modify_dt" />
                <asp:Parameter Name="creat_user" Type="String" />
                <asp:Parameter Name="modify_user" Type="String" />
            </InsertParameters>
            <UpdateParameters>
                <asp:Parameter Name="staff_id" Type="String" />
                <asp:Parameter DbType="Date" Name="task_date" />
                <asp:Parameter Name="task_type" Type="String" />
                <asp:Parameter Name="task_count" Type="Int32" />
                <asp:Parameter Name="task_hours" Type="Decimal" />
                <asp:Parameter Name="remarks" Type="String" />
                <asp:Parameter Name="authorized" Type="String" />
                <asp:Parameter Name="mgrremarks" Type="String" />
                <asp:Parameter DbType="DateTime2" Name="creat_dt" />
                <asp:Parameter DbType="DateTime2" Name="modify_dt" />
                <asp:Parameter Name="creat_user" Type="String" />
                <asp:Parameter Name="modify_user" Type="String" />
                <asp:Parameter Name="recid" Type="Int64" />
            </UpdateParameters>
        </asp:SqlDataSource>
        <asp:DetailsView ID="DetailsView1" runat="server" AllowPaging="True" AutoGenerateRows="False" DataKeyNames="recid" DataSourceID="sqlds_performance_entries" Height="50px" Width="408px">
            <Fields>
                <asp:BoundField DataField="recid" HeaderText="recid" InsertVisible="False" ReadOnly="True" SortExpression="recid" />
                <asp:BoundField DataField="staff_id" HeaderText="staff_id" SortExpression="staff_id" />
                <asp:BoundField DataField="task_date" HeaderText="task_date" SortExpression="task_date" />
                <asp:BoundField DataField="task_type" HeaderText="task_type" SortExpression="task_type" />
                <asp:BoundField DataField="task_count" HeaderText="task_count" SortExpression="task_count" />
                <asp:BoundField DataField="task_hours" HeaderText="task_hours" SortExpression="task_hours" />
                <asp:BoundField DataField="remarks" HeaderText="remarks" SortExpression="remarks" />
                <asp:BoundField DataField="authorized" HeaderText="authorized" SortExpression="authorized" />
                <asp:BoundField DataField="mgrremarks" HeaderText="mgrremarks" SortExpression="mgrremarks" />
                <asp:BoundField DataField="creat_dt" HeaderText="creat_dt" SortExpression="creat_dt" />
                <asp:BoundField DataField="modify_dt" HeaderText="modify_dt" SortExpression="modify_dt" />
                <asp:BoundField DataField="creat_user" HeaderText="creat_user" SortExpression="creat_user" />
                <asp:BoundField DataField="modify_user" HeaderText="modify_user" SortExpression="modify_user" />
                <asp:CommandField ShowDeleteButton="True" ShowEditButton="True" ShowInsertButton="True" />
            </Fields>
        </asp:DetailsView>
</asp:Content>
