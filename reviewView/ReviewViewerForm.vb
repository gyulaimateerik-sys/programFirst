Imports System.Data.SQLite


Public Class ReviewViewerForm
    Public Property InfoForm As Form




    Public Sub addReview(name As String, rating As Single, notes As String)
        Dim card As New ReviewCard()

        card.SetReview(name, rating, notes)
        FlowLayoutPanel1.Controls.Add(card)

    End Sub



    Public Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim connStr As String = $"Data Source = {CurDir()} + reviewTable.db"

        Using conn As New SQLiteConnection(connStr)
            conn.Open()

            Dim dropReset As String = "DROP TABLE IF EXISTS reviewTable;"

            Using cmd As New SQLiteCommand(dropReset, conn)
                cmd.ExecuteNonQuery()
            End Using


            Dim create As String = "CREATE TABLE IF NOT EXISTS reviewTable( 
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Name TEXT, 
            Rating FLOAT,
            Notes TEXT
)"
            Using cmd As New SQLiteCommand(create, conn)
                cmd.ExecuteNonQuery()
            End Using

            Dim insertOne As String = "INSERT INTO reviewTable(Name, Rating, Notes) VALUES ('Kevin', '4.5', 'none')"

            Using cmd As New SQLiteCommand(insertOne, conn)
                cmd.ExecuteNonQuery()
            End Using

            Dim insertTwo As String = "INSERT INTO reviewTable(Name, Rating, Notes) VALUES ('Jack', '2.0', 'Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur. Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum')"

            Using cmd As New SQLiteCommand(insertTwo, conn)
                cmd.ExecuteNonQuery()
            End Using


            Dim selectNameRatingNotes As String = "SELECT Name, Rating, Notes FROM reviewTable WHERE Id = 1"

            Using cmd As New SQLiteCommand(selectNameRatingNotes, conn)
                Using reader As SQLiteDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        Dim nameRead As String = reader("Name").ToString()
                        Dim ratingRead As String = Convert.ToSingle(reader("Rating"))
                        Dim notesRead As String = reader("Notes").ToString()

                        addReview(nameRead, ratingRead, notesRead)
                        'MsgBox(nameRead & " " & ratingRead & " " & notesRead)
                    End While



                End Using
            End Using

            Dim selectNameRatingNotes2 As String = "SELECT Name, Rating, Notes FROM reviewTable WHERE Id = 2"

            Using cmd As New SQLiteCommand(selectNameRatingNotes2, conn)
                Using reader As SQLiteDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        Dim nameRead As String = reader("Name").ToString()
                        Dim ratingRead As String = Convert.ToSingle(reader("Rating"))
                        Dim notesRead As String = reader("Notes").ToString()

                        addReview(nameRead, ratingRead, notesRead)
                        'MsgBox(nameRead & " " & ratingRead & " " & notesRead)
                    End While

                End Using
            End Using

            conn.Close()
        End Using



    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If InfoForm IsNot Nothing Then
            InfoForm.Show()
        End If

        Me.Close()
    End Sub
End Class




