Public Class LoginForm
    Public Property InfoForm As Form


    Private Sub LoginButton_Click(sender As Object, e As EventArgs) Handles LoginButton.Click
        If InfoForm IsNot Nothing Then
            InfoForm.Show()
        End If

        Me.Close()

    End Sub
End Class
