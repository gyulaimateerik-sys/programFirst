Imports System.Data.SQLite
Imports reviewsRemake.ReviewForm



Public Class ReviewViewerForm
    Public Property InfoForm As Form
    Dim tableExists As Boolean = False


    Public Sub addReview(name As String, rating As Single, notes As String)
        Dim card As New ReviewCard()
        card.SetReview(name, rating, notes)
        ReviewView.Controls.Add(card)
    End Sub



    Public Sub ReviewViewerForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim connStrPath As String = IO.Path.Combine(CurDir(), "reviewsTable.db")
        Dim connStr As String = $"Data Source = {connStrPath}"

        Using conn As New SQLiteConnection(connStr)
            conn.Open()




            Dim checkStr As String = "SELECT 1 FROM sqlite_master WHERE type = 'table' AND name = 'reviewsTable' LIMIT 1"
            Using cmd As New SQLiteCommand(checkStr, conn)
                Dim existence As Object = cmd.ExecuteScalar()
                If existence IsNot Nothing Then
                    tableExists = True
                Else
                    tableExists = False
                End If
            End Using

            If tableExists Then
                Dim readRatings As String = "SELECT Rating, Name, Notes FROM reviewsTable"
                Using cmd As New SQLiteCommand(readRatings, conn)
                    Using reader As SQLiteDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            addReview(reader("Name").ToString(), Convert.ToSingle(reader("Rating")), reader("Notes").ToString())
                        End While
                    End Using
                End Using
            End If

            conn.Close()
        End Using



    End Sub

    Private Sub BackButton_Click(sender As Object, e As EventArgs) Handles BackButton.Click
        If InfoForm IsNot Nothing Then
            InfoForm.Show()
        End If

        Me.Hide()
    End Sub
End Class




