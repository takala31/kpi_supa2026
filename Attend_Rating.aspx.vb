Imports System
Imports System.Collections.Generic
Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient
Imports System.Net.NetworkInformation
Imports System.Text.RegularExpressions
Imports System.Web.ModelBinding
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports Npgsql

Public Class Attend_Rating
    Inherits System.Web.UI.Page
    'Public connStr3 As String = "Server=192.168.74.32\appro_sqlserver5;Database=dedupe_be;User Id=sa;Password=Ktl@1965"
    'Dim connStr As String = System.Configuration.ConfigurationManager.ConnectionStrings("cnSupa").ConnectionString

    Private Shared ReadOnly StatusToCss As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase) From {
        {"OnTime", "att-ontime"},
        {"OnTime2", "att-ontime2"},
        {"Late1", "att-late1"},
        {"Late2", "att-late2"},
        {"Late3", "att-late3"},
        {"Late4", "att-late4"},
        {"EarlyLeaving", "att-earlyleaving"},
        {"Annual Leave", "att-annual"},
        {"Sick Leave", "att-sick"},
        {"Compensatory Leave", "att-comp"},
        {"Compassionate Leave", "att-compassionate"},
        {"Emergency Leave", "att-emergency"},
        {"Un-Planned Leave", "att-unplanned"},
        {"Casual Leave", "att-casual"},
        {"Notice Period", "att-notice"},
        {"Business Trip", "att-business"},
        {"Saturday", "att-saturday"},
        {"Sunday", "att-sunday"},
        {"Holiday", "att-holiday"},
        {"Waived (Resigned)", "att-waived-resigned"},
        {"Waived (Pre-Join)", "att-waived-prejoin"},
        {"On Duty", "att-onduty"},
        {"Absent", "att-absent"},
        {"OnTime_EarlyLeaving", "att-ontime-early"},
        {"OnTime2_EarlyLeaving", "att-ontime2-early"},
        {"Late1_EarlyLeaving", "att-late1-early"},
        {"Late2_EarlyLeaving", "att-late2-early"},
        {"Late3_EarlyLeaving", "att-late3-early"},
        {"Late4_EarlyLeaving", "att-late4-early"}
    }

    'Private ReadOnly connStr As String = ConfigurationManager.ConnectionStrings("cnLocal_dedupe").ConnectionString
    Private ReadOnly connStr As String = ConfigurationManager.ConnectionStrings("cnSupa").ConnectionString

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Session("UserLoginID") = "" Or IsDBNull(Session("UserLoginID")) Then
            Response.Redirect("LoginPage.aspx")
        Else
            SessionID.Text = "[Name: " & Session("UserName") & "] [Windows_ID: " & Session("UserLoginID") & "] [Level: " & Session("UserLevel") & "]" & "] [Team: " & GetTeam(Session("UserLoginID")) & "]"
        End If

        If Not IsPostBack Then
            BindGrid()
            Bind_dropdown()

            'lblTeam.Text = GetTeam(Session("UserLoginID"))


            If Session("UserLevel") = "Admin" Then
                ddManager_search.Enabled = True : ddManager_search.BackColor = ddTeam_search.BackColor
                name_search.Enabled = True : name_search.BackColor = ddTeam_search.BackColor
                btnClearFilter.Visible = True
                btnApplySearch.Visible = True
                Call btnApplySearch_Click(Nothing, Nothing)

            ElseIf Session("UserLevel") = "Supervisor" Then
                ddManager_search.Enabled = False
                ddManager_search.BackColor = System.Drawing.Color.LightGray
                btnApplySearch.Visible = True
                btnClearFilter.Visible = False

                ddManager_search.SelectedValue = Session("UserLoginID")
                'ddTeam_search.SelectedValue = GetTeam(Session("UserLoginID"))
                Call btnApplySearch_Click(Nothing, Nothing)

            ElseIf Session("UserLevel") = "User" Then
                name_search.Text = Session("UserName")
                name_search.Enabled = False
                name_search.BackColor = System.Drawing.Color.LightGray          'CreatedOn.BackColor
                btnClearFilter.Visible = False
                btnApplySearch.Visible = False

                Call btnApplySearch_Click(Nothing, Nothing)
            End If

        End If
    End Sub

    Public Function GetTeam(userLoginID As String) As String
        Dim conn As New NpgsqlConnection
        Dim connStr As String = System.Configuration.ConfigurationManager.ConnectionStrings("cnSupa").ConnectionString
        conn.ConnectionString = connStr
        conn.Open()

        Dim cmd As New NpgsqlCommand
        cmd.Connection = conn
        cmd.CommandText = "SELECT team FROM Users WHERE UserLoginID = '" & userLoginID & "'"
        GetTeam = cmd.ExecuteScalar()
        conn.Close()
    End Function

    'Public Function GetTeam(userLoginID As String) As String
    '    Using conn As New npgSqlConnection(connStr3)
    '        Using cmd As New NpgsqlCommand("SELECT team FROM Users WHERE UserLoginID = @id", conn)
    '            cmd.Parameters.AddWithValue("@id", userLoginID)
    '            conn.Open()
    '            Dim result = cmd.ExecuteScalar()
    '            Return If(result IsNot Nothing, result.ToString(), "")
    '        End Using
    '    End Using
    'End Function



    Private Sub BindGrid()
        Dim dt As New DataTable()

        Using conn As New NpgsqlConnection(connStr)
            Using cmd As New NpgsqlCommand("SELECT * FROM Attend_Rating_qry", conn)
                Using da As New NpgsqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using
        End Using

        gvAttend.DataSource = dt
        gvAttend.DataBind()
    End Sub

    Protected Sub Bind_dropdown()
        'Dim connStr As String = System.Configuration.ConfigurationManager.ConnectionStrings("cnLocal_dedupe").ConnectionString
        Dim connStr As String = System.Configuration.ConfigurationManager.ConnectionStrings("cnSupa").ConnectionString
        Dim conn As New NpgsqlConnection
        conn.ConnectionString = connStr
        Dim cmd As New NpgsqlCommand
        cmd.Connection = conn
        conn.Open()

        '----manager dropdown
        Dim dtManager As New DataTable
        Dim daManager As New NpgsqlDataAdapter(cmd)
        cmd.CommandText = "SELECT Code, (Code || '-' || Description_2) As DirTeam From GeneralCodes Where CodeCategory = 'DirManager'"
        daManager.Fill(dtManager)

        ddManager_search.DataSource = dtManager
        ddManager_search.DataTextField = "DirTeam"      '"Description"
        ddManager_search.DataValueField = "Code"
        ddManager_search.DataBind()
        ddManager_search.Items.Insert(0, New ListItem("--Select Manager--", "0"))

        '----Team dropdown
        Dim dtTeam As New DataTable
        Dim daTeam As New NpgsqlDataAdapter(cmd)
        cmd.CommandText = "SELECT Code From GeneralCodes Where CodeCategory = 'Teams_Appro'"
        daTeam.Fill(dtTeam)

        ddTeam_search.DataSource = dtTeam
        ddTeam_search.DataTextField = "code"
        ddTeam_search.DataValueField = "code"
        ddTeam_search.DataBind()
        ddTeam_search.Items.Insert(0, New ListItem("--Select Team--", "0"))

        '----profession dropdown
        Dim dtProfession As New DataTable
        Dim daProfession As New NpgsqlDataAdapter(cmd)
        cmd.CommandText = "SELECT Code From GeneralCodes Where CodeCategory = 'profession'"
        daProfession.Fill(dtProfession)


        ddProfession_search.DataSource = dtProfession
        ddProfession_search.DataTextField = "code"
        ddProfession_search.DataValueField = "code"
        ddProfession_search.DataBind()
        ddProfession_search.Items.Insert(0, New ListItem("--Select Profession--", "0"))

        '----StaffStatus dropdown
        Dim dtStaffStatus As New DataTable
        Dim daStaffStatus As New NpgsqlDataAdapter(cmd)
        cmd.CommandText = "SELECT Code From GeneralCodes Where CodeCategory = 'StaffStatus'"
        daStaffStatus.Fill(dtStaffStatus)

        ddStatus_search.DataSource = dtStaffStatus
        ddStatus_search.DataTextField = "code"
        ddStatus_search.DataValueField = "code"
        ddStatus_search.DataBind()
        ddStatus_search.Items.Insert(0, New ListItem("--Select Status--", "0"))

        '----YearMonth dropdown
        Dim dtYearMonth As New DataTable
        Dim daYearMonth As New NpgsqlDataAdapter(cmd)
        cmd.CommandText = "SELECT theMonth FROM Attend_Rating_qry GROUP BY theMonth ORDER BY theMonth"
        daYearMonth.Fill(dtYearMonth)

        ddYearMonth.DataSource = dtYearMonth
        ddYearMonth.DataTextField = "theMonth"
        ddYearMonth.DataValueField = "theMonth"
        ddYearMonth.DataBind()
        ddYearMonth.Items.Insert(0, New ListItem("--Select YearMonth--", "0"))

        '----Product dropdown
        Dim dtProduct As New DataTable
        Dim daProduct As New NpgsqlDataAdapter(cmd)
        cmd.CommandText = "SELECT Code From GeneralCodes Where CodeCategory = 'product_hr'"
        daProduct.Fill(dtProduct)

        ddProduct_search.DataSource = dtProduct
        ddProduct_search.DataTextField = "code"
        ddProduct_search.DataValueField = "code"
        ddProduct_search.DataBind()
        ddProduct_search.Items.Insert(0, New ListItem("--Select Product--", "0"))

        conn.Close()
    End Sub
    Protected Sub gvAttend_RowCreated(sender As Object, e As GridViewRowEventArgs)
        'If e.Row.RowType <> DataControlRowType.Header Then
        '    Return
        'End If

        '' Ensure the banner shows even when the header hasn't been created yet.
        'Dim colCount As Integer = Math.Max(If(gvAttend.Columns Is Nothing, 0, gvAttend.Columns.Count), e.Row.Cells.Count)
        'If colCount <= 0 Then
        '    Return
        'End If

        'Dim bannerRow As New GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Normal)
        'Dim bannerCell As New TableCell() With {
        '    .ColumnSpan = colCount,
        '    .CssClass = "att-banner",
        '    .Text = "<span class='att-banner-month'>Attend Rating</span>"
        '}

        'bannerRow.Cells.Add(bannerCell)

        'Dim table As Table = TryCast(gvAttend.Controls(0), Table)
        'If table IsNot Nothing Then
        '    table.Rows.AddAt(0, bannerRow)
        'Else
        '    gvAttend.Controls(0).Controls.AddAt(0, bannerRow)
        'End If
    End Sub

    Protected Sub gvAttend_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        If e.Row.RowType <> DataControlRowType.DataRow Then
            Return
        End If

        For Each cell As TableCell In e.Row.Cells
            Dim raw As String = If(cell.Text, String.Empty)
            Dim text As String = NormalizeStatus(raw)

            Dim cssClass As String = Nothing
            If StatusToCss.TryGetValue(text, cssClass) Then
                cell.CssClass = (cell.CssClass & " " & cssClass).Trim()
            End If
        Next
    End Sub

    Private Shared Function NormalizeStatus(value As String) As String
        Dim s As String = System.Web.HttpUtility.HtmlDecode(value)

        s = If(s, String.Empty).Trim()

        s = s.Replace(ChrW(160), " ")
        s = Regex.Replace(s, "\s+", " ")

        Return s
    End Function


    Protected Sub btnApplySearch_Click(sender As Object, e As EventArgs) Handles btnApplySearch.Click
        Dim sqlSearch As String = "SELECT * FROM Attend_Rating_qry WHERE 1=1"

        If ddManager_search.SelectedIndex > 0 Then sqlSearch &= " AND DirManager='" & ddManager_search.SelectedValue & "'"
        If ddYearMonth.SelectedIndex > 0 Then sqlSearch &= " AND theMonth='" & ddYearMonth.SelectedValue & "'"
        If ddTeam_search.SelectedIndex > 0 Then sqlSearch &= " AND Team='" & ddTeam_search.SelectedValue & "'"
        'If ddProfession_search.SelectedIndex > 0 Then sqlSearch &= " AND Team_org='" & ddProfession_search.SelectedValue & "'"
        If ddStatus_search.SelectedIndex > 0 Then sqlSearch &= " AND Status='" & ddStatus_search.SelectedValue & "'"
        'If ddUserLevel_search.SelectedIndex > 0 Then sqlSearch &= " AND UserLevel='" & ddUserLevel_search.SelectedValue & "'"
        If ddProduct_search.SelectedIndex > 0 Then sqlSearch &= " AND Dept='" & ddProduct_search.SelectedValue & "'"

        If Not String.IsNullOrEmpty(name_search.Text) Then sqlSearch &= " AND UserName LIKE '%" & name_search.Text & "%'"
        'If Not String.IsNullOrEmpty(user_id_search.Text) Then sqlSearch &= " AND [emp id] = " & user_id_search.Text

        'Dim connStr As String = System.Configuration.ConfigurationManager.ConnectionStrings("cnLocal_dedupe").ConnectionString
        Dim connStr As String = System.Configuration.ConfigurationManager.ConnectionStrings("cnSupa").ConnectionString
        Using conn As New NpgsqlConnection(connStr)
            conn.Open()
            Dim da As New NpgsqlDataAdapter(sqlSearch, conn)
            Dim dt As New DataTable
            da.Fill(dt)
            gvAttend.DataSource = dt
            gvAttend.DataBind()
            lblMessage.Text = "Showing " & gvAttend.Rows.Count & " of " & dt.Rows.Count & " records."
            'lblMessage.Text = sqlSearch
            conn.Close()
        End Using
    End Sub

    Protected Sub btnClearFilter_Click(sender As Object, e As EventArgs) Handles btnClearFilter.Click
        Dim sqlSearch As String = "SELECT * FROM Attend_Rating_qry WHERE 1=1"

        ddManager_search.SelectedIndex = 0
        ddTeam_search.SelectedIndex = 0
        ddProfession_search.SelectedIndex = 0
        ddStatus_search.SelectedIndex = 1       'active
        ddYearMonth.SelectedIndex = 0
        ddProduct_search.SelectedIndex = 0          '3      'sales
        name_search.Text = ""

        'Dim connStr As String = System.Configuration.ConfigurationManager.ConnectionStrings("cnLocal_dedupe").ConnectionString
        Dim connStr As String = System.Configuration.ConfigurationManager.ConnectionStrings("cnSupa").ConnectionString
        Using conn As New NpgsqlConnection(connStr)
            conn.Open()
            Dim da As New NpgsqlDataAdapter(sqlSearch, conn)
            Dim dt As New DataTable
            da.Fill(dt)
            gvAttend.DataSource = dt
            gvAttend.DataBind()
            lblMessage.Text = "Showing " & gvAttend.Rows.Count & " of " & dt.Rows.Count & " records."
            conn.Close()
        End Using
    End Sub

    Protected Sub ddManager_search_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddManager_search.SelectedIndexChanged
        ApplyFilter()
    End Sub

    Protected Sub ddTeam_search_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddTeam_search.SelectedIndexChanged
        ApplyFilter()
    End Sub

    Protected Sub ddProduct_search_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddProduct_search.SelectedIndexChanged
        ApplyFilter()
    End Sub

    Protected Sub ddStatus_search_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddStatus_search.SelectedIndexChanged
        ApplyFilter()
    End Sub

    Protected Sub ddYearMonth_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddYearMonth.SelectedIndexChanged
        ApplyFilter()
    End Sub

    Sub ApplyFilter()
        If chkImm.Checked Then
            btnApplySearch_Click(Nothing, Nothing)
        End If
    End Sub
End Class