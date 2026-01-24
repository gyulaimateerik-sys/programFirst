Imports System.Data.SQLite

Public Class BookingForm

    Dim connPath As String = IO.Path.Combine(CurDir(), "bookRequestsTable.db")
    Dim connstr As String = $"Data Source = {connPath}"

    Dim createRequestsTable As String = "CREATE TABLE IF NOT EXISTS requestsTable(
        Name TEXT, 
        Email TEXT,
        Number TEXT,
        Location TEXT,
        Date TEXT,
        Start TEXT,
        End TEXT, 
        Reception INTEGER,
        Info TEXT, 
        Questions TEXT 
)"

    Dim refreshRequests As String = "DROP TABLE IF EXISTS requestsTable"

    Dim insert1 As String = "INSERT INTO requestsTable VALUES (@nameIn, @emailIn, @numberIn, @locationIn, @dateIn, @startIn, @endIn, @receptionIn, @infoIn, @questionsIn)"

    Public Property InfoForm

    Private suppressItemCheck1 As Boolean = False
    Private suppressItemCheck2 As Boolean = False


    Public Sub StartSelector_ItemCheck(sender As Object, e As ItemCheckEventArgs) Handles StartSelector.ItemCheck

        If suppressItemCheck1 Then
            Return
        End If


        If e.NewValue = CheckState.Checked Then
            suppressItemCheck1 = True

            Me.BeginInvoke(Sub()
                               For Each item As ListViewItem In StartSelector.Items
                                   If item.Index <> e.Index AndAlso item.Checked Then
                                       item.Checked = False
                                   End If

                               Next
                               suppressItemCheck1 = False
                           End Sub)
        End If

    End Sub

    Private Sub StartSelector_SelectedIndexChanged(sender As Object, e As EventArgs) Handles StartSelector.SelectedIndexChanged
        StartSelector.SelectedItems.Clear()
    End Sub

    Private Sub StartSelector_MouseMove(sender As Object, e As MouseEventArgs) Handles StartSelector.MouseMove
        StartSelector.Cursor = Cursors.Default
    End Sub

    Public Sub ListView2_ItemCheck(sender As Object, e As ItemCheckEventArgs) Handles EndSelector.ItemCheck

        If suppressItemCheck2 Then
            Return
        End If


        If e.NewValue = CheckState.Checked Then
            suppressItemCheck2 = True

            Me.BeginInvoke(Sub()
                               For Each item As ListViewItem In EndSelector.Items
                                   If item.Index <> e.Index AndAlso item.Checked Then
                                       item.Checked = False
                                   End If

                               Next
                               suppressItemCheck2 = False
                           End Sub)
        End If

    End Sub

    Private Sub EndSelector_SelectedIndexChanged(sender As Object, e As EventArgs) Handles EndSelector.SelectedIndexChanged
        EndSelector.SelectedItems.Clear()
    End Sub

    Private Sub EndSelector_MouseMove(sender As Object, e As MouseEventArgs) Handles EndSelector.MouseMove
        EndSelector.Cursor = Cursors.Default
    End Sub

    Private Sub BackButton_Click(sender As Object, e As EventArgs) Handles BackButton.Click
        If InfoForm IsNot Nothing Then
            InfoForm.Show()
            Me.Close()
        End If


    End Sub

    Private Sub SubmitButton_Click(sender As Object, e As EventArgs) Handles SubmitButton.Click
        Using conn As New SQLiteConnection(connstr)
            conn.Open()
            Using cmd As New SQLiteCommand(insert1, conn)
                cmd.Parameters.AddWithValue("@nameIn", NameBox.Text)
                cmd.Parameters.AddWithValue("@emailIn", EmailBox.Text)
                cmd.Parameters.AddWithValue("@numberIn", NumberBox.Text)
                cmd.Parameters.AddWithValue("@locationIn", LocationBox.Text)
                cmd.Parameters.AddWithValue("@dateIn", DateSelector.SelectionStart.ToString)
                cmd.Parameters.AddWithValue("@startIn", StartSelector.CheckedItems(0).Text)
                cmd.Parameters.AddWithValue("@endIn", EndSelector.CheckedItems(0).Text)
                cmd.Parameters.AddWithValue("@receptionIn", Convert.ToInt16(ReceptionBox.Text))
                cmd.Parameters.AddWithValue("@infoIn", InfoBox.Text)
                cmd.Parameters.AddWithValue("@questionsIn", QuestionBox.Text)
                cmd.ExecuteNonQuery()
            End Using


            conn.Close()
        End Using


        NameBox.Text = ""
        EmailBox.Text = ""
        NumberBox.Text = ""
        LocationBox.Text = ""
        DateSelector.SelectionStart = Today
        StartSelector.SelectedItems.Clear()
        StartSelector.Items(0).Checked = True
        EndSelector.SelectedItems.Clear()
        EndSelector.Items(0).Checked = True
        ReceptionBox.Text = ""
        InfoBox.Text = ""
        QuestionBox.Text = ""
    End Sub

    Private Sub BookingForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Using conn As New SQLiteConnection(connstr)
            conn.Open()

            If Not firstLoaded Then
                Using cmd As New SQLiteCommand(refreshRequests, conn)
                    'cmd.ExecuteNonQuery()
                End Using
                firstLoaded = True
            End If

            Using cmd As New SQLiteCommand(createRequestsTable, conn)
                'cmd.ExecuteNonQuery()
            End Using




            conn.Close()
        End Using

    End Sub
End Class

Module refreshBookingRequests
    Public firstLoaded As Boolean = False
End Module
