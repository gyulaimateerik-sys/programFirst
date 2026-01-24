Imports System.Data.SQLite


Public Class BookingsViewForm
    Public Property InfoForm As Form

    Dim connPath As String = IO.Path.Combine(CurDir(), "bookTable.db")
    Dim connStr As String = $"Data Source = {connPath}"
    Dim tableExists As Boolean = False


    Private Sub BookingsViewForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load


        Using conn As New SQLiteConnection(connStr)
            conn.Open()

            Dim checkStr As String = "SELECT 1 FROM sqlite_master WHERE type = 'table' AND name = 'bookTable' LIMIT 1"
            Using cmd As New SQLiteCommand(checkStr, conn)
                Dim existence As Object = cmd.ExecuteNonQuery()
                If existence IsNot Nothing Then
                    tableExists = True
                Else
                    tableExists = False
                End If
            End Using





            Dim read1 As String = "SELECT * FROM bookTable"

            If tableExists Then
                Using cmd As New SQLiteCommand(read1, conn)

                    Using reader1 As SQLiteDataReader = cmd.ExecuteReader()
                        While reader1.Read()
                            BookingsView.Rows.Add(
                                reader1(0).ToString(),
                                reader1(1).ToString(),
                                reader1(2).ToString(),
                                reader1(3).ToString(),
                                reader1(4).ToString(),
                                reader1(5).ToString(),
                                reader1(6).ToString(),
                                reader1(7).ToString(),
                                reader1(8).ToString(),
                                reader1(9).ToString()
                            )
                        End While
                    End Using
                End Using
            End If


            conn.Close()
        End Using
    End Sub

    Private Sub ModifyButton_Click(sender As Object, e As EventArgs) Handles ModifyButton.Click
        Dim newValue As String = InputBox("Enter the new value:", "Modify Booking", vbOK, vbCancel).ToString()
        If newValue IsNot Nothing Then
            BookingsView.CurrentCell.Value = newValue
        End If
    End Sub

    Private Sub BookingsView_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles BookingsView.CellDoubleClick
        If Not e.ColumnIndex < 0 Then
            BookingsView.Rows(e.RowIndex).Cells(e.ColumnIndex).Selected = False
        End If
    End Sub

    Private Sub BookingsView_RowHeaderDoubleClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles BookingsView.RowHeaderMouseDoubleClick
        BookingsView.Rows(e.RowIndex).Selected = False
    End Sub

    Private Sub BackButton_Click(sender As Object, e As EventArgs) Handles BackButton.Click
        If InfoForm IsNot Nothing Then
            InfoForm.Show()
            Me.Close()
        End If
    End Sub

    Private Sub RemoveButton_Click(sender As Object, e As EventArgs) Handles RemoveButton.Click
        BookingsView.Rows.Remove(BookingsView.CurrentRow)
    End Sub
End Class
