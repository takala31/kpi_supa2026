Imports Microsoft.VisualBasic

Public Class Class1
    Imports System.Data.SqlClient
    Imports System.Configuration

    ' 🧩 Utility module for database helper functions (like Access DLookup, DCount, etc.)
    Module modFunctions

        ' ==============================================
        ' 🔹 Connection string (auto-pulled from Web.config)
        ' ==============================================
        Private ReadOnly connStr As String = ConfigurationManager.ConnectionStrings("cnAzure_kt_database").ConnectionString

        ' ==============================================
        ' 🔹 DLookup — returns one field value
        ' ==============================================
        Public Function DLookup(tableName As String, fieldName As String, Optional whereClause As String = "") As Object
            Dim result As Object = Nothing
            Dim sql As String = "SELECT TOP 1 " & fieldName & " FROM " & tableName
            If Not String.IsNullOrEmpty(whereClause) Then
                sql &= " WHERE " & whereClause
            End If

            Using conn As New SqlConnection(connStr)
                Using cmd As New SqlCommand(sql, conn)
                    conn.Open()
                    result = cmd.ExecuteScalar()
                End Using
            End Using

            Return result
        End Function

        ' ==============================================
        ' 🔹 DCount — counts matching records
        ' ==============================================
        Public Function DCount(tableName As String, Optional whereClause As String = "") As Integer
            Dim count As Integer = 0
            Dim sql As String = "SELECT COUNT(*) FROM " & tableName
            If Not String.IsNullOrEmpty(whereClause) Then
                sql &= " WHERE " & whereClause
            End If

            Using conn As New SqlConnection(connStr)
                Using cmd As New SqlCommand(sql, conn)
                    conn.Open()
                    count = Convert.ToInt32(cmd.ExecuteScalar())
                End Using
            End Using

            Return count
        End Function

        ' ==============================================
        ' 🔹 DMax — get max value of a field
        ' ==============================================
        Public Function DMax(tableName As String, fieldName As String, Optional whereClause As String = "") As Object
            Dim result As Object = Nothing
            Dim sql As String = "SELECT MAX(" & fieldName & ") FROM " & tableName
            If Not String.IsNullOrEmpty(whereClause) Then
                sql &= " WHERE " & whereClause
            End If

            Using conn As New SqlConnection(connStr)
                Using cmd As New SqlCommand(sql, conn)
                    conn.Open()
                    result = cmd.ExecuteScalar()
                End Using
            End Using

            Return result
        End Function

        ' ==============================================
        ' 🔹 DMin — get min value of a field
        ' ==============================================
        Public Function DMin(tableName As String, fieldName As String, Optional whereClause As String = "") As Object
            Dim result As Object = Nothing
            Dim sql As String = "SELECT MIN(" & fieldName & ") FROM " & tableName
            If Not String.IsNullOrEmpty(whereClause) Then
                sql &= " WHERE " & whereClause
            End If

            Using conn As New SqlConnection(connStr)
                Using cmd As New SqlCommand(sql, conn)
                    conn.Open()
                    result = cmd.ExecuteScalar()
                End Using
            End Using

            Return result
        End Function

        ' ==============================================
        ' 🔹 DSum — sum of a numeric field
        ' ==============================================
        Public Function DSum(tableName As String, fieldName As String, Optional whereClause As String = "") As Decimal
            Dim result As Object = 0
            Dim sql As String = "SELECT SUM(" & fieldName & ") FROM " & tableName
            If Not String.IsNullOrEmpty(whereClause) Then
                sql &= " WHERE " & whereClause
            End If

            Using conn As New SqlConnection(connStr)
                Using cmd As New SqlCommand(sql, conn)
                    conn.Open()
                    Dim val = cmd.ExecuteScalar()
                    If val IsNot DBNull.Value Then
                        result = Convert.ToDecimal(val)
                    End If
                End Using
            End Using

            Return result
        End Function

        ' ==============================================
        ' 🔹 GetServerDateTime — current time from SQL server
        ' ==============================================
        Public Function GetServerDateTime() As DateTime
            Using conn As New SqlConnection(connStr)
                Using cmd As New SqlCommand("SELECT GETDATE()", conn)
                    conn.Open()
                    Return Convert.ToDateTime(cmd.ExecuteScalar())
                End Using
            End Using
        End Function

        ' ==============================================
        ' 🔹 ExecSQL — run INSERT / UPDATE / DELETE commands
        ' ==============================================
        Public Function ExecSQL(sql As String) As Integer
            Using conn As New SqlConnection(connStr)
                Using cmd As New SqlCommand(sql, conn)
                    conn.Open()
                    Return cmd.ExecuteNonQuery() ' returns affected rows
                End Using
            End Using
        End Function

    End Module

End Class
