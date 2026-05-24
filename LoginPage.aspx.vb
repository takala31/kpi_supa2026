Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient
Imports Npgsql

Public Class LoginPage
    Inherits System.Web.UI.Page

    'Private ReadOnly connStr As String = ConfigurationManager.ConnectionStrings("cnLocal_dedupe").ConnectionString
    'Private ReadOnly connStr As String = ConfigurationManager.ConnectionStrings("cnSupa").ConnectionString

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Session("UserLoginID") = Nothing
            form1.Attributes("class") = "login-card"
        End If
    End Sub

    Protected Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If Not Page.IsValid Then
            Return
        End If

        Dim connStr As String = System.Configuration.ConfigurationManager.ConnectionStrings("cnSupa").ConnectionString
        Using conn As New NpgsqlConnection(connStr)
            Using cmd As New NpgsqlCommand("SELECT COUNT(1) FROM Users WHERE Windows_ID = '" & txtUsername.Text & "' AND Password = '" & txtPassword.Text & "'", conn)

                conn.Open()
                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())

                If count > 0 Then
                    Session("UserLoginID") = txtUsername.Text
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
    End Sub
End Class
