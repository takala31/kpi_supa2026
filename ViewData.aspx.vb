Public Class ViewData
    Inherits System.Web.UI.Page
    Protected Sub GridView1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView1.SelectedIndexChanged
        Dim dirManager As String = GridView1.SelectedRow.Cells(4).Text
        SqlDataSource2.SelectCommand = "SELECT UserLoginID, UserName, [EmpID] AS Emp_ID, DirManager, Team, UserLevel, Dropped, EmailAddress FROM USERS WHERE DirManager = @DirManager"
        SqlDataSource2.SelectParameters("DirManager").DefaultValue = dirManager
        GridView2.DataBind()
        lblCount.Text = "Filtered count: " & GridView2.Rows.Count.ToString()
    End Sub

End Class