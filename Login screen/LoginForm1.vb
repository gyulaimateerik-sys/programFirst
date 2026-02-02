Imports System.Data.SQLite

Public Class LoginForm
    Public Property InfoForm As Form
    Dim connPathLogin As String = IO.Path.Combine(CurDir(), "clientInfo.db")
    Dim connStrLogin As String = $"Data Source = {connPathLogin}"
    Dim verify As Boolean = False

    Private Sub LoginButton_Click(sender As Object, e As EventArgs) Handles LoginButton.Click
        Using conn As New SQLiteConnection(connStrLogin)
            conn.Open()
            Using cmd As New SQLiteCommand("SELECT COUNT(*) FROM clientInfoTable WHERE Email = @emailIn AND Password = @passIn", conn)
                cmd.Parameters.AddWithValue("@emailIn", EmailBox.Text.ToString())
                cmd.Parameters.AddWithValue("@passIn", PasswordBox.Text.ToString())
                If cmd.ExecuteScalar = 1 Then
                    verify = True
                End If
            End Using
            conn.Close()
        End Using
        If InfoForm IsNot Nothing And verify Then
            InfoForm.Show()
            Me.Close()
        ElseIf Not verify Then
            MsgBox("Error: Incorrect credentials provided, please try again.")
        End If
    End Sub

    Private Sub LoginForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load


        Dim insert As String = "INSERT INTO clientInfoTable(Email, Number, Password) VALUES ('clientAddress@gmail.com', '01234567891', 'ClientPass1')"
        Using conn As New SQLiteConnection(connStrLogin)
            conn.Open()
            Using cmd As New SQLiteCommand(insert, conn)
                cmd.ExecuteNonQuery()
            End Using
            conn.Close()
        End Using



    End Sub
End Class
