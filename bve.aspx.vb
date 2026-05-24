Imports System.Data.SqlClient

Public Class bve
    Inherits System.Web.UI.Page
    Private selectedWindowsID As String
    Private sqlGridView1 As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        sqlGridView1 = "SELECT TOP 10 * FROM bve_qry"
        If Not IsPostBack Then
            GridView1_Fill()
            Bind_dropdown()
            'BindWindowsID()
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

    Protected Sub Bind_dropdown()
        Dim connStr As String = System.Configuration.ConfigurationManager.ConnectionStrings("cnLocal_dedupe").ConnectionString
        Dim conn As New SqlConnection
        conn.ConnectionString = connStr
        Dim cmd As New NpgsqlCommand
        cmd.Connection = conn
        conn.Open()

        '----manager dropdown
        Dim dtSource As New DataTable
        Dim daSource As New SqlDataAdapter(cmd)
        cmd.CommandText = "SELECT Code, (code + ' (' + Count + ')') DisplayCode From GeneralCodes_bve Where Category = 'Source'"
        daSource.Fill(dtSource)

        ddSource_search.DataSource = dtSource
        ddSource_search.DataTextField = "DisplayCode"
        ddSource_search.DataValueField = "Code"
        ddSource_search.DataBind()
        ddSource_search.Items.Insert(0, New ListItem("--Source Search--", "0"))

        '----Team dropdown
        Dim dtLegalType As New DataTable
        Dim daLegalType As New SqlDataAdapter(cmd)
        cmd.CommandText = "SELECT Code, (code + ' (' + Count + ')') DisplayCode From GeneralCodes_bve Where Category = 'legal_type'"
        daLegalType.Fill(dtLegalType)

        ddLegalType_search.DataSource = dtLegalType
        ddLegalType_search.DataTextField = "DisplayCode"
        ddLegalType_search.DataValueField = "code"
        ddLegalType_search.DataBind()
        ddLegalType_search.Items.Insert(0, New ListItem("--LegalType Search--", "0"))


        '----TL_Status dropdown
        Dim dtTL_Status As New DataTable
        Dim daTL_Status As New SqlDataAdapter(cmd)
        cmd.CommandText = "SELECT Code, (code + ' (' + Count + ')') DisplayCode From GeneralCodes_bve Where Category = 'Status'"
        daTL_Status.Fill(dtTL_Status)

        ddTL_Status_search.DataSource = dtTL_Status
        ddTL_Status_search.DataTextField = "DisplayCode"
        ddTL_Status_search.DataValueField = "code"
        ddTL_Status_search.DataBind()
        ddTL_Status_search.Items.Insert(0, New ListItem("--Status Search--", "0"))

        '----Activity_eng dropdown
        Dim dtActivityEng As New DataTable
        Dim daActivityEng As New SqlDataAdapter(cmd)
        cmd.CommandText = "SELECT Code, (code + ' (' + Count + ')') DisplayCode From GeneralCodes_bve Where Category = 'Activity_en'"
        daActivityEng.Fill(dtActivityEng)

        ddActivity_eng_search.DataSource = dtActivityEng
        ddActivity_eng_search.DataTextField = "DisplayCode"
        ddActivity_eng_search.DataValueField = "code"
        ddActivity_eng_search.DataBind()
        ddActivity_eng_search.Items.Insert(0, New ListItem("--Activity_eng Search--", "0"))

        '----UserLevel dropdown
        Dim dtEconomicDept As New DataTable
        Dim daEconomicDept As New SqlDataAdapter(cmd)
        cmd.CommandText = "SELECT Code, (code + ' (' + Count + ')') DisplayCode From GeneralCodes_bve Where Category = 'economic_department'"
        daEconomicDept.Fill(dtEconomicDept)

        ddEconomicDept_search.DataSource = dtEconomicDept
        ddEconomicDept_search.DataTextField = "DisplayCode"
        ddEconomicDept_search.DataValueField = "code"
        ddEconomicDept_search.DataBind()
        ddEconomicDept_search.Items.Insert(0, New ListItem("--Economic Dept Search--", "0"))

        ''----Product dropdown
        'Dim dtProduct As New DataTable
        'Dim daProduct As New SqlDataAdapter(cmd)
        'cmd.CommandText = "SELECT Code From GeneralCodes Where CodeCategory = 'product_hr'"
        'daProduct.Fill(dtProduct)

        'ddProduct_search.DataSource = dtProduct
        'ddProduct_search.DataTextField = "code"
        'ddProduct_search.DataValueField = "code"
        'ddProduct_search.DataBind()
        'ddProduct_search.Items.Insert(0, New ListItem("--Select Product--", "0"))

    End Sub

    Sub GridView1_Fill()
        Dim connStr As String = System.Configuration.ConfigurationManager.ConnectionStrings("cnLocal_dedupe").ConnectionString
        Using conn As New SqlConnection(connStr)
            conn.Open()
            'Dim da As New SqlDataAdapter(sqlGridView1 & " ORDER BY ModifiedOn DESC", conn)
            Dim da As New SqlDataAdapter(sqlGridView1, conn)
            Dim dt As New DataTable : da.Fill(dt)
            GridView1.DataSource = dt : GridView1.DataBind()

        End Using
    End Sub
    Protected Sub GridView1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView1.SelectedIndexChanged
        selectedWindowsID = GridView1.SelectedDataKey.Value.ToString()
        'btnRetrieve_Click(Nothing, Nothing)
    End Sub
    'Protected Sub btnRetrieve_Click(sender As Object, e As EventArgs) Handles btnRetrieve.Click
    '    'Dim selectedWindowsID As String = ddManagers.SelectedValue
    '    If String.IsNullOrEmpty(selectedWindowsID) Then
    '        lblMessage.Text = "Please select a Windows ID."
    '        Exit Sub
    '    End If

    '    Dim connStr As String = System.Configuration.ConfigurationManager.ConnectionStrings("cnLocal_dedupe").ConnectionString
    '    Using conn As New SqlConnection(connStr)
    '        Dim query As String = "SELECT * FROM USERS WHERE Windows_ID = @WindowsID"
    '        Dim cmd As New NpgsqlCommand(query, conn)
    '        cmd.Parameters.AddWithValue("@WindowsID", selectedWindowsID)
    '        conn.Open()
    '        Dim dr As SqlDataReader = cmd.ExecuteReader()
    '        If dr.Read() Then
    '            '    EmpID.Text = dr("Emp ID").ToString()
    '            '    UserLoginID.Text = dr("UserLoginID").ToString()
    '            '    UserName.Text = dr("UserName").ToString()
    '            '    EmailAddress.Text = dr("EmailAddress").ToString()
    '            '    WindowsID.Text = dr("Windows_ID").ToString() : WindowsID.ReadOnly = True : WindowsID.BackColor = CreatedOn.BackColor
    '            '    ProfileCode_Full.Text = dr("ProfileCode_Full").ToString()
    '            '    DoorAccess.Text = dr("DoorAccess_ID").ToString()
    '            '    dob.Text = dr("DOB").ToString
    '            '    Sex.SelectedValue = dr("Sex").ToString()
    '            '    Team.SelectedValue = dr("Team").ToString()
    '            '    Product.SelectedValue = dr("Product").ToString()
    '            '    If Team_org.Items.FindByValue(dr("Team_org").ToString()) Is Nothing Then Team_org.SelectedIndex = 0 Else Team_org.SelectedValue = dr("Team_org").ToString()
    '            '    If ddManager.Items.FindByValue(dr("DirManager").ToString()) Is Nothing Then ddManager.SelectedIndex = 0 Else ddManager.SelectedValue = dr("DirManager").ToString()
    '            '    If UserLevel.Items.FindByValue(dr("UserLevel").ToString()) Is Nothing Then UserLevel.SelectedIndex = 0 Else UserLevel.SelectedValue = dr("UserLevel").ToString().Trim()
    '            '    ddStatus.SelectedValue = dr("Dropped").ToString()
    '            '    ExitDate.Text = dr("ExitDate").ToString()
    '            '    ProfileDesc_Full.Text = dr("ProfileDesc_Full").ToString()
    '            '    NegativeList_Role.Text = dr("NegativeList_Role").ToString()
    '            '    Remarks.Text = dr("Remarks").ToString()

    '            '    CreatedOn.Text = dr("Createdon").ToString()
    '            '    CreatedBy.Text = dr("CreatedBy").ToString()
    '            '    ModifiedOn.Text = dr("Modifiedon").ToString()
    '            '    ModifiedBy.Text = dr("ModifiedBy").ToString()

    '            '    lblMessage.Text = "User data loaded."
    '        Else
    '            '    lblMessage.Text = "No user found for selected Windows ID."
    '        End If
    '        dr.Close()
    '    End Using
    'End Sub


    'Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
    '    If Not Page.IsValid Then
    '        ' Validation failed, do not proceed
    '        lblMessage.Text = "Please fill all required fields."
    '        Exit Sub
    '    End If

    '    Dim connStr As String = System.Configuration.ConfigurationManager.ConnectionStrings("cnLocal_dedupe").ConnectionString
    '    Using conn As New SqlConnection(connStr)
    '        'Dim cmd As New NpgsqlCommand("INSERT INTO USERS ([EmpID], [UserLoginID], [UserName], [EmailAddress]) VALUES (@[EmpID], @[UserLoginID], @[UserName], @[EmailAddress])", conn)
    '        Dim cmd As New NpgsqlCommand("INSERT INTO USERS (" _
    '        & " [Emp ID], UserLoginID, UserName, EmailAddress, DirManager, Product, Remarks, Dropped, ProfileCode_A, ProfileCode_B, ProfileCode_LMS, " _
    '        & " Windows_ID, LMS_ROLE, Team_org, Team, UserLevel, DistProfileCode_B, DistAllowedSegment, DistAllowedProduct, DistFreshRepeat, ExitDate, ForceQuit, " _
    '        & " ProfileDesc_Full, ProfileCode_Full, NegativeList_Role, DoorAccess_ID, Sex, IsCounted_Synergy, DOB, CreatedOn, CreatedBy, ModifiedOn, ModifiedBy" _
    '        & " ) VALUES (" _
    '        & " @EmpID, @UserLoginID, @UserName, @EmailAddress, @DirManager, @Product, @Remarks, @Dropped, @ProfileCode_A, @ProfileCode_B, @ProfileCode_LMS, " _
    '        & " @Windows_ID, @LMS_ROLE, @Team_org, @Team, @UserLevel, @DistProfileCode_B, @DistAllowedSegment, @DistAllowedProduct, @DistFreshRepeat, @ExitDate, @ForceQuit, " _
    '        & " @ProfileDesc_Full, @ProfileCode_Full, @NegativeList_Role, @DoorAccess_ID, @Sex, @IsCounted_Synergy, @DOB, @CreatedOn, @CreatedBy, @ModifiedOn, @ModifiedBy" _
    '        & ")", conn)

    '        cmd.Parameters.AddWithValue("@EmpID", EmpID.Text)
    '        'cmd.Parameters.AddWithValue("@UserLoginID", UserLoginID.Text)
    '        cmd.Parameters.AddWithValue("@UserLoginID", WindowsID.Text)
    '        cmd.Parameters.AddWithValue("@UserName", UserName.Text)
    '        cmd.Parameters.AddWithValue("@EmailAddress", EmailAddress.Text)
    '        cmd.Parameters.AddWithValue("@DirManager", ddManager.Text)
    '        cmd.Parameters.AddWithValue("@Product", Product.SelectedValue)
    '        cmd.Parameters.AddWithValue("@Remarks", Remarks.Text)
    '        cmd.Parameters.AddWithValue("@Dropped", ddStatus.Text)
    '        cmd.Parameters.AddWithValue("@ProfileCode_A", 1)
    '        cmd.Parameters.AddWithValue("@ProfileCode_B", 2)
    '        cmd.Parameters.AddWithValue("@ProfileCode_LMS", 3)
    '        cmd.Parameters.AddWithValue("@Windows_ID", WindowsID.Text)
    '        cmd.Parameters.AddWithValue("@LMS_ROLE", "LMS_ROLE.Text")
    '        cmd.Parameters.AddWithValue("@Team_org", Team_org.SelectedValue)
    '        cmd.Parameters.AddWithValue("@Team", Team.SelectedValue)
    '        cmd.Parameters.AddWithValue("@UserLevel", UserLevel.SelectedValue)
    '        cmd.Parameters.AddWithValue("@DistProfileCode_B", 8)
    '        cmd.Parameters.AddWithValue("@DistAllowedSegment", "DistAllowedSegment.Text")
    '        cmd.Parameters.AddWithValue("@DistAllowedProduct", "DistAllowedProduct.Text")
    '        cmd.Parameters.AddWithValue("@DistFreshRepeat", "DistFreshRepeat.Text")
    '        cmd.Parameters.AddWithValue("@ExitDate", ExitDate.Text)
    '        cmd.Parameters.AddWithValue("@ForceQuit", "0")      'ForceQuit.Checked) ' If ForceQuit is a CheckBox
    '        cmd.Parameters.AddWithValue("@ProfileDesc_Full", ProfileDesc_Full.Text)
    '        cmd.Parameters.AddWithValue("@ProfileCode_Full", ProfileCode_Full.Text)
    '        cmd.Parameters.AddWithValue("@NegativeList_Role", NegativeList_Role.Text)
    '        cmd.Parameters.AddWithValue("@DoorAccess_ID", DoorAccess.Text)
    '        cmd.Parameters.AddWithValue("@Sex", Sex.SelectedValue)
    '        cmd.Parameters.AddWithValue("@IsCounted_Synergy", "0")  'IsCounted_Synergy.Checked) ' If IsCounted_Synergy is a CheckBox
    '        cmd.Parameters.AddWithValue("@DOB", dob.Text)

    '        cmd.Parameters.AddWithValue("@CreatedOn", Now())
    '        cmd.Parameters.AddWithValue("@ModifiedOn", Now())
    '        cmd.Parameters.AddWithValue("@CreatedBy", "Khalid Takala")
    '        cmd.Parameters.AddWithValue("@ModifiedBy", "Khalid Takala")

    '        ' Add parameters for all other fields
    '        conn.Open()
    '        cmd.ExecuteNonQuery()
    '        lblMessage.Text = "User saved successfully."
    '        GridView1.DataBind()
    '        'BindWindowsID()
    '        EmptyFields()
    '    End Using
    'End Sub


    'Protected Sub BtnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
    '    If String.IsNullOrEmpty(WindowsID.Text) Then
    '        lblMessage.Text = "Windows ID Is required for update."
    '        Exit Sub
    '    End If

    '    Dim connStr As String = System.Configuration.ConfigurationManager.ConnectionStrings("cnLocal_dedupe").ConnectionString
    '    Using conn As New SqlConnection(connStr)
    '        Dim cmd As New NpgsqlCommand("UPDATE USERS SET [Emp ID]=@EmpID, [UserLoginID]=@UserLoginID, [UserName]=@UserName, [EmailAddress]=@EmailAddress, [DirManager]=@DirManager, [Product]=@Product, [Remarks]=@Remarks, [Dropped]=@Dropped, [ProfileCode_Full]=@ProfileCode_Full, [DoorAccess_ID]=@DoorAccess_ID, [DOB]=@DOB, [Sex]=@Sex, [Team]=@Team, [Team_org]=@Team_org, [UserLevel]=@UserLevel, [ExitDate]=@ExitDate, [ProfileDesc_Full]=@ProfileDesc_Full, [NegativeList_Role]=@NegativeList_Role WHERE [Windows_ID]=@WindowsID", conn)
    '        cmd.Parameters.AddWithValue("@EmpID", EmpID.Text)
    '        cmd.Parameters.AddWithValue("@UserLoginID", UserLoginID.Text)
    '        cmd.Parameters.AddWithValue("@UserName", UserName.Text)
    '        cmd.Parameters.AddWithValue("@EmailAddress", EmailAddress.Text)
    '        cmd.Parameters.AddWithValue("@DirManager", ddManager.SelectedValue)
    '        cmd.Parameters.AddWithValue("@Product", Product.SelectedValue)
    '        cmd.Parameters.AddWithValue("@Remarks", Remarks.Text)
    '        cmd.Parameters.AddWithValue("@Dropped", ddStatus.SelectedValue)
    '        cmd.Parameters.AddWithValue("@ProfileCode_Full", ProfileCode_Full.Text)
    '        cmd.Parameters.AddWithValue("@DoorAccess_ID", DoorAccess.Text)
    '        cmd.Parameters.AddWithValue("@DOB", dob.Text)
    '        cmd.Parameters.AddWithValue("@Sex", Sex.SelectedValue)
    '        cmd.Parameters.AddWithValue("@Team", Team.SelectedValue)
    '        cmd.Parameters.AddWithValue("@Team_org", Team_org.SelectedValue)
    '        cmd.Parameters.AddWithValue("@UserLevel", UserLevel.SelectedValue)
    '        cmd.Parameters.AddWithValue("@ExitDate", ExitDate.Text)
    '        cmd.Parameters.AddWithValue("@ProfileDesc_Full", ProfileDesc_Full.Text)
    '        cmd.Parameters.AddWithValue("@NegativeList_Role", NegativeList_Role.Text)
    '        cmd.Parameters.AddWithValue("@WindowsID", WindowsID.Text)

    '        cmd.Parameters.AddWithValue("@ModifiedBy", ModifiedBy.Text)
    '        cmd.Parameters.AddWithValue("@ModifiedOn", Now())

    '        conn.Open()
    '        Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
    '        If rowsAffected > 0 Then
    '            lblMessage.Text = "User updated successfully."
    '            GridView1.DataBind()
    '        Else
    '            lblMessage.Text = "Update failed. No record found for this Windows ID."
    '        End If
    '    End Using
    'End Sub

    'Protected Sub BtnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
    '    If String.IsNullOrWhiteSpace(WindowsID.Text) Then
    '        lblMessage.Text = "Windows ID is required for delete."
    '        Exit Sub
    '    End If

    '    Dim connStr As String = System.Configuration.ConfigurationManager.ConnectionStrings("cnLocal_dedupe").ConnectionString

    '    Using conn As New SqlConnection(connStr)
    '        Using cmd As New NpgsqlCommand("DELETE FROM USERS WHERE [Windows_ID] = @WindowsID", conn)
    '            cmd.Parameters.AddWithValue("@WindowsID", WindowsID.Text.Trim())

    '            conn.Open()

    '            Dim rowsAffected As Integer = cmd.ExecuteNonQuery()

    '            If rowsAffected > 0 Then
    '                lblMessage.Text = "User deleted successfully."
    '                GridView1_Fill()
    '                EmptyFields()
    '            Else
    '                lblMessage.Text = "Delete failed. No record found for this Windows ID."
    '            End If
    '        End Using
    '    End Using
    'End Sub

    'Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
    '    EmptyFields()
    '    EmpID.Text = "2009" : DoorAccess.Text = "2009"
    '    WindowsID.Text = "KT2009_1" : WindowsID.ReadOnly = False : WindowsID.BackColor = UserName.BackColor
    '    ProfileCode_Full.Text = "profile xx"
    '    'UserLoginID.Text = "KT2009_1"
    '    UserName.Text = "Khalid Takala"
    '    EmailAddress.Text = "Takala9@hotmail.com"
    '    Product.SelectedValue = "Head Office"
    '    ddStatus.SelectedValue = "Active"
    '    Team.SelectedValue = "Sales Team1"
    '    Team_org.SelectedValue = "Sales Agent"
    '    dob.Text = "1965-Feb-05"
    '    ddManager.SelectedValue = "avesh.khan"
    '    Sex.SelectedValue = "M"
    '    UserLevel.SelectedValue = "User"
    '    ProfileDesc_Full.Text = "15000"
    '    NegativeList_Role.Text = "050-6318065"
    '    Remarks.Text = "Joined on " & GetServerDateTime()

    '    CreatedOn.Text = Now
    '    CreatedBy.Text = "khalid takala"

    '    ModifiedOn.Text = Now
    '    ModifiedBy.Text = "khalid takala"
    'End Sub
    'Protected Sub BindWindowsID()
    '    'Exit Sub
    '    Dim connStr As String = System.Configuration.ConfigurationManager.ConnectionStrings("cnLocal_dedupe").ConnectionString
    '    Dim conn As New SqlConnection(connStr)
    '    Dim cmd As New NpgsqlCommand("SELECT Code, Description From GeneralCodes Where CodeCategory = 'DirManager'", conn)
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


    'Sub EmptyFields()
    '    ' After saving the user
    '    EmpID.Text = ""
    '    WindowsID.Text = ""
    '    UserLoginID.Text = ""
    '    UserName.Text = ""
    '    EmailAddress.Text = ""
    '    ddManager.SelectedIndex = 0
    '    Product.SelectedIndex = 0
    '    Remarks.Text = ""
    '    ddStatus.SelectedIndex = 0
    '    ProfileDesc_Full.Text = ""
    '    ProfileCode_Full.Text = ""
    '    NegativeList_Role.Text = ""
    '    DoorAccess.Text = ""
    '    Sex.SelectedIndex = 0
    '    Team.SelectedIndex = 0
    '    Team_org.SelectedIndex = 0
    '    UserLevel.SelectedIndex = 0
    '    ExitDate.Text = ""
    '    dob.Text = ""

    '    CreatedOn.Text = "" : CreatedBy.Text = ""
    '    ModifiedOn.Text = "" : ModifiedBy.Text = ""
    'End Sub



    'Protected Sub cmdFill_Click1(sender As Object, e As EventArgs) Handles cmdFill.Click
    '    BindWindowsID()
    '    GridView1_Fill()
    '    Bind_dropdown()
    'End Sub

    Protected Sub GridView1_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles GridView1.PageIndexChanging
        GridView1.PageIndex = e.NewPageIndex
        GridView1_Fill()
    End Sub

    'Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
    '    Response.Redirect("webform1.aspx")
    '    MsgBox("hi")
    'End Sub

    Protected Sub ddManagers_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddSource_search.SelectedIndexChanged
        If chkImm.Checked Then
            btnApplySearch_Click(Nothing, Nothing)
        End If

        'Dim connStr As String = System.Configuration.ConfigurationManager.ConnectionStrings("cnLocal_dedupe").ConnectionString
        'Using conn As New SqlConnection(connStr)
        '    conn.Open()
        '    Dim sqlQuery As String
        '    'sqlQuery = "SELECT Windows_ID, UserName, DirManager, Dropped, Team_org as Position, Team, UserLevel, Remarks, ModifiedOn FROM USERS Where DirManager='" & ddManagers_search.SelectedValue & "'"              ' ORDER BY [ModifiedOn] DESC"
        '    sqlQuery = sqlGridView1 & " Where DirManager='" & ddManager_search.SelectedValue & "'"              ' ORDER BY [ModifiedOn] DESC"
        '    Dim da As New SqlDataAdapter(sqlQuery, conn)
        '    Dim dt As New DataTable : da.Fill(dt)
        '    GridView1.DataSource = dt : GridView1.DataBind()
        'End Using
    End Sub

    Protected Sub ddTeam_search_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddLegalType_search.SelectedIndexChanged
        If chkImm.Checked Then btnApplySearch_Click(Nothing, Nothing)
    End Sub
    Protected Sub ddStatus_search_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddActivity_eng_search.SelectedIndexChanged
        If chkImm.Checked Then btnApplySearch_Click(Nothing, Nothing)
    End Sub
    Protected Sub ddProfession_search_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddTL_Status_search.SelectedIndexChanged
        If chkImm.Checked Then btnApplySearch_Click(Nothing, Nothing)
    End Sub
    Protected Sub ddProduct_search_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddEconomicDept_search.SelectedIndexChanged
        If chkImm.Checked Then btnApplySearch_Click(Nothing, Nothing)
    End Sub

    Protected Sub btnApplySearch_Click(sender As Object, e As EventArgs) Handles btnApplySearch.Click
        'Dim sqlSearch As String = sqlGridView1 & " WHERE 1=1"
        Dim sqlSearch As String = "SELECT * FROM bve_qry WHERE 1=1"

        If ddSource_search.SelectedIndex > 0 Then sqlSearch &= " AND source='" & ddSource_search.SelectedValue & "'"
        If ddLegalType_search.SelectedIndex > 0 Then sqlSearch &= " AND Legal_Type='" & ddLegalType_search.SelectedValue & "'"
        If ddTL_Status_search.SelectedIndex > 0 Then sqlSearch &= " AND Status='" & ddTL_Status_search.SelectedValue & "'"
        'If ddActivity_eng_search.SelectedIndex > 0 Then sqlSearch &= " AND Economic_Dept='" & ddActivity_eng_search.SelectedValue & "'"
        'If ddUserLevel_search.SelectedIndex > 0 Then sqlSearch &= " AND UserLevel='" & ddUserLevel_search.SelectedValue & "'"
        If ddEconomicDept_search.SelectedIndex > 0 Then sqlSearch &= " AND Economic_Dept='" & ddEconomicDept_search.SelectedValue & "'"

        If Not String.IsNullOrEmpty(name_eng_search.Text) Then sqlSearch &= " AND Company_Name_eng LIKE '%" & name_eng_search.Text & "%'"
        If Not String.IsNullOrEmpty(name_ara_search.Text) Then sqlSearch &= " AND Company_Name_ara LIKE '%" & name_ara_search.Text & "%'"
        If Not String.IsNullOrEmpty(licenseNo_search.Text) Then sqlSearch &= " AND License_No LIKE '%" & licenseNo_search.Text & "%'"

        Dim connStr As String = System.Configuration.ConfigurationManager.ConnectionStrings("cnLocal_dedupe").ConnectionString
        Using conn As New SqlConnection(connStr)
            conn.Open()
            Dim da As New SqlDataAdapter(sqlSearch, conn)
            Dim dt As New DataTable
            da.Fill(dt)
            GridView1.DataSource = dt
            GridView1.DataBind()
            lblMessage.Text = "Showing " & GridView1.Rows.Count & " of " & dt.Rows.Count & " records."
        End Using
    End Sub

    Protected Sub btnClearFilter_Click(sender As Object, e As EventArgs) Handles btnClearFilter.Click
        Dim sqlSearch As String = sqlGridView1 & " WHERE 1=1"

        ddSource_search.SelectedIndex = 0
        ddLegalType_search.SelectedIndex = 0
        ddTL_Status_search.SelectedIndex = 0
        ddActivity_eng_search.SelectedIndex = 0
        'ddActivity_ara_search.SelectedIndex = 0
        ddEconomicDept_search.SelectedIndex = 0
        name_eng_search.Text = ""
        name_ara_search.Text = ""
        licenseNo_search.Text = ""

        Dim connStr As String = System.Configuration.ConfigurationManager.ConnectionStrings("cnLocal_dedupe").ConnectionString
        Using conn As New SqlConnection(connStr)
            conn.Open()
            Dim da As New SqlDataAdapter(sqlSearch, conn)
            Dim dt As New DataTable
            da.Fill(dt)
            GridView1.DataSource = dt
            GridView1.DataBind()
            lblMessage.Text = "Showing " & GridView1.Rows.Count & " of " & dt.Rows.Count & " records."
        End Using
    End Sub

    Protected Sub GridView1_Sorting(sender As Object, e As GridViewSortEventArgs) Handles GridView1.Sorting
        Dim sortExpression As String = e.SortExpression

        Dim sortDirection As String = TryCast(ViewState("GridView1_SortDirection"), String)
        If String.Equals(sortDirection, "ASC", StringComparison.OrdinalIgnoreCase) Then
            sortDirection = "DESC"
        Else
            sortDirection = "ASC"
        End If

        ViewState("GridView1_SortDirection") = sortDirection
        ViewState("GridView1_SortExpression") = sortExpression

        sqlGridView1 = "SELECT TOP 10 * FROM bve_qry ORDER BY " & sortExpression & " " & sortDirection
        GridView1_Fill()
    End Sub

    Protected Sub btnSave_Click(sender As Object, e As EventArgs)

    End Sub
End Class

