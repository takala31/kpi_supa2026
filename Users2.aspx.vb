Imports System.Data.SqlClient

Public Class Users2
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            LoadDropdowns()
        End If
    End Sub

    Private Sub LoadDropdowns()
        ' Example binding — replace with your SQL
        drpTeam.Items.Add(New ListItem("-- Select Team --", ""))
        drpTeam.Items.Add("Sales")
        drpTeam.Items.Add("Support")

        drpGender.Items.Add("Male")
        drpGender.Items.Add("Female")
    End Sub

    Protected Sub btnNew_Click(sender As Object, e As EventArgs)
        ClearForm()
    End Sub

    Private Sub ClearForm()
        txtEmpID.Text = ""
        txtUserName.Text = ""
        txtDoorAccess.Text = ""
        txtEmail.Text = ""
        txtDOB.Text = ""
        txtRemarks.Text = ""
        txtWindowsID.Text = ""
        txtUHRS.Text = ""
        txtMobile.Text = ""
        txtSalary.Text = ""
        txtExitDate.Text = ""
    End Sub

    Protected Sub btnSave_Click(sender As Object, e As EventArgs)
        ' SQL INSERT here
    End Sub

    Protected Sub btnUpdate_Click(sender As Object, e As EventArgs)
        ' SQL UPDATE here
    End Sub

    Protected Sub btnDelete_Click(sender As Object, e As EventArgs)
        ' SQL DELETE here
    End Sub

End Class