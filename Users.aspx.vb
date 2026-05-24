Imports System.Data.SqlClient
Imports Npgsql

Public Class Users
    Inherits System.Web.UI.Page
    Private selectedWindowsID As String
    Private sqlGridView1 As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Session("UserLoginID") = "khalid.takala"

        If Session("UserLoginID") = "" Or IsDBNull(Session("UserLoginID")) Then
            Response.Redirect("LoginPage.aspx")
        Else
            SessionID.Text = "[Name: " & Session("UserName") & "] [Windows_ID: " & Session("UserLoginID") & "] [Level: " & Session("UserLevel") & "]"
        End If

        If Session("UserLoginID") = "khalid.takala" Then
            btnDelete.Visible = True
        Else
            btnDelete.Visible = False
        End If

        ' Always wire client-side confirmation (only matters when button is visible).
        btnDelete.OnClientClick = "return confirm('Are you sure you want to delete this user?');"

        sqlGridView1 = "SELECT Windows_ID, UserName, DirManager, Dropped, Team_org as Position, Team, UserLevel, Remarks, CreatedOn, ModifiedOn FROM USERS"
        If Not IsPostBack Then
            'gvUsers_Fill()
            Bind_dropdown()
            'BindWindowsID()
        End If

        'If IsPostBack Then Exit Sub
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
            btnSave.Visible = False
            btnUpdate.Visible = False
            btnDelete.Visible = False
            btnNew.Visible = False
            ddManager_search.SelectedValue = Session("UserLoginID")
            Call btnApplySearch_Click(Nothing, Nothing)

        ElseIf Session("UserLevel") = "User" Then
            name_search.Text = Session("UserName")
            name_search.Enabled = False
            name_search.BackColor = System.Drawing.Color.LightGray          'CreatedOn.BackColor
            btnClearFilter.Visible = False
            btnApplySearch.Visible = False
            btnSave.Visible = False
            btnUpdate.Visible = False
            btnDelete.Visible = False
            btnNew.Visible = False
            Call btnApplySearch_Click(Nothing, Nothing)
        End If


        'BindWindowsID()
        'EmpID.Text = "2008"
        ''WindowsID.Text = "khalid.takala"
        'UserLoginID.Text = "KT2008"
        'UserName.Text = "Khalid Takala"
        'EmailAddress.Text = "Takala31@hotmail.com"
        'ddlStatus.SelectedValue = "Active"
        'Team.SelectedValue = "Sales"
        'Team_org.SelectedValue = "Admin"

    End Sub
    'Protected Sub Bind_dropdown_x()
    '    Dim connStr As String = System.Configuration.ConfigurationManager.ConnectionStrings("cnLocal_dedupe").ConnectionString
    '    Dim conn As New npgSqlConnection
    '    conn.ConnectionString = connStr
    '    Dim cmd As New NpgsqlCommand
    '    cmd.Connection = conn
    '    conn.Open()

    '    '----manager dropdown
    '    cmd.CommandText = "SELECT Code, Description From GeneralCodes Where CodeCategory = 'DirManager'"
    '    Dim dr_Managers1 As SqlDataReader = cmd.ExecuteReader()
    '    ddManager.DataSource = dr_Managers1
    '    ddManager.DataTextField = "Description"
    '    ddManager.DataValueField = "code"
    '    ddManager.DataBind()
    '    ddManager.Items.Insert(0, New ListItem("--Select Manager--", "0"))
    '    dr_Managers1.Close()

    '    '----manager_search dropdown
    '    cmd.CommandText = "SELECT Code, Description From GeneralCodes Where CodeCategory = 'DirManager'"
    '    Dim dr_Managers2 As SqlDataReader = cmd.ExecuteReader()
    '    ddManager_search.DataSource = dr_Managers2
    '    ddManager_search.DataTextField = "Description"
    '    ddManager_search.DataValueField = "code"
    '    ddManager_search.DataBind()
    '    ddManager_search.Items.Insert(0, New ListItem("--Select Manager--", "0"))
    '    dr_Managers2.Close()

    '    '----Team dropdown
    '    cmd.CommandText = "SELECT Code From GeneralCodes Where CodeCategory = 'Teams_Appro'"
    '    Dim dr_Team As SqlDataReader = cmd.ExecuteReader()
    '    Team.DataSource = dr_Team
    '    Team.DataTextField = "code"
    '    Team.DataValueField = "code"
    '    Team.DataBind()
    '    Team.Items.Insert(0, New ListItem("--Select Team--", "0"))
    '    dr_Team.Close()

    '    '----profession dropdown
    '    cmd.CommandText = "SELECT Code From GeneralCodes Where CodeCategory = 'profession'"
    '    Dim dr_Profession As SqlDataReader = cmd.ExecuteReader()
    '    Team_org.DataSource = dr_Profession
    '    Team_org.DataTextField = "code"
    '    Team_org.DataValueField = "code"
    '    Team_org.DataBind()
    '    Team_org.Items.Insert(0, New ListItem("--Select Proffession--", "0"))
    '    dr_Profession.Close()


    '    '----StaffStatus dropdown
    '    cmd.CommandText = "SELECT Code From GeneralCodes Where CodeCategory = 'StaffStatus'"
    '    Dim dr_StaffStatus As SqlDataReader = cmd.ExecuteReader()
    '    ddStatus.DataSource = dr_StaffStatus
    '    ddStatus.DataTextField = "code"
    '    ddStatus.DataValueField = "code"
    '    ddStatus.DataBind()
    '    ddStatus.Items.Insert(0, New ListItem("--Select Status--", "0"))
    '    dr_StaffStatus.Close()

    '    '----UserLevel dropdown
    '    cmd.CommandText = "SELECT Code From GeneralCodes Where CodeCategory = 'SystemRoles'"
    '    Dim dr_SystemRole As SqlDataReader = cmd.ExecuteReader()
    '    UserLevel.DataSource = dr_SystemRole
    '    UserLevel.DataTextField = "code"
    '    UserLevel.DataValueField = "code"
    '    UserLevel.DataBind()
    '    UserLevel.Items.Insert(0, New ListItem("--Select Level--", "0"))
    '    dr_SystemRole.Close()


    '    '----Product dropdown
    '    cmd.CommandText = "SELECT Code From GeneralCodes Where CodeCategory = 'product_hr'"
    '    Dim dr_product As SqlDataReader = cmd.ExecuteReader()
    '    Product.DataSource = dr_product
    '    Product.DataTextField = "code"
    '    Product.DataValueField = "code"
    '    Product.DataBind()
    '    dr_product.Close()

    'End Sub

    Protected Sub Bind_dropdown()
        Dim connStr As String = System.Configuration.ConfigurationManager.ConnectionStrings("cnSupa").ConnectionString
        Dim conn As New NpgsqlConnection
        conn.ConnectionString = connStr
        conn.Open()
        Dim cmd As New NpgsqlCommand
        cmd.Connection = conn

        '----manager dropdown
        Dim dtManager As New DataTable
        Dim daManager As New NpgsqlDataAdapter(cmd)
        cmd.CommandText = "SELECT Code, Description From GeneralCodes Where CodeCategory = 'DirManager'"
        daManager.Fill(dtManager)

        ddManager.DataSource = dtManager
        ddManager.DataTextField = "Description"
        ddManager.DataValueField = "Code"
        ddManager.DataBind()
        ddManager.Items.Insert(0, New ListItem("--Select Manager--", "0"))

        ddManager_search.DataSource = dtManager
        ddManager_search.DataTextField = "Description"
        ddManager_search.DataValueField = "Code"
        ddManager_search.DataBind()
        ddManager_search.Items.Insert(0, New ListItem("--Select Manager--", "0"))

        '----Team dropdown
        Dim dtTeam As New DataTable
        Dim daTeam As New NpgsqlDataAdapter(cmd)
        cmd.CommandText = "SELECT Code From GeneralCodes Where CodeCategory = 'Teams_Appro'"
        daTeam.Fill(dtTeam)

        Team.DataSource = dtTeam
        Team.DataTextField = "code"
        Team.DataValueField = "code"
        Team.DataBind()
        Team.Items.Insert(0, New ListItem("--Select Team--", "0"))

        ddTeam_search.DataSource = dtTeam
        ddTeam_search.DataTextField = "code"
        ddTeam_search.DataValueField = "code"
        ddTeam_search.DataBind()
        ddTeam_search.Items.Insert(0, New ListItem("--Select Team--", "0"))


        '----profession dropdown
        Dim dtProfession As New DataTable
        Dim daProfession As New NpgsqlDataAdapter(cmd)
        'cmd.CommandText = "SELECT Code From GeneralCodes Where CodeCategory = 'Profession'"
        cmd.CommandText = "SELECT Code From GeneralCodes Where lower(CodeCategory) = lower('profession')"
        daProfession.Fill(dtProfession)

        Team_org.DataSource = dtProfession
        Team_org.DataTextField = "code"
        Team_org.DataValueField = "code"
        Team_org.DataBind()
        Team_org.Items.Insert(0, New ListItem("--Select Profession--", "0"))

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

        ddStatus.DataSource = dtStaffStatus
        ddStatus.DataTextField = "code"
        ddStatus.DataValueField = "code"
        ddStatus.DataBind()
        ddStatus.Items.Insert(0, New ListItem("--Select Status--", "0"))

        ddStatus_search.DataSource = dtStaffStatus
        ddStatus_search.DataTextField = "code"
        ddStatus_search.DataValueField = "code"
        ddStatus_search.DataBind()
        ddStatus_search.Items.Insert(0, New ListItem("--Select Status--", "0"))

        '----UserLevel dropdown
        Dim dtUserLevel As New DataTable
        Dim daUserLevel As New NpgsqlDataAdapter(cmd)
        cmd.CommandText = "SELECT Code From GeneralCodes Where CodeCategory = 'SystemRoles'"
        daUserLevel.Fill(dtUserLevel)

        UserLevel.DataSource = dtUserLevel
        UserLevel.DataTextField = "code"
        UserLevel.DataValueField = "code"
        UserLevel.DataBind()
        UserLevel.Items.Insert(0, New ListItem("--Select Role--", "0"))

        ddUserLevel_search.DataSource = dtUserLevel
        ddUserLevel_search.DataTextField = "code"
        ddUserLevel_search.DataValueField = "code"
        ddUserLevel_search.DataBind()
        ddUserLevel_search.Items.Insert(0, New ListItem("--Select Role--", "0"))


        '----Product dropdown
        Dim dtProduct As New DataTable
        Dim daProduct As New NpgsqlDataAdapter(cmd)
        'cmd.CommandText = "SELECT Code From GeneralCodes Where lower(CodeCategory) = lower('product_hr')"
        cmd.CommandText = "SELECT Code From GeneralCodes Where CodeCategory = ('Product_HR')"
        daProduct.Fill(dtProduct)

        Product.DataSource = dtProduct
        Product.DataTextField = "code"
        Product.DataValueField = "code"
        Product.DataBind()
        Product.Items.Insert(0, New ListItem("--Select Product--", "0"))

        ddProduct_search.DataSource = dtProduct
        ddProduct_search.DataTextField = "code"
        ddProduct_search.DataValueField = "code"
        ddProduct_search.DataBind()
        ddProduct_search.Items.Insert(0, New ListItem("--Select Product--", "0"))

    End Sub

    Sub gvUsers_Fill()
        Dim connStr As String = System.Configuration.ConfigurationManager.ConnectionStrings("cnSupa").ConnectionString

        Using conn As New NpgsqlConnection(connStr)
            conn.Open()
            'Dim da As New SqlDataAdapter(sqlGridView1 & " ORDER BY ModifiedOn DESC", conn)
            Dim da As New NpgsqlDataAdapter(sqlGridView1, conn)
            Dim dt As New DataTable : da.Fill(dt)
            gvUsers.DataSource = dt : gvUsers.DataBind()
        End Using


        'Dim connStr As String = System.Configuration.ConfigurationManager.ConnectionStrings("cnLocal_dedupe").ConnectionString
        'Using conn As New npgSqlConnection(connStr)
        '    conn.Open()
        '    'Dim da As New SqlDataAdapter(sqlGridView1 & " ORDER BY ModifiedOn DESC", conn)
        '    Dim da As New SqlDataAdapter(sqlGridView1, conn)
        '    Dim dt As New DataTable : da.Fill(dt)
        '    gvUsers.DataSource = dt : gvUsers.DataBind()
        'End Using
    End Sub
    Protected Sub gvUsers_SelectedIndexChanged(sender As Object, e As EventArgs) Handles gvUsers.SelectedIndexChanged
        selectedWindowsID = gvUsers.SelectedDataKey.Value.ToString()
        btnRetrieve_Click(Nothing, Nothing)
    End Sub

    Protected Sub gvUsers_Sorting(sender As Object, e As GridViewSortEventArgs) Handles gvUsers.Sorting
        Dim sortExpression As String = e.SortExpression

        Dim sortDirection As String = TryCast(ViewState("gvUsers_SortDirection"), String)
        If String.Equals(sortDirection, "ASC", StringComparison.OrdinalIgnoreCase) Then
            sortDirection = "DESC"
        Else
            sortDirection = "ASC"
        End If

        ViewState("gvUsers_SortDirection") = sortDirection
        ViewState("gvUsers_SortExpression") = sortExpression

        sqlGridView1 = "SELECT Windows_ID, UserName, DirManager, Dropped, Team_org as Position, Team, UserLevel, Remarks, CreatedOn, ModifiedOn FROM USERS ORDER BY " & sortExpression & " " & sortDirection
        gvUsers_Fill()
    End Sub

    Protected Sub btnRetrieve_Click(sender As Object, e As EventArgs) Handles btnRetrieve.Click
        'Dim selectedWindowsID As String = ddManagers.SelectedValue
        If String.IsNullOrEmpty(selectedWindowsID) Then
            lblMessage.Text = "Please select a Windows ID."
            Exit Sub
        End If

        Dim connStr As String = System.Configuration.ConfigurationManager.ConnectionStrings("cnSupa").ConnectionString
        Using conn As New NpgsqlConnection(connStr)
            Dim query As String = "SELECT * FROM USERS WHERE Windows_ID = @WindowsID"
            Dim cmd As New NpgsqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@WindowsID", selectedWindowsID)
            conn.Open()
            Dim dr As NpgsqlDataReader = cmd.ExecuteReader()
            If dr.Read() Then
                EmpID.Text = dr("emp_id").ToString()
                UserLoginID.Text = dr("UserLoginID").ToString()
                UserName.Text = dr("UserName").ToString()
                EmailAddress.Text = dr("EmailAddress").ToString()
                WindowsID.Text = dr("Windows_ID").ToString() : WindowsID.ReadOnly = True : WindowsID.BackColor = CreatedOn.BackColor
                ProfileCode_Full.Text = dr("ProfileCode_Full").ToString()
                DoorAccess.Text = dr("DoorAccess_ID").ToString()

                ' `dob` has TextMode="Date" => must be yyyy-MM-dd to display in browser.
                If dr.IsDBNull(dr.GetOrdinal("DOB")) Then
                    dob.Text = ""
                Else
                    Dim dobValue As DateTime = Convert.ToDateTime(dr("DOB"))
                    dob.Text = dobValue.ToString("yyyy-MM-dd")
                End If

                Sex.SelectedValue = dr("Sex").ToString()
                Team.SelectedValue = dr("Team").ToString()
                Product.SelectedValue = dr("Product").ToString()        '@@@@
                If Team_org.Items.FindByValue(dr("Team_org").ToString()) Is Nothing Then Team_org.SelectedIndex = 0 Else Team_org.SelectedValue = dr("Team_org").ToString()
                If ddManager.Items.FindByValue(dr("DirManager").ToString()) Is Nothing Then ddManager.SelectedIndex = 0 Else ddManager.SelectedValue = dr("DirManager").ToString()
                If UserLevel.Items.FindByValue(dr("UserLevel").ToString()) Is Nothing Then UserLevel.SelectedIndex = 0 Else UserLevel.SelectedValue = dr("UserLevel").ToString().Trim()
                ddStatus.SelectedValue = dr("Dropped").ToString()
                ExitDate.Text = dr("ExitDate").ToString()

                ' `ExitDate` has TextMode="Date" => must be yyyy-MM-dd to display in browser.
                If dr.IsDBNull(dr.GetOrdinal("ExitDate")) Then
                    ExitDate.Text = ""
                Else
                    Dim exitValue As DateTime = Convert.ToDateTime(dr("ExitDate"))
                    ExitDate.Text = exitValue.ToString("yyyy-MM-dd")
                End If

                ProfileDesc_Full.Text = dr("ProfileDesc_Full").ToString()
                NegativeList_Role.Text = dr("NegativeList_Role").ToString()
                Remarks.Text = dr("Remarks").ToString()

                CreatedOn.Text = dr("Createdon").ToString()
                CreatedBy.Text = dr("CreatedBy").ToString()
                ModifiedOn.Text = dr("Modifiedon").ToString()
                ModifiedBy.Text = dr("ModifiedBy").ToString()

                lblMessage.Text = "User data loaded."
            Else
                lblMessage.Text = "No user found for selected Windows ID."
            End If
            dr.Close()
        End Using
    End Sub


    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If Not Page.IsValid Then
            ' Validation failed, do not proceed
            lblMessage.Text = "Please fill all required fields."
            Exit Sub
        End If

        Dim connStr As String = System.Configuration.ConfigurationManager.ConnectionStrings("cnSupa").ConnectionString
        Using conn As New NpgsqlConnection(connStr)
            'Dim cmd As New NpgsqlCommand("INSERT INTO USERS ([EmpID], [UserLoginID], [UserName], [EmailAddress]) VALUES (@[EmpID], @[UserLoginID], @[UserName], @[EmailAddress])", conn)
            Dim cmd As New NpgsqlCommand("INSERT INTO USERS (" _
            & " emp_id, UserLoginID, UserName, EmailAddress, DirManager, Product, Remarks, Dropped, ProfileCode_A, ProfileCode_B, ProfileCode_LMS, " _
            & " Windows_ID, LMS_ROLE, Team_org, Team, UserLevel, DistProfileCode_B, DistAllowedSegment, DistAllowedProduct, DistFreshRepeat, ExitDate, ForceQuit, " _
            & " ProfileDesc_Full, ProfileCode_Full, NegativeList_Role, DoorAccess_ID, Sex, IsCounted_Synergy, DOB, CreatedOn, CreatedBy, ModifiedOn, ModifiedBy" _
            & " ) VALUES (" _
            & " @EmpID, @UserLoginID, @UserName, @EmailAddress, @DirManager, @Product, @Remarks, @Dropped, @ProfileCode_A, @ProfileCode_B, @ProfileCode_LMS, " _
            & " @Windows_ID, @LMS_ROLE, @Team_org, @Team, @UserLevel, @DistProfileCode_B, @DistAllowedSegment, @DistAllowedProduct, @DistFreshRepeat, @ExitDate, @ForceQuit, " _
            & " @ProfileDesc_Full, @ProfileCode_Full, @NegativeList_Role, @DoorAccess_ID, @Sex, @IsCounted_Synergy, @DOB, @CreatedOn, @CreatedBy, @ModifiedOn, @ModifiedBy" _
            & ")", conn)

            cmd.Parameters.AddWithValue("@EmpID", Convert.ToInt32(EmpID.Text))
            'cmd.Parameters.AddWithValue("@UserLoginID", UserLoginID.Text)
            cmd.Parameters.AddWithValue("@UserLoginID", WindowsID.Text)
            cmd.Parameters.AddWithValue("@UserName", UserName.Text)
            cmd.Parameters.AddWithValue("@EmailAddress", EmailAddress.Text)
            cmd.Parameters.AddWithValue("@DirManager", ddManager.Text)
            cmd.Parameters.AddWithValue("@Product", Product.SelectedValue)
            cmd.Parameters.AddWithValue("@Remarks", Remarks.Text)
            cmd.Parameters.AddWithValue("@Dropped", ddStatus.Text)
            cmd.Parameters.AddWithValue("@ProfileCode_A", 1)
            cmd.Parameters.AddWithValue("@ProfileCode_B", 2)
            cmd.Parameters.AddWithValue("@ProfileCode_LMS", 3)
            cmd.Parameters.AddWithValue("@Windows_ID", WindowsID.Text)
            cmd.Parameters.AddWithValue("@LMS_ROLE", "LMS_ROLE.Text")
            cmd.Parameters.AddWithValue("@Team_org", Team_org.SelectedValue)
            cmd.Parameters.AddWithValue("@Team", Team.SelectedValue)
            cmd.Parameters.AddWithValue("@UserLevel", UserLevel.SelectedValue)
            cmd.Parameters.AddWithValue("@DistProfileCode_B", 8)
            cmd.Parameters.AddWithValue("@DistAllowedSegment", "DistAllowedSegment.Text")
            cmd.Parameters.AddWithValue("@DistAllowedProduct", "DistAllowedProduct.Text")
            cmd.Parameters.AddWithValue("@DistFreshRepeat", "DistFreshRepeat.Text")
            cmd.Parameters.AddWithValue("@ExitDate", DBNull.Value)
            cmd.Parameters.AddWithValue("@ForceQuit", "0")      'ForceQuit.Checked) ' If ForceQuit is a CheckBox
            cmd.Parameters.AddWithValue("@ProfileDesc_Full", ProfileDesc_Full.Text)
            cmd.Parameters.AddWithValue("@ProfileCode_Full", ProfileCode_Full.Text)
            cmd.Parameters.AddWithValue("@NegativeList_Role", NegativeList_Role.Text)
            cmd.Parameters.AddWithValue("@DoorAccess_ID", DoorAccess.Text)
            cmd.Parameters.AddWithValue("@Sex", Sex.SelectedValue)
            cmd.Parameters.AddWithValue("@IsCounted_Synergy", "0")  'IsCounted_Synergy.Checked) ' If IsCounted_Synergy is a CheckBox
            cmd.Parameters.AddWithValue("@DOB", DBNull.Value)

            cmd.Parameters.AddWithValue("@CreatedOn", Now())
            cmd.Parameters.AddWithValue("@ModifiedOn", Now())
            cmd.Parameters.AddWithValue("@CreatedBy", "Khalid Takala")
            cmd.Parameters.AddWithValue("@ModifiedBy", "Khalid Takala")

            ' Add parameters for all other fields
            conn.Open()
            cmd.ExecuteNonQuery()
            lblMessage.Text = "User saved successfully."
            gvUsers.DataBind()
            'BindWindowsID()
            EmptyFields()
        End Using
    End Sub


    Protected Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If String.IsNullOrEmpty(WindowsID.Text) Then
            lblMessage.Text = "Windows ID Is required for update."
            Exit Sub
        End If

        Dim connStr As String = System.Configuration.ConfigurationManager.ConnectionStrings("cnSupa").ConnectionString
        Using conn As New NpgsqlConnection(connStr)
            Dim sql As String =
                "UPDATE USERS SET " &
                "emp_id=@EmpID, UserLoginID=@UserLoginID, UserName=@UserName, " &
                "EmailAddress=@EmailAddress, DirManager=@DirManager, " &
                "Product=@Product, Remarks=@Remarks, Dropped=@Dropped, " &
                "ProfileCode_Full=@ProfileCode_Full, DoorAccess_ID=@DoorAccess_ID, " &
                "DOB=@DOB, Sex=@Sex, Team=@Team, Team_org=@Team_org, " &
                "UserLevel=@UserLevel, ExitDate=@ExitDate, ProfileDesc_Full=@ProfileDesc_Full, " &
                "NegativeList_Role=@NegativeList_Role, ModifiedOn=@ModifiedOn, ModifiedBy=@ModifiedBy " &
                "WHERE Windows_ID=@WindowsID"

            Dim cmd As New NpgsqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@EmpID", Convert.ToInt16(EmpID.Text))
            cmd.Parameters.AddWithValue("@UserLoginID", UserLoginID.Text)
            cmd.Parameters.AddWithValue("@UserName", UserName.Text)
            cmd.Parameters.AddWithValue("@EmailAddress", EmailAddress.Text)
            cmd.Parameters.AddWithValue("@DirManager", ddManager.SelectedValue)
            cmd.Parameters.AddWithValue("@Product", Product.SelectedValue)
            cmd.Parameters.AddWithValue("@Remarks", Remarks.Text)
            cmd.Parameters.AddWithValue("@Dropped", ddStatus.SelectedValue)
            cmd.Parameters.AddWithValue("@ProfileCode_Full", ProfileCode_Full.Text)
            cmd.Parameters.AddWithValue("@DoorAccess_ID", DoorAccess.Text)
            cmd.Parameters.AddWithValue("@DOB", Convert.ToDateTime(dob.Text))
            cmd.Parameters.AddWithValue("@Sex", Sex.SelectedValue)
            cmd.Parameters.AddWithValue("@Team", Team.SelectedValue)
            cmd.Parameters.AddWithValue("@Team_org", Team_org.SelectedValue)
            cmd.Parameters.AddWithValue("@UserLevel", UserLevel.SelectedValue)
            cmd.Parameters.AddWithValue("@ExitDate", Convert.ToDateTime(ExitDate.Text))
            cmd.Parameters.AddWithValue("@ProfileDesc_Full", ProfileDesc_Full.Text)
            cmd.Parameters.AddWithValue("@NegativeList_Role", NegativeList_Role.Text)
            cmd.Parameters.AddWithValue("@WindowsID", WindowsID.Text)

            cmd.Parameters.AddWithValue("@ModifiedBy", ModifiedBy.Text)
            cmd.Parameters.AddWithValue("@ModifiedOn", Now())

            conn.Open()
            Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
            If rowsAffected > 0 Then
                lblMessage.Text = "User updated successfully."
                'gvUsers.DataBind()
                Call btnApplySearch_Click(Nothing, Nothing)
            Else
                lblMessage.Text = "Update failed. No record found For this Windows ID."
            End If
        End Using
    End Sub

    Protected Sub BtnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If String.IsNullOrWhiteSpace(WindowsID.Text) Then
            lblMessage.Text = "Windows ID Is required For delete."
            Exit Sub
        End If

        Exit Sub


        'Dim connStr As String = System.Configuration.ConfigurationManager.ConnectionStrings("cnLocal_dedupe").ConnectionString
        'Using conn As New npgSqlConnection(connStr)
        '    Using cmd As New NpgsqlCommand("DELETE FROM USERS WHERE [Windows_ID] = @WindowsID", conn)
        '        cmd.Parameters.AddWithValue("@WindowsID", WindowsID.Text.Trim())

        '        conn.Open()

        '        Dim rowsAffected As Integer = cmd.ExecuteNonQuery()

        '        If rowsAffected > 0 Then
        '            lblMessage.Text = "User deleted successfully."
        '            gvUsers_Fill()
        '            EmptyFields()
        '        Else
        '            lblMessage.Text = "Delete failed. No record found For this Windows ID."
        '        End If
        '    End Using
        'End Using
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        EmptyFields()
        EmpID.Text = "2009" : DoorAccess.Text = "2009"
        WindowsID.Text = "KT2009_1" : WindowsID.ReadOnly = False : WindowsID.BackColor = UserName.BackColor
        ProfileCode_Full.Text = "profile xx"
        'UserLoginID.Text = "KT2009_1"
        UserName.Text = "Khalid Takala"
        EmailAddress.Text = "Takala9@hotmail.com"
        Product.SelectedValue = "Head Office"
        ddStatus.SelectedValue = "Active"
        'Team.SelectedValue = "Sales Team1"
        Team_org.SelectedValue = "Sales Agent"
        dob.Text = "1965-Feb-05"
        ddManager.SelectedValue = "avesh.khan"
        Sex.SelectedValue = "M"
        UserLevel.SelectedValue = "User"
        ProfileDesc_Full.Text = "15000"
        NegativeList_Role.Text = "050-6318065"
        Remarks.Text = "Joined On " & GetServerDateTime()

        CreatedOn.Text = Now
        CreatedBy.Text = "khalid takala"

        ModifiedOn.Text = Now
        ModifiedBy.Text = "khalid takala"
    End Sub
    'Protected Sub BindWindowsID()
    '    'Exit Sub
    '    Dim connStr As String = System.Configuration.ConfigurationManager.ConnectionStrings("cnLocal_dedupe").ConnectionString
    '    Dim conn As New npgSqlConnection(connStr)
    '    Dim cmd As New NpgsqlCommand("Select Code, Description From GeneralCodes Where CodeCategory = 'DirManager'", conn)
    '    conn.Open()
    '    Dim dr_Managers1 As SqlDataReader = cmd.ExecuteReader()
    '    ddManager.DataSource = dr_Managers1
    '    ddManager.DataTextField = "Description"
    '    ddManager.DataValueField = "code"
    '    ddManager.DataBind()
    '    dr_Managers1.Close()

    '    Dim dr_Managers2 As SqlDataReader = cmd.ExecuteReader()
    '    ddManagers_search.DataSource = dr_Managers2
    '    ddManagers_search.DataTextField = "Description"
    '    ddManagers_search.DataValueField = "code"
    '    ddManagers_search.DataBind()
    '    dr_Managers2.Close()
    '    ddManagers_search.Items.Insert(0, New ListItem("--Select Manager--", "0"))

    '    GridView1_Fill()



    '    System.Diagnostics.Debug.WriteLine(conn.ConnectionString)
    '    System.Diagnostics.Debug.WriteLine("DataReader State after first bind: " & dr_Managers2.IsClosed)
    '    System.Diagnostics.Debug.WriteLine("DataReader RecordsAffected after first bind: " & dr_Managers2.RecordsAffected)
    '    System.Diagnostics.Debug.WriteLine(ddManager.Items.Count & " items bound to ddManager.")
    '    'DataSource_users.SelectCommand = "SELECT [UserLoginID], [UserName], [DirManager], [Dropped], [Windows_ID], [Team_org], [Team], [Remarks], [CreatedOn], [CreatedBy], [ModifiedOn], [ModifiedBy] FROM [USERS] ORDER BY [ModifiedOn] DESC"
    '    'GridView1.DataBind()
    '    ' Optional: Add a "Select" placeholder
    'End Sub

    'Protected Sub cmdFill_Click1(sender As Object, e As EventArgs) Handles cmdFill.Click
    '    BindWindowsID()
    '    GridView1_Fill()
    '    Bind_dropdown()
    'End Sub

    Protected Sub gvUsers_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles gvUsers.PageIndexChanging
        gvUsers.PageIndex = e.NewPageIndex
        gvUsers_Fill()
    End Sub

    'Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
    '    Response.Redirect("webform1.aspx")
    '    MsgBox("hi")
    'End Sub

    Protected Sub ddManagers_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddManager_search.SelectedIndexChanged
        If chkImm.Checked Then
            btnApplySearch_Click(Nothing, Nothing)
        End If

        'Dim connStr As String = System.Configuration.ConfigurationManager.ConnectionStrings("cnLocal_dedupe").ConnectionString
        'Using conn As New npgSqlConnection(connStr)
        '    conn.Open()
        '    Dim sqlQuery As String
        '    'sqlQuery = "SELECT Windows_ID, UserName, DirManager, Dropped, Team_org as Position, Team, UserLevel, Remarks, ModifiedOn FROM USERS Where DirManager='" & ddManagers_search.SelectedValue & "'"              ' ORDER BY [ModifiedOn] DESC"
        '    sqlQuery = sqlGridView1 & " Where DirManager='" & ddManager_search.SelectedValue & "'"              ' ORDER BY [ModifiedOn] DESC"
        '    Dim da As New SqlDataAdapter(sqlQuery, conn)
        '    Dim dt As New DataTable : da.Fill(dt)
        '    GridView1.DataSource = dt : GridView1.DataBind()
        'End Using
    End Sub

    Protected Sub ddTeam_search_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddTeam_search.SelectedIndexChanged
        If chkImm.Checked Then btnApplySearch_Click(Nothing, Nothing)
    End Sub
    Protected Sub ddStatus_search_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddStatus_search.SelectedIndexChanged
        If chkImm.Checked Then btnApplySearch_Click(Nothing, Nothing)
    End Sub
    Protected Sub ddProfession_search_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddProfession_search.SelectedIndexChanged
        If chkImm.Checked Then btnApplySearch_Click(Nothing, Nothing)
    End Sub
    Protected Sub ddProduct_search_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddProduct_search.SelectedIndexChanged
        If chkImm.Checked Then btnApplySearch_Click(Nothing, Nothing)
    End Sub

    Protected Sub ddUserLevel_search_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddUserLevel_search.SelectedIndexChanged
        If chkImm.Checked Then btnApplySearch_Click(Nothing, Nothing)
    End Sub

    Protected Sub btnApplySearch_Click(sender As Object, e As EventArgs) Handles btnApplySearch.Click
        Dim sqlSearch As String = sqlGridView1 & " WHERE 1=1"

        If ddManager_search.SelectedIndex > 0 Then sqlSearch &= " AND DirManager='" & ddManager_search.SelectedValue & "'"
        If ddTeam_search.SelectedIndex > 0 Then sqlSearch &= " AND Team='" & ddTeam_search.SelectedValue & "'"
        If ddProfession_search.SelectedIndex > 0 Then sqlSearch &= " AND Team_org='" & ddProfession_search.SelectedValue & "'"
        If ddStatus_search.SelectedIndex > 0 Then sqlSearch &= " AND Dropped='" & ddStatus_search.SelectedValue & "'"
        If ddUserLevel_search.SelectedIndex > 0 Then sqlSearch &= " AND UserLevel='" & ddUserLevel_search.SelectedValue & "'"
        If ddProduct_search.SelectedIndex > 0 Then sqlSearch &= " AND Product='" & ddProduct_search.SelectedValue & "'"

        If Not String.IsNullOrEmpty(name_search.Text) Then sqlSearch &= " AND UserName iLIKE '%" & name_search.Text & "%'"
        If Not String.IsNullOrEmpty(user_id_search.Text) Then sqlSearch &= " AND [emp id] = " & user_id_search.Text

        Dim connStr As String = System.Configuration.ConfigurationManager.ConnectionStrings("cnSupa").ConnectionString
        Using conn As New NpgsqlConnection(connStr)
            conn.Open()
            Dim da As New NpgsqlDataAdapter(sqlSearch, conn)
            Dim dt As New DataTable
            da.Fill(dt)
            gvUsers.DataSource = dt
            gvUsers.DataBind()
            lblMessage.Text = "Showing " & gvUsers.Rows.Count & " of " & dt.Rows.Count & " records."
        End Using
    End Sub

    Protected Sub btnClearFilter_Click(sender As Object, e As EventArgs) Handles btnClearFilter.Click
        Dim sqlSearch As String = sqlGridView1 & " WHERE 1=1"

        ddManager_search.SelectedIndex = 0
        ddTeam_search.SelectedIndex = 0
        ddProfession_search.SelectedIndex = 0
        ddStatus_search.SelectedIndex = 1       'active
        ddUserLevel_search.SelectedIndex = 0
        ddProduct_search.SelectedIndex = 0          '3      'sales
        name_search.Text = ""


        Call EmptyFields()

        Dim connStr As String = System.Configuration.ConfigurationManager.ConnectionStrings("cnSupa").ConnectionString
        Using conn As New NpgsqlConnection(connStr)
            conn.Open()
            Dim da As New NpgsqlDataAdapter(sqlSearch, conn)
            Dim dt As New DataTable
            da.Fill(dt)
            gvUsers.DataSource = dt
            gvUsers.DataBind()
            lblMessage.Text = "Showing " & gvUsers.Rows.Count & " of " & dt.Rows.Count & " records."
        End Using
    End Sub

    Sub EmptyFields()
        ' After saving the user
        EmpID.Text = ""
        WindowsID.Text = ""
        UserLoginID.Text = ""
        UserName.Text = ""
        EmailAddress.Text = ""
        ddManager.SelectedIndex = 0
        Product.SelectedIndex = 0
        Remarks.Text = ""
        ddStatus.SelectedIndex = 0
        ProfileDesc_Full.Text = ""
        ProfileCode_Full.Text = ""
        NegativeList_Role.Text = ""
        DoorAccess.Text = ""
        Sex.SelectedIndex = 0
        Team.SelectedIndex = 0
        Team_org.SelectedIndex = 0
        UserLevel.SelectedIndex = 0
        ExitDate.Text = ""
        dob.Text = ""

        CreatedOn.Text = "" : CreatedBy.Text = ""
        ModifiedOn.Text = "" : ModifiedBy.Text = ""
    End Sub
End Class

