Imports System.Data.SQLite

Module bookLoaded
    Public firstLoads As Boolean = False
End Module

Public Class BookingRequestViewer
    Public Property InfoForm As Form

    Dim connPath1 As String = IO.Path.Combine(CurDir(), "bookRequestsTable.db")
    Dim connStr1 As String = $"Data Source = {connPath1}"
    Dim connPath2 As String = IO.Path.Combine(CurDir(), "bookTable.db")
    Dim connStr2 As String = $"Data Source = {connPath2}"
    Dim createSQL As String = "CREATE TABLE IF NOT EXISTS bookTable( 
    Name TEXT,
    Email TEXT, 
    Number TEXT, 
    Location TEXT,
    Date TEXT,
    Start TEXT,
    End TEXT,
    Reception TEXT,
    Info TEXT, 
    Paid INTEGER DEFAULT 0
)"
    Dim refreshSQL As String = "DROP TABLE IF EXISTS bookTable"

    Dim rowSelected As DataGridViewRow

    Dim tableExists As Boolean = False

    Private Sub BookingRequestViewer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using conn As New SQLiteConnection(connStr2)
            conn.Open()

            If Not firstLoads Then
                Using cmd As New SQLiteCommand(refreshSQL, conn)
                    'cmd.ExecuteNonQuery()
                End Using
                firstLoads = True
            End If

            Using cmd As New SQLiteCommand(createSQL, conn)
                'cmd.ExecuteNonQuery()
            End Using

            conn.Close()
        End Using


        Using conn As New SQLiteConnection(connStr1)
            conn.Open()



            Dim checkStr As String = "SELECT 1 FROM sqlite_master WHERE type = 'table' AND name = 'requestsTable' LIMIT 1"
            Using cmd As New SQLiteCommand(checkStr, conn)
                Dim existence As Object = cmd.ExecuteNonQuery()
                If existence IsNot Nothing Then
                    tableExists = True
                Else
                    tableExists = False
                End If
            End Using

            Dim read1 As String = "SELECT * FROM requestsTable"

            Using cmd As New SQLiteCommand(read1, conn)
                Using reader As SQLiteDataReader = cmd.ExecuteReader()

                    While reader.Read()
                        RequestsView.Rows.Add(
                            reader(0).ToString(),
                            reader(1).ToString(),
                            reader(2).ToString(),
                            reader(3).ToString(),
                            reader(4).ToString(),
                            reader(5).ToString(),
                            reader(6).ToString(),
                            reader(7).ToString(),
                            reader(8).ToString(),
                            reader(9).ToString()
                        )
                    End While
                End Using
            End Using

            conn.Close()
        End Using
    End Sub

    Public Sub RequestsView_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles RequestsView.CellMouseClick
        If e.ColumnIndex = -1 AndAlso e.RowIndex >= 0 Then
            rowSelected = RequestsView.Rows(e.RowIndex)
        End If
    End Sub

    Public Sub RequestsView_DeselectAll(sender As Object, e As DataGridViewCellMouseEventArgs) Handles RequestsView.CellMouseDoubleClick
        RequestsView.ClearSelection()
    End Sub



    Private Sub AcceptButton_Click(sender As Object, e As EventArgs) Handles AcceptRequestButton.Click
        If rowSelected Is Nothing Then
            MsgBox("Please select a row using the header for that row.")
        ElseIf rowSelected.IsNewRow Then
            MsgBox("Please select a filled row.")
        Else
            Using conn As New SQLiteConnection(connStr2)
                conn.Open()
                Dim insert1 As String = "INSERT INTO bookTable(Name, Email, Number, Location, Date, Start, End, Reception, Info) VALUES (@nameIn, @emailIn, @numberIn, @locationIn, @dateIn, @startIn, @endIn, @receptionIn, @infoIn)"
                Using cmd As New SQLiteCommand(insert1, conn)
                    cmd.Parameters.AddWithValue("@nameIn", rowSelected.Cells(0).Value.ToString())
                    cmd.Parameters.AddWithValue("@emailIn", rowSelected.Cells(1).Value.ToString())
                    cmd.Parameters.AddWithValue("@numberIn", rowSelected.Cells(2).Value.ToString())
                    cmd.Parameters.AddWithValue("@locationIn", rowSelected.Cells(3).Value.ToString())
                    cmd.Parameters.AddWithValue("@dateIn", rowSelected.Cells(4).Value.ToString())
                    cmd.Parameters.AddWithValue("@startIn", rowSelected.Cells(5).Value.ToString())
                    cmd.Parameters.AddWithValue("@endIn", rowSelected.Cells(6).Value.ToString())
                    cmd.Parameters.AddWithValue("@receptionIn", Convert.ToInt16(rowSelected.Cells(7).Value))
                    cmd.Parameters.AddWithValue("@infoIn", rowSelected.Cells(8).Value.ToString())
                    cmd.ExecuteNonQuery()
                End Using
                conn.Close()
            End Using
            Dim removeSQL As String = $"DELETE FROM requestsTable WHERE Email = '{rowSelected.Cells(1).Value.ToString}' AND Date = '{rowSelected.Cells(4).Value.ToString}'"
            Using conn As New SQLiteConnection(connStr1)
                conn.Open()
                Using cmd As New SQLiteCommand(removeSQL, conn)
                    cmd.ExecuteNonQuery()
                End Using
                conn.Close()
            End Using
            RequestsView.Rows.Remove(rowSelected)
            MsgBox("Booking has been accepted.")
        End If
    End Sub

    Private Sub RejectButton_Click(sender As Object, e As EventArgs) Handles RejectButton.Click
        If rowSelected Is Nothing Then
            MsgBox("Please select a row using the header for that row.")
        ElseIf rowSelected.IsNewRow Then
            MsgBox("Please select a filled row.")
        Else
            Dim removeSQL As String = $"DELETE FROM requestsTable WHERE Email = '{rowSelected.Cells(1).Value.ToString}' AND Date = '{rowSelected.Cells(4).Value.ToString}'"
            Using conn As New SQLiteConnection(connStr1)
                conn.Open()
                Using cmd As New SQLiteCommand(removeSQL, conn)
                    cmd.ExecuteNonQuery()
                End Using
                conn.Close()
            End Using
            RequestsView.Rows.Remove(rowSelected)
            MsgBox("Booking has been rejected.")
        End If
    End Sub

    Private Sub BackButton_Click(sender As Object, e As EventArgs) Handles BackButton.Click
        If InfoForm IsNot Nothing Then
            InfoForm.Show()
            Me.Close()
        End If
    End Sub
End Class
