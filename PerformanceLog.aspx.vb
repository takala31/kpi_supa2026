Imports System.Data.SqlClient
Imports System.Configuration
Imports System.Web.ModelBinding
Imports Npgsql
Partial Class PerformanceLog
    Inherits System.Web.UI.Page

    ' Your connection string (from Web.config)
    'Dim connStr As String = ConfigurationManager.ConnectionStrings("cnLocal_dedupe").ConnectionString
    'Dim connStr As String = ConfigurationManager.ConnectionStrings("cnLocal_dedupe").ConnectionString
    Dim connStr As String = ConfigurationManager.ConnectionStrings("cnSupa").ConnectionString

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Session("UserLoginID") = "" Or IsDBNull(Session("UserLoginID")) Then
            Response.Redirect("LoginPage.aspx")
        Else
            SessionID.Text = "LoginName: " & Session("UserLoginID")
        End If

        If Session("UserLoginID") = "khalid.takala" Then
            btnDelete.Visible = True
        Else
            btnDelete.Visible = False
        End If

        If Not IsPostBack Then
            Call btnFillData_Click(Nothing, Nothing)
            ddManagersBind()
            Fill_ddDateFromTo()
            'LoadGrid()
        End If        'Call BindGrid()

        drpStaffID.Style("font-size") = "12px"
        ddManagers.Style("font-size") = "12px"
        ddStatus.Style("font-size") = "12px"
        ddDateRange.Style("font-size") = "12px"
        txtDate_from.Style("font-size") = "12px"
        txtDate_to.Style("font-size") = "12px"
        '------------------
        'For i As Integer = 0 To 30
        '    txtDate_from.Items.Add(DateTime.Today.AddDays(i).ToString("dd/MM/yyyy"))
        '    txtDate_to.Items.Add(DateTime.Today.AddDays(i).ToString("dd/MM/yyyy"))
        'Next


        'Call ddManagersBind()

        'If Not IsPostBack Then
        '    Dim conn As New npgSqlConnection(connStr)
        '    conn.Open()
        '    Dim cmd As New NpgsqlCommand("select * from KPI_Detailed_qry where EmployeeID=@EmployeeID", conn)
        '    cmd.Parameters.AddWithValue("@EmployeeID", Session("UserLoginID"))
        '    Dim dr As SqlDataReader = cmd.ExecuteReader()
        '    gvPerformanceLog.DataSource = dr
        '    gvPerformanceLog.DataBind()
        '    GetCount()
        'End If


    End Sub

    Sub ddManagersBind()
        Dim con As New NpgsqlConnection
        'con.ConnectionString = ConfigurationManager.ConnectionStrings("cnLocal_dedupe").ConnectionString
        'con.ConnectionString = ConfigurationManager.ConnectionStrings("cnLocal_dedupe").ConnectionString
        con.ConnectionString = ConfigurationManager.ConnectionStrings("cnSupa").ConnectionString
        con.Open()

        Dim cmd As New NpgsqlCommand
        cmd.Connection = con
        'cmd.CommandText = "Select DirManager from vManagers order by DirManager"
        cmd.CommandText = "SELECT Code From GeneralCodes Where CodeCategory = 'DirManager'"

        Dim drMangers As NpgsqlDataReader = cmd.ExecuteReader()
        ddManagers.DataSource = drMangers
        ddManagers.DataValueField = "Code"
        ddManagers.DataTextField = "Code"
        ddManagers.DataBind()

        con.Close()
        ddManagers.Items.Insert(0, New ListItem("-- Select Manager --", ""))

    End Sub

    Sub Fill_ddDateFromTo()
        ' Clear old items (if any)
        'txtDate_from.Items.Clear()

        ' --- Add fixed, named options ---
        ddDateRange.Items.Add("-- Select Date --")
        ddDateRange.Items.Add("Today")
        ddDateRange.Items.Add("Yesterday")
        ddDateRange.Items.Add("Before Yesterday")
        ddDateRange.Items.Add("This Month")
        ddDateRange.Items.Add("Last Month")

        ' --- Add actual date list (10 days back to today) ---
        'For i As Integer = -10 To 0
        '    txtDate_from.Items.Add(DateTime.Today.AddDays(i).ToString("dd/MM/yyyy"))
        '    txtDate_to.Items.Add(DateTime.Today.AddDays(i).ToString("dd/MM/yyyy"))
        'Next

        ' --- Auto-select "Today" ---
        ddDateRange.SelectedValue = "Today"
    End Sub

    Protected Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        'If drpStaffID.Text.Trim() <> "" And txtRemarks.Text.Trim() <> "" Then
        If UserLoginID.Text.Trim() <> "" And txtRemarks.Text.Trim() <> "" Then
            Using conn As New npgSqlConnection(connStr)
                Dim cmd As New NpgsqlCommand("INSERT INTO KPI_Detailed_qry (EmployeeID, Remarks, LoginDate, BookingDate, ReferenceNo, CustomerName, ContactEmail, CardType, Salary, Employer, ApplicationType, AttendStatus_General, Bank, Agents, TLName, AgentCall, TLCall, CreatedOn, CreatedBy, ModifiedOn, ModifiedBy) VALUES (@EmployeeID, @Remarks, @LoginDate, @BookingDate, @ReferenceNo, @CustomerName, @ContactEmail, @CardType, @Salary, @Employer, @ApplicationType, @AttendStatus_General, @Bank, @Agents, @TLName, @AgentCall, @TLCall, @CreatedOn, @CreatedBy, @ModifiedOn, @ModifiedBy)", conn)
                cmd.Parameters.AddWithValue("@EmployeeID", UserLoginID.Text)
                cmd.Parameters.AddWithValue("@Remarks", txtRemarks.Text.Trim())
                cmd.Parameters.AddWithValue("@LoginDate", txtLoginDate.Text.Trim())
                cmd.Parameters.AddWithValue("@BookingDate", txtBookingDate.Text.Trim())
                cmd.Parameters.AddWithValue("@ReferenceNo", txtReferenceNo.Text.Trim())
                cmd.Parameters.AddWithValue("@CustomerName", txtCustomerName.Text.Trim())
                cmd.Parameters.AddWithValue("@ContactEmail", txtContactEmail.Text.Trim())
                cmd.Parameters.AddWithValue("@CardType", txtCardType.Text.Trim())
                cmd.Parameters.AddWithValue("@Salary", txtSalary.Text.Trim())
                cmd.Parameters.AddWithValue("@Employer", txtEmployer.Text.Trim())
                cmd.Parameters.AddWithValue("@ApplicationType", txtApplicationType.Text.Trim())
                cmd.Parameters.AddWithValue("@AttendStatus_General", txtAttendStatus_General.Text.Trim())
                cmd.Parameters.AddWithValue("@Bank", txtBank.Text.Trim())
                cmd.Parameters.AddWithValue("@Agents", txtAgents.Text.Trim())
                cmd.Parameters.AddWithValue("@TLName", txtTLName.Text.Trim())
                cmd.Parameters.AddWithValue("@AgentCall", txtAgentCall.Text.Trim())
                cmd.Parameters.AddWithValue("@TLCall", txtTLCall.Text.Trim())
                cmd.Parameters.AddWithValue("@CreatedOn", txtCreatedOn.Text.Trim())
                cmd.Parameters.AddWithValue("@CreatedBy", txtCreatedBy.Text.Trim())
                cmd.Parameters.AddWithValue("@ModifiedOn", txtModifiedOn.Text.Trim())
                cmd.Parameters.AddWithValue("@ModifiedBy", txtModifiedBy.Text.Trim())
                conn.Open()
                cmd.ExecuteNonQuery()
            End Using

            lblMessage.Text = "Performance log added successfully!"

            Call btnFillData_Click(Nothing, Nothing)
            btnSaveChanges.Visible = True
            btnAdd.Visible = False

        Else
            lblMessage.Text = "Please enter both name and remarks."
            lblMessage.ForeColor = Drawing.Color.Red
        End If
        GetCount()
    End Sub
    Protected Sub gvPerformanceLog_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        'gvPerformanceLog.PageIndex = e.NewPageIndex
        'Call btnFillData_Click(Nothing, Nothing)
        BindGrid()
    End Sub
    Private Sub BindGrid()
        Dim conn As New npgSqlConnection(connStr)
        Dim cmdPerformance_Log As New NpgsqlCommand()

        Try
            conn.Open()
            cmdPerformance_Log.Connection = conn

            '-----------------------------
            If Session("UserLoginID") = "khalid.takala" Then
                cmdPerformance_Log.CommandText = "SELECT * FROM KPI_Detailed_qry ORDER BY EmployeeID"
                drpStaffID.Enabled = True

            Else
                cmdPerformance_Log.CommandText = "SELECT * FROM KPI_Detailed_qry WHERE EmployeeID = @EmployeeID"
                cmdPerformance_Log.Parameters.AddWithValue("@EmployeeID", Session("UserLoginID"))

            End If
            '-----------------------------

            ' 🔹 1st Reader — Performance Log
            Using drPerformance_Log As NpgsqlDataReader = cmdPerformance_Log.ExecuteReader()
                Dim dtPerformance As New DataTable()
                dtPerformance.Load(drPerformance_Log)   ' safer than binding reader directly
                gvPerformanceLog.DataSource = dtPerformance
                gvPerformanceLog.DataBind()
            End Using


        Catch ex As Exception
            Response.Write("Error: " & ex.Message)
        Finally
            conn.Close()
        End Try

        GetCount()



        'Dim connStr As String = ConfigurationManager.ConnectionStrings("cnLocal_dedupe").ConnectionString
        'Using conn As New npgSqlConnection(connStr)
        '    conn.Open()
        '    Dim sql As String = "SELECT [ID],[UserName],[BookingDate],[ReferenceNo],[CustomerName],[Employer],[CardType],[ApplicationType],[AttendStatus_General],[Bank],[Agents],[EmployeeID]
        '                     FROM [Performance_Log]
        '                     ORDER BY [BookingDate] DESC"
        '    Dim da As New SqlDataAdapter(sql, conn)
        '    Dim dt As New DataTable()
        '    da.Fill(dt)
        '    gvPerformanceLog.DataSource = dt
        '    gvPerformanceLog.DataBind()
        'End Using
    End Sub

    Private Sub LoadGrid()
        'Using conn As New npgSqlConnection(connStr)
        '    Dim da As New SqlDataAdapter("SELECT * FROM KPI_Detailed_qry ORDER BY ID DESC", conn)
        '    Dim dt As New DataTable
        '    da.Fill(dt)
        '    GridView1.DataSource = dt
        'gvPerformanceLog.DataBind()
        'End Using
    End Sub

    Protected Sub gvPerformanceLog_SelectedIndexChanged(sender As Object, e As EventArgs) Handles gvPerformanceLog.SelectedIndexChanged
        LoadRecordById(gvPerformanceLog.SelectedDataKey.Value)
        btnSaveChanges.Visible = True
        btnAdd.Visible = False
    End Sub

    Private Sub LoadRecordById(id As String)
        Dim conn As New NpgsqlConnection(connStr)
        conn.Open()
        Dim cmd As New NpgsqlCommand("Select * from KPI_Detailed_qry where EmployeeID='" & gvPerformanceLog.SelectedDataKey.Value & "'", conn)
        Dim reader As NpgsqlDataReader = cmd.ExecuteReader()
        If reader.Read() Then
            ' Example: set controls, handle DBNull as needed
            'Rec_ID.Text = If(IsDBNull(reader("ID")), "", reader("ID").ToString())
            Rec_ID.Text = If(IsDBNull(reader("EmployeeID")), "", reader("EmployeeID").ToString())
            'UserLoginID.Text = If(IsDBNull(reader("EmployeeID")), "", reader("EmployeeID").ToString())
            'drpStaffID.SelectedValue = If(IsDBNull(reader("EmployeeID")), "", reader("EmployeeID").ToString())
            'txtRemarks.Text = If(IsDBNull(reader("Remarks")), "", reader("Remarks").ToString())
            'txtLoginDate.Text = If(IsDBNull(reader("LoginDate")), "", reader("LoginDate").ToString())
            'txtBookingDate.Text = If(IsDBNull(reader("BookingDate")), "", reader("BookingDate").ToString())
            'txtReferenceNo.Text = If(IsDBNull(reader("ReferenceNo")), "", reader("ReferenceNo").ToString())
            'txtCustomerName.Text = If(IsDBNull(reader("CustomerName")), "", reader("CustomerName").ToString())
            'txtContactEmail.Text = If(IsDBNull(reader("ContactEmail")), "", reader("ContactEmail").ToString())
            'txtCardType.Text = If(IsDBNull(reader("CardType")), "", reader("CardType").ToString())
            'txtSalary.Text = If(IsDBNull(reader("Salary")), "", reader("Salary").ToString())
            'txtEmployer.Text = If(IsDBNull(reader("Employer")), "", reader("Employer").ToString())
            'txtApplicationType.Text = If(IsDBNull(reader("ApplicationType")), "", reader("ApplicationType").ToString())
            'txtAttendStatus_General.SelectedValue = If(IsDBNull(reader("AttendStatus_General")), "New", reader("AttendStatus_General").ToString())
            'txtBank.Text = If(IsDBNull(reader("Bank")), "", reader("Bank").ToString())
            'txtAgents.Text = If(IsDBNull(reader("Agents")), "", reader("Agents").ToString())
            'txtTLName.Text = If(IsDBNull(reader("TLName")), "", reader("TLName").ToString())
            'txtAgentCall.Text = If(IsDBNull(reader("AgentCall")), "", reader("AgentCall").ToString())
            'txtTLCall.Text = If(IsDBNull(reader("TLCall")), "", reader("TLCall").ToString())
            'txtCreatedOn.Text = If(IsDBNull(reader("CreatedOn")), "", reader("CreatedOn").ToString())
            'txtCreatedBy.Text = If(IsDBNull(reader("CreatedBy")), "", reader("CreatedBy").ToString())
            'txtModifiedOn.Text = If(IsDBNull(reader("ModifiedOn")), "", reader("ModifiedOn").ToString())
            'txtModifiedBy.Text = If(IsDBNull(reader("ModifiedBy")), "", reader("ModifiedBy").ToString())
        End If
        conn.Close()
        reader.Close()
        GetCount()


        'While drPerformanceLog.Read()
        '    Dim value = drPerformanceLog("ColumnName")
        'End While
        'drPerformanceLog.Close()

    End Sub

    Protected Sub btnSaveChanges_Click(sender As Object, e As EventArgs) Handles btnSaveChanges.Click
        If gvPerformanceLog.SelectedDataKey Is Nothing Then
            lblMessage.Text = "No record selected for update."
            lblMessage.ForeColor = Drawing.Color.Red
            Return
        End If

        Dim id As Integer = Convert.ToInt32(gvPerformanceLog.SelectedDataKey.Value)
        Using conn As New npgSqlConnection(connStr)
            Dim cmd As New NpgsqlCommand("UPDATE KPI_Detailed_qry SET EmployeeID=@EmployeeID, Remarks=@Remarks, LoginDate=@LoginDate, BookingDate=@BookingDate, ReferenceNo=@ReferenceNo, CustomerName=@CustomerName, ContactEmail=@ContactEmail, CardType=@CardType, Salary=@Salary, Employer=@Employer, ApplicationType=@ApplicationType, AttendStatus_General=@AttendStatus_General, Bank=@Bank, Agents=@Agents, TLName=@TLName, AgentCall=@AgentCall, TLCall=@TLCall, CreatedOn=@CreatedOn, CreatedBy=@CreatedBy, ModifiedOn=@ModifiedOn, ModifiedBy=@ModifiedBy WHERE ID=@ID", conn)
            cmd.Parameters.AddWithValue("@EmployeeID", drpStaffID.SelectedValue)
            cmd.Parameters.AddWithValue("@Remarks", txtRemarks.Text.Trim())
            cmd.Parameters.AddWithValue("@LoginDate", txtLoginDate.Text.Trim())
            cmd.Parameters.AddWithValue("@BookingDate", txtBookingDate.Text.Trim())
            cmd.Parameters.AddWithValue("@ReferenceNo", txtReferenceNo.Text.Trim())
            cmd.Parameters.AddWithValue("@CustomerName", txtCustomerName.Text.Trim())
            cmd.Parameters.AddWithValue("@ContactEmail", txtContactEmail.Text.Trim())
            cmd.Parameters.AddWithValue("@CardType", txtCardType.Text.Trim())
            cmd.Parameters.AddWithValue("@Salary", txtSalary.Text.Trim())
            cmd.Parameters.AddWithValue("@Employer", txtEmployer.Text.Trim())
            cmd.Parameters.AddWithValue("@ApplicationType", txtApplicationType.Text.Trim())
            cmd.Parameters.AddWithValue("@AttendStatus_General", txtAttendStatus_General.SelectedValue)
            cmd.Parameters.AddWithValue("@Bank", txtBank.Text.Trim())
            cmd.Parameters.AddWithValue("@Agents", txtAgents.Text.Trim())
            cmd.Parameters.AddWithValue("@TLName", txtTLName.Text.Trim())
            cmd.Parameters.AddWithValue("@AgentCall", txtAgentCall.Text.Trim())
            cmd.Parameters.AddWithValue("@TLCall", txtTLCall.Text.Trim())
            cmd.Parameters.AddWithValue("@CreatedOn", txtCreatedOn.Text.Trim())
            cmd.Parameters.AddWithValue("@CreatedBy", txtCreatedBy.Text.Trim())
            cmd.Parameters.AddWithValue("@ModifiedOn", Now())           'txtModifiedOn.Text.Trim())
            cmd.Parameters.AddWithValue("@ModifiedBy", txtModifiedBy.Text.Trim())
            cmd.Parameters.AddWithValue("@ID", id)
            conn.Open()
            cmd.ExecuteNonQuery()
        End Using

        lblMessage.Text = "Record updated successfully!"
        lblMessage.ForeColor = Drawing.Color.Green
        'btnSaveChanges.Visible = False
        Call btnFillData_Click(Nothing, Nothing)
    End Sub

    Protected Sub cmdNew_Click(sender As Object, e As EventArgs) Handles cmdNew.Click
        lblMessage.Text = "Ready for new record entry"

        If chkInitialValues.Checked = True Then
            Rec_ID.Text = ""
            'drpStaffID.SelectedValue = Session("UserLoginID")
            'txtStaffName.Text = DLookup("Users", "UserName", "UserLoginID='" & Session("UserLoginID") & "'")
            'UserLoginID.Text = Session("UserLoginID")
            txtStaffName.Text = drpStaffID.SelectedItem.Text         'DLookup("Users", "UserName", "UserLoginID='" & Session("UserLoginID") & "'")
            UserLoginID.Text = drpStaffID.SelectedValue         'Session("UserLoginID")
            txtRemarks.Text = "New Case"
            txtLoginDate.Text = Now()
            txtBookingDate.Text = ""
            txtReferenceNo.Text = "123456"
            txtCustomerName.Text = "Customer_1"
            txtContactEmail.Text = "Customer_1@hotmail.com"
            txtCardType.Text = "Golden"
            txtSalary.Text = "25000"
            txtEmployer.Text = "Appro"
            txtApplicationType.Text = "Type B"
            txtAttendStatus_General.Text = "Initiated"
            txtBank.Text = "HSBC"
            txtAgents.Text = "agent"
            txtTLName.Text = "Ali"
            txtAgentCall.Text = "No"
            txtTLCall.Text = "No"
            txtCreatedOn.Text = Now()
            txtCreatedBy.Text = "kt"
            txtModifiedOn.Text = Now()
            txtModifiedBy.Text = "kt"
        Else
            Rec_ID.Text = ""
            'drpStaffID.SelectedValue = -1
            txtRemarks.Text = ""
            txtLoginDate.Text = ""
            txtBookingDate.Text = ""
            txtReferenceNo.Text = ""
            txtCustomerName.Text = ""
            txtContactEmail.Text = ""
            txtCardType.Text = ""
            txtSalary.Text = ""
            txtEmployer.Text = ""
            txtApplicationType.Text = ""
            txtAttendStatus_General.Text = "-- Select Status --"
            txtBank.Text = ""
            txtAgents.Text = ""
            txtTLName.Text = ""
            txtAgentCall.Text = ""
            txtTLCall.Text = ""
            txtCreatedOn.Text = ""
            txtCreatedBy.Text = ""
            txtModifiedOn.Text = ""
            txtModifiedBy.Text = ""
        End If
        btnSaveChanges.Visible = False
        btnAdd.Visible = True
    End Sub

    Protected Sub drpStaffID_SelectedIndexChanged_WW(sender As Object, e As EventArgs) Handles drpStaffID.SelectedIndexChanged
        Exit Sub

        Dim conn As New npgSqlConnection(connStr)      'only for admin users
        conn.Open()

        Dim cmd As New NpgsqlCommand("select * from KPI_Detailed_qry where EmployeeID=@EmployeeID ORDER BY id DESC", conn)
        cmd.Parameters.AddWithValue("@EmployeeID", drpStaffID.SelectedValue)

        ' Use SqlDataAdapter (supports paging)
        Dim adPerformanceLog As New NpgsqlDataAdapter(cmd)
        Dim dt As New DataTable()
        adPerformanceLog.Fill(dt)

        ' Bind to GridView
        gvPerformanceLog.DataSource = dt
        gvPerformanceLog.DataBind()

        GetCount()
    End Sub

    Protected Sub btnFillData_Click(sender As Object, e As EventArgs) Handles btnFillData.Click
        Dim conn As New npgSqlConnection(connStr)
        Dim cmdPerformance_Log As New NpgsqlCommand()
        Dim cmdUsers As New NpgsqlCommand()

        Try
            conn.Open()
            cmdPerformance_Log.Connection = conn
            cmdUsers.Connection = conn

            '-----------------------------
            If Session("UserLoginID") = "khalid.takala" Then
                cmdPerformance_Log.CommandText = "SELECT * FROM KPI_Detailed_qry ORDER BY EmployeeID"
                cmdUsers.CommandText = "SELECT [UserLoginID], [UserName], [DirManager] FROM [USERS] ORDER BY UserName"
                drpStaffID.Enabled = True

            Else
                cmdPerformance_Log.CommandText = "SELECT * FROM KPI_Detailed_qry WHERE EmployeeID = @EmployeeID ORDER BY EmployeeID"
                cmdPerformance_Log.Parameters.AddWithValue("@EmployeeID", Session("UserLoginID"))

                cmdUsers.CommandText = "SELECT [UserLoginID], [UserName], [DirManager] FROM [USERS] WHERE UserLoginID = @UserLoginID"
                cmdUsers.Parameters.AddWithValue("@UserLoginID", Session("UserLoginID"))
                drpStaffID.Enabled = False
            End If
            '-----------------------------

            ' 🔹 1st Reader — Performance Log
            Using drPerformance_Log As NpgsqlDataReader = cmdPerformance_Log.ExecuteReader()
                Dim dtPerformance As New DataTable()
                dtPerformance.Load(drPerformance_Log)   ' safer than binding reader directly
                gvPerformanceLog.DataSource = dtPerformance
                gvPerformanceLog.DataBind()
            End Using

            ' 🔹 2nd Reader — Users dropdown
            Using drUsers As NpgsqlDataReader = cmdUsers.ExecuteReader()
                drpStaffID.DataSource = drUsers
                drpStaffID.DataTextField = "UserName"
                drpStaffID.DataValueField = "UserLoginID"
                drpStaffID.DataBind()
            End Using

            ' 🔹 Add "Select user" item after binding
            drpStaffID.Items.Insert(0, New ListItem("-- Select User --", 0))

            ' 🔹 3️⃣ Auto-select logged-in user (if exists in dropdown)
            Dim userID As String = Convert.ToString(Session("UserLoginID"))
            If drpStaffID.Items.FindByValue(userID) IsNot Nothing Then
                drpStaffID.SelectedValue = userID
            End If

        Catch ex As Exception
            Response.Write("Error: " & ex.Message)
        Finally
            conn.Close()
        End Try

        GetCount()

        cmdNew.Visible = True

        btnAdd.Visible = False
        btnSaveChanges.Visible = False
    End Sub


    Protected Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim conn As New npgSqlConnection(connStr)
        conn.Open()

        Dim cmd As New NpgsqlCommand("SELECT COUNT(*) FROM KPI_Detailed_qry WHERE id = @ID", conn)
        cmd.Parameters.AddWithValue("@ID", Rec_ID.Text)
        Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
        If count > 0 Then
            cmd.CommandText = "Delete from KPI_Detailed_qry where id=" & gvPerformanceLog.SelectedDataKey.Value
            cmd.ExecuteNonQuery()
            lblMessage.Text = "Record got deleted"

            Call btnFillData_Click(Nothing, Nothing)
            Call cmdNew_Click(Nothing, Nothing)
        Else
            lblMessage.Text = "Record does not exist"
        End If
        conn.Close()
        GetCount()
    End Sub


    Sub GetCount()
        Dim conn As New npgSqlConnection(connStr) : conn.Open()
        Dim cmd As New NpgsqlCommand("Select count(*) from KPI_Detailed_qry", conn)
        Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
        Counter.Text = count.ToString()
        conn.Close()

    End Sub

    Protected Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        ' Clear authentication/session
        Session.Clear()
        Session.Abandon()
        FormsAuthentication.SignOut()

        ' Redirect to login page
        Response.Redirect("LoginPage.aspx")
    End Sub

    Protected Sub ddManagers_SelectedIndexChanged_WW(sender As Object, e As EventArgs) Handles ddManagers.SelectedIndexChanged
        'Dim connStr As String = System.Configuration.ConfigurationManager.ConnectionStrings("cnLocal_dedupe").ConnectionString
        Dim connStr As String = System.Configuration.ConfigurationManager.ConnectionStrings("cnSupa").ConnectionString
        Using conn As New npgSqlConnection(connStr)
            conn.Open()
            Dim sqlQuery As String
            sqlQuery = "SELECT * FROM KPI_Detailed_qry Where DirManager='" & ddManagers.SelectedValue & "'"
            Dim da As New NpgsqlDataAdapter(sqlQuery, conn)
            Dim dt As New DataTable : da.Fill(dt)

            gvPerformanceLog.DataSource = dt : gvPerformanceLog.DataBind()
        End Using
    End Sub
    Protected Sub ddStatus_SelectedIndexChanged_WW(sender As Object, e As EventArgs) Handles ddStatus.SelectedIndexChanged
        'Dim connStr As String = System.Configuration.ConfigurationManager.ConnectionStrings("cnLocal_dedupe").ConnectionString
        Dim connStr As String = System.Configuration.ConfigurationManager.ConnectionStrings("cnSupa").ConnectionString
        Using conn As New NpgsqlConnection(connStr)
            conn.Open()
            Dim sqlQuery As String
            If ddStatus.SelectedValue.StartsWith("--") Then Exit Sub
            sqlQuery = "SELECT * FROM KPI_Detailed_qry Where AttendStatus_General='" & ddStatus.SelectedValue & "'"
            Dim da As New NpgsqlDataAdapter(sqlQuery, conn)
            Dim dt As New DataTable : da.Fill(dt)

            gvPerformanceLog.DataSource = dt : gvPerformanceLog.DataBind()
        End Using
    End Sub

    'Protected Sub txtDate_to_SelectedIndexChanged(sender As Object, e As EventArgs) Handles txtDate_to.SelectedIndexChanged
    '    LoadPerformanceLog()
    'End Sub


    'Protected Sub txtDate_from_SelectedIndexChanged(sender As Object, e As EventArgs) Handles txtDate_from.SelectedIndexChanged
    '    Dim selectedValue As String = txtDate_from.SelectedItem.Text
    '    Dim startDate As DateTime = DateTime.Today
    '    Dim endDate As DateTime = DateTime.Today

    '    Select Case selectedValue
    '        Case "Today"
    '            startDate = DateTime.Today
    '            endDate = DateTime.Today

    '        Case "Yesterday"
    '            startDate = DateTime.Today.AddDays(-1)
    '            endDate = DateTime.Today.AddDays(-1)

    '        Case "Last Week"
    '            startDate = DateTime.Today.AddDays(-7)
    '            endDate = DateTime.Today

    '        Case "This Month"
    '            startDate = New DateTime(DateTime.Today.Year, DateTime.Today.Month, 1)
    '            endDate = DateTime.Today

    '        Case "Last Month"
    '            Dim firstDayLastMonth As New DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-1)
    '        Dim lastDayLastMonth As DateTime = firstDayLastMonth.AddMonths(1).AddDays(-1)
    '            startDate = firstDayLastMonth
    '            endDate = lastDayLastMonth

    '        Case Else
    '            ' Try to parse custom date
    '            DateTime.TryParse(selectedValue, startDate)
    '            endDate = startDate
    '    End Select

    '    ' Example: show result (you can use these variables for SQL filter)
    '    lblRange.Text = $"From {startDate:dd/MM/yyyy} to {endDate:dd/MM/yyyy}"
    'End Sub

    '-------- SEARCH ------------------------
    Private Sub LoadPerformanceLog()
        'Dim connStr As String = ConfigurationManager.ConnectionStrings("cnLocal_dedupe").ConnectionString
        Dim connStr As String = System.Configuration.ConfigurationManager.ConnectionStrings("cnSupa").ConnectionString

        Using conn As New NpgsqlConnection(connStr)
            conn.Open()

            Dim sql As String = "SELECT * FROM KPI_Detailed_qry WHERE 1=1"

            ' 🔹 Combine filters dynamically only if selected
            If drpStaffID.SelectedIndex > 0 Then
                sql &= " AND EmployeeID = @EmployeeID"
            End If

            If ddManagers.SelectedIndex > 0 Then
                sql &= " AND DirManager = @DirManager"
            End If

            If ddStatus.SelectedIndex > 0 AndAlso Not ddStatus.SelectedValue.StartsWith("--") Then
                sql &= " AND AttendStatus_General = @AttendStatus_General"
            End If

            If txtDate_from.Text <> "" AndAlso txtDate_to.Text <> "" Then
                sql &= " AND theDate BETWEEN @DateFrom AND @DateTo"
            End If

            Dim da As New NpgsqlDataAdapter(sql, conn)
            da.SelectCommand.Parameters.Clear()

            ' 🔹 Add parameters safely (avoids SQL injection)
            If drpStaffID.SelectedIndex > 0 Then
                da.SelectCommand.Parameters.AddWithValue("@EmployeeID", drpStaffID.SelectedValue)
            End If
            If ddManagers.SelectedIndex > 0 Then
                da.SelectCommand.Parameters.AddWithValue("@DirManager", ddManagers.SelectedValue)
            End If
            If ddStatus.SelectedIndex > 0 Then
                da.SelectCommand.Parameters.AddWithValue("@AttendStatus_General", ddStatus.SelectedValue)
            End If
            If txtDate_from.Text <> "" AndAlso txtDate_to.Text <> "" Then
                da.SelectCommand.Parameters.AddWithValue("@DateFrom", DateTime.Parse(txtDate_from.Text))
                da.SelectCommand.Parameters.AddWithValue("@DateTo", DateTime.Parse(txtDate_to.Text))
            End If

            Dim dt As New DataTable()
            da.Fill(dt)

            Dim recordCount As Integer = dt.Rows.Count
            lblMessage.Text = "Records found: " & recordCount.ToString()

            gvPerformanceLog.DataSource = dt
            gvPerformanceLog.DataBind()
        End Using
    End Sub
    Protected Sub drpStaffID_SelectedIndexChanged(sender As Object, e As EventArgs) Handles drpStaffID.SelectedIndexChanged
        UserLoginID.Text = drpStaffID.SelectedValue
        txtStaffName.Text = DLookup("Users", "UserName", "UserLoginID='" & drpStaffID.SelectedValue & "'")
        LoadPerformanceLog()
    End Sub

    Protected Sub ddManagers_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddManagers.SelectedIndexChanged
        LoadPerformanceLog()
    End Sub

    Protected Sub ddStatus_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddStatus.SelectedIndexChanged
        LoadPerformanceLog()
    End Sub

    'Protected Sub ddDateFrom_SelectedIndexChanged(sender As Object, e As EventArgs) Handles txtDate_from.SelectedIndexChanged
    '    LoadPerformanceLog()
    'End Sub

    'Protected Sub ddDateTo_SelectedIndexChanged(sender As Object, e As EventArgs) Handles txtDate_to.SelectedIndexChanged
    '    LoadPerformanceLog()
    'End Sub

    Protected Sub ddDateRange_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddDateRange.SelectedIndexChanged
        Dim selectedValue As String = ddDateRange.SelectedItem.Text
        Dim startDate As DateTime = DateTime.MinValue
        Dim endDate As DateTime = DateTime.MinValue

        Select Case selectedValue
            Case "-- Select Date --"
                ' No date filter
                startDate = DateTime.MinValue
                endDate = DateTime.MinValue

            Case "Today"
                startDate = DateTime.Today
                endDate = DateTime.Today.AddHours(23.99)

            Case "Yesterday"
                startDate = DateTime.Today.AddHours(-23.99)
                endDate = DateTime.Today.AddHours(-0.1)

            Case "Before Yesterday"
                startDate = DateTime.Today.AddDays(-2)
                endDate = DateTime.Today.AddDays(-2)

            Case "This Month"
                startDate = New DateTime(DateTime.Today.Year, DateTime.Today.Month, 1)
                endDate = DateTime.Today

            Case "Last Month"
                startDate = New DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-1)
                endDate = New DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddDays(-1)

            Case Else
                ' If a manual date is selected or entered
                If Not DateTime.TryParse(selectedValue, startDate) Then
                    Exit Sub
                End If
                endDate = startDate
        End Select

        ' ✅ Set dropdown values if applicable
        If startDate <> DateTime.MinValue Then
            txtDate_from.Text = startDate.ToString("yyyy-MM-dd HH:mm:ss")
            txtDate_to.Text = endDate.ToString("yyyy-MM-dd HH:mm:ss")
        Else
            txtDate_from.Text = ""
            txtDate_to.Text = ""
        End If

        ' ✅ Reload your grid with a proper filter
        LoadPerformanceLog()
    End Sub


    Protected Sub txtDate_to_TextChanged(sender As Object, e As EventArgs) Handles txtDate_to.TextChanged
        LoadPerformanceLog()
    End Sub

    Protected Sub txtDate_from_TextChanged(sender As Object, e As EventArgs) Handles txtDate_from.TextChanged
        LoadPerformanceLog()
    End Sub
End Class


