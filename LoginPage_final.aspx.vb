Imports System.Data.SqlClient
Imports Npgsql
Public Class LoginPage_final
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

    End Sub

    'Public conStr As String =
    '"Host=aws-1-ap-northeast-1.pooler.supabase.com;" &
    '"Port=5432;" &
    '"Database=postgres;" &
    '"Username=postgres.ubpgwnrvaaqgkvitskwz;" &
    '"Password=takala31_takala31;" &
    '"SSL Mode=Require;" &
    '"Trust Server Certificate=true;"

    Protected Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        'Dim con As New npgSqlConnection(ConfigurationManager.ConnectionStrings("cnLocal_dedupe").ConnectionString)
        'Dim con As New NpgsqlConnection(conStr)

        Dim con As New NpgsqlConnection(ConfigurationManager.ConnectionStrings("cnSupa").ConnectionString)
        con.Open()
        Dim cmd As New NpgsqlCommand
        cmd.CommandText = "SELECT COUNT(*) FROM Users WHERE windows_id='" & txtUserName.Text & "' AND password='" & txtPWD.Text & "'"
        cmd.Connection = con

        Dim count As Integer
        count = cmd.ExecuteScalar()
        If count > 0 Then
            ' Login success
            lblMessage.Text = "Login successful!"
            lblMessage.ForeColor = Drawing.Color.Green
            Response.Redirect("~/Attend_Rating.aspx", True)
        Else
            ' Login failed
            lblMessage.Text = "Invalid username or password."
            lblMessage.ForeColor = Drawing.Color.Red
        End If

        con.Close()
    End Sub

End Class






















'Dim loginQuery As String = "SELECT COUNT(*) FROM Users WHERE windows_id=@username AND password=@password"
'Dim cmd As New NpgsqlCommand(loginQuery, con)

'cmd.Parameters.AddWithValue("@username", txtUserName.Text)
'cmd.Parameters.AddWithValue("@password", txtPWD.Text)

'Dim con As New NpgsqlConnection(conStr)
'con.Open()

'Dim cmd As New NpgsqlCommand("SELECT 1", con)
'Dim result = cmd.ExecuteScalar()

'con.Close()

'Exit Sub
