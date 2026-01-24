Public Class ReviewForm


    Private Sub Star1_Click(sender As Object, e As EventArgs) Handles Star1.Click
        Star2.Text = "☆"
        Star3.Text = "☆"
        Star4.Text = "☆"
        Star5.Text = "☆"
    End Sub

    Private Sub Star2_Click(sender As Object, e As EventArgs) Handles Star2.Click
        Star2.Text = "★"
        Star3.Text = "☆"
        Star4.Text = "☆"
        Star5.Text = "☆"
    End Sub
    Private Sub Star3_Click(sender As Object, e As EventArgs) Handles Star3.Click
        Star2.Text = "★"
        Star3.Text = "★"
        Star4.Text = "☆"
        Star5.Text = "☆"
    End Sub

    Private Sub Star4_Click(sender As Object, e As EventArgs) Handles Star4.Click
        Star2.Text = "★"
        Star3.Text = "★"
        Star4.Text = "★"
        Star5.Text = "☆"
    End Sub

    Private Sub Star5_Click(sender As Object, e As EventArgs) Handles Star5.Click
        Star2.Text = "★"
        Star3.Text = "★"
        Star4.Text = "★"
        Star5.Text = "★"
    End Sub

    Private Sub SubmitButton_Click(sender As Object, e As EventArgs) Handles SubmitButton.Click
        NameBox.Text = ""
        NotesBox.Text = ""
    End Sub
End Class
