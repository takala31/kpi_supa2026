Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient
Imports Npgsql

Public Class LoginPage3
    Inherits System.Web.UI.Page

    Private ReadOnly connStr As String = ConfigurationManager.ConnectionStrings("cnSupa").ConnectionString
    'Public connStr2 As String = "Server=192.168.74.32\appro_sqlserver5;Database=dedupe_be;User Id=sa;Password=Ktl@1965"

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Session("UserLoginID") = Nothing
            form1.Attributes("class") = "login-card"
            'Exit Sub
            'Dim conn As New npgSqlConnection(connStr)
            Dim conn As New NpgsqlConnection
            conn.ConnectionString = connStr

            'Dim cmd As New NpgsqlCommand("SELECT username, Windows_ID FROM [Users]", conn)
            Dim cmd As New NpgsqlCommand
            cmd.Connection = conn
            'cmd.CommandText = "SELECT username, Windows_ID FROM [Users] Order by Team, UserLevel"
            cmd.CommandText = "SELECT UserName || ' - (' || Team || ') (' || userlevel || ')' AS UserName, Windows_ID FROM Users WHERE dropped = 'Active' order by team, userlevel"

            'Dim da As New SqlDataAdapter(cmd)
            Dim da As New NpgsqlDataAdapter
            da.SelectCommand = cmd

            Dim dt As New DataTable()
            da.Fill(dt)
            drpUsers.DataSource = dt
            drpUsers.DataTextField = "username"
            drpUsers.DataValueField = "Windows_ID"
            drpUsers.DataBind()
        End If
    End Sub

    Protected Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If Not Page.IsValid Then
            Return
        End If

        Dim userName As String = txtUsername.Text.Trim()
        Dim password As String = txtPassword.Text

        Using conn As New NpgsqlConnection(connStr)
            Using cmd As New NpgsqlCommand("SELECT COUNT(1) FROM Users WHERE Windows_ID = '" & userName & "' AND Password ='" & password & "'", conn)
                'Using cmd As New NpgsqlCommand("SELECT COUNT(1) FROM [Users] WHERE [Windows_ID] = @UserLoginID AND [Password] = @Password", conn)
                'cmd.Parameters.Add("@UserLoginID", SqlDbType.NVarChar, 128).Value = userName
                'cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 128).Value = password

                conn.Open()
                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())

                If count > 0 Then
                    Session("UserLoginID") = userName
                Else
                    lblMessage.Text = "Not authorized."
                    Exit Sub
                End If
            End Using
        End Using


        '------------------
        Dim conn2 As New NpgsqlConnection, cmd2 As New NpgsqlCommand, rdr As NpgsqlDataReader
        conn2.ConnectionString = connStr
        conn2.Open()
        cmd2.Connection = conn2
        cmd2.CommandText = "SELECT UserName, UserLevel FROM Users WHERE Windows_ID ='" & txtUsername.Text & "'"
        rdr = cmd2.ExecuteReader()
        If rdr.HasRows Then
            rdr.Read()
            Session("UserName") = rdr("UserName").ToString()
            Session("UserLevel") = rdr("UserLevel").ToString()
        End If
        rdr.Close()
        conn2.Close()


        Response.Redirect("~/Users.aspx", True)
        'Response.Redirect("~/Attend_Rating.aspx", True)

    End Sub
    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If IsPostBack Then txtUsername.Text = drpUsers.SelectedValue
    End Sub

    Protected Sub drpUsers_SelectedIndexChanged(sender As Object, e As EventArgs) Handles drpUsers.SelectedIndexChanged
        txtUsername.Text = drpUsers.SelectedValue
        txtPassword.Text = 1
    End Sub

    'Protected Sub ddManager_search_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddManager_search.SelectedIndexChanged
    '    ApplyFilter()
    'End Sub

End Class
