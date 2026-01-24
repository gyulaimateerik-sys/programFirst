Public Class MessageToCustomerForm
    Public Property InfoForm As Form

    Private Sub BackButton_Click(sender As Object, e As EventArgs) Handles BackButton.Click
        If InfoForm IsNot Nothing Then
            InfoForm.Show()
            Me.Close()
        End If
    End Sub
End Class
