Public Class ReviewCard
    Inherits UserControl

    Public Sub New()
        InitializeComponent()
    End Sub

    Public Sub SetReview(name As String, rating As Single, notes As String)
        Label1.Text = name
        Label2.Text = rating.ToString("0.0") & " ★"
        Label3.Text = notes
    End Sub
End Class
