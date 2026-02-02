Imports Login_screen.LoginForm
Imports reviewViewerRemake.ReviewViewerForm
Imports BookingForm.BookingForm
Imports Customer_Message.CustomerMessageForm
Imports Bookingconsiderationform.BookingRequestViewer
Imports BookingsViewer.BookingsViewForm
Imports Client_message.MessageToCustomerForm
Imports reviewsRemake.ReviewForm
Imports System.Data.SQLite


Public Class InfoPage1

    Dim connPath1 As String = IO.Path.Combine(CurDir(), "bookTable")
    Dim connStr1 As String = $"Data Source = {connPath1}"

    Private Sub SignInButton_Click(sender As Object, e As EventArgs) Handles SignInButton.Click
        Me.Hide()
        Dim login As New Login_screen.LoginForm()
        login.Show()
        login.InfoForm = Me
        SignInButton.Text = "Sign out"
        ContactBox.Text = "Send an email to a customer using the button below:"
        RemoveHandler SignInButton.Click, AddressOf SignInButton_Click
        AddHandler SignInButton.Click, AddressOf SignOutButton_Click
        BookingBox.Hide()
        BookButton.Hide()
        BookRequestsButton.Show()
        BookingViewButton.Show()
        EmailClientButton.Show()
        EmailCustomerButton.Hide()
        ReviewButtonClient.Show()
        ReviewBox.Hide()
        ReviewViewButton.Hide()
        ReviewButton.Hide()
    End Sub

    Private Sub SignOutButton_Click(sender As Object, e As EventArgs)
        SignInButton.Text = "Admin sign in"
        ContactBox.Text = "You can contact Judit via email at example@email.com or on Facebook using this link: https://www.facebook.com/juditsbodyart ."
        RemoveHandler SignInButton.Click, AddressOf SignOutButton_Click
        AddHandler SignInButton.Click, AddressOf SignInButton_Click
        BookRequestsButton.Hide()
        BookingViewButton.Hide()
        BookingBox.Show()
        BookButton.Show()
        EmailClientButton.Hide()
        EmailCustomerButton.Show()
        ReviewButtonClient.Hide()
        ReviewBox.Show()
        ReviewViewButton.Show()
        ReviewButton.Show()
    End Sub

    Private Sub ReviewViewButton_Click(sender As Object, e As EventArgs) Handles ReviewViewButton.Click
        Me.Hide()
        Dim seeReviews As New reviewViewerRemake.ReviewViewerForm()
        seeReviews.Show()
        seeReviews.InfoForm = Me
    End Sub

    Private Sub BookButton_Click(sender As Object, e As EventArgs) Handles BookButton.Click
        Me.Hide()
        Dim makeBooking As New BookingForm.BookingForm()
        makeBooking.Show()
        makeBooking.InfoForm = Me
    End Sub

    Private Sub ExitButton_Click(sender As Object, e As EventArgs) Handles ExitButton.Click
        Me.Close()
    End Sub

    Private Sub EmailButtonCustomer_Click(sender As Object, e As EventArgs) Handles EmailCustomerButton.Click
        Me.Hide()
        Dim messageToClient As New Customer_Message.CustomerMessageForm()
        messageToClient.Show()
        messageToClient.InfoForm = Me
    End Sub

    Private Sub EmailButtonClient_Click(sender As Object, e As EventArgs) Handles EmailClientButton.Click
        Me.Hide()
        Dim messageToCustomer As New Client_message.MessageToCustomerForm()
        messageToCustomer.Show()
        messageToCustomer.InfoForm = Me

    End Sub

    Private Sub ReviewButton_Click(sender As Object, e As EventArgs) Handles ReviewButton.Click
        Me.Hide()
        Dim reviewsView As New reviewsRemake.ReviewForm()
        reviewsView.Show()
        reviewsView.InfoForm = Me
    End Sub

    Private Sub BookRequestsButton_Click(sender As Object, e As EventArgs) Handles BookRequestsButton.Click
        Me.Hide()
        Dim requestView As New Bookingconsiderationform.BookingRequestViewer()
        requestView.Show()
        requestView.InfoForm = Me
    End Sub

    Private Sub BookingViewButton_Click(sender As Object, e As EventArgs) Handles BookingViewButton.Click
        Me.Hide()
        Dim bookView As New BookingsViewer.BookingsViewForm()
        bookView.Show()
        bookView.InfoForm = Me
    End Sub

    Private Sub ReviewButtonClient_Click(sender As Object, e As EventArgs) Handles ReviewButtonClient.Click
        Me.Hide()
        Dim reviewsView As New reviewViewerRemake.ReviewViewerForm
        reviewsView.Show()
        reviewsView.InfoForm = Me
    End Sub

    Private Sub InfoPageForm_Close(sender As Object, e As EventArgs) Handles MyBase.Closed
        Using conn As New SQLiteConnection(connStr1)
            conn.Open()
            Dim refreshNextBookTable As String = "DROP TABLE IF EXISTS bookTable"
            Using cmd As New SQLiteCommand(refreshNextBookTable, conn)
                cmd.ExecuteNonQuery()
            End Using
            conn.Close()
        End Using
    End Sub

    Private Sub InfoPage1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DBMaster.initBookTable()
        DBMaster.initRequestsTable()
        DBMaster.initReviewsTable()
        DBMaster.initLoginTable()
    End Sub
End Class


Module DBMaster
    Public ReadOnly connPathReq As String = IO.Path.Combine(CurDir(), "bookRequestsTable.db")
    Public ReadOnly connStrReq As String = $"Data Source = {connPathReq}"

    Public ReadOnly connPathBook As String = IO.Path.Combine(CurDir(), "bookTable.db")
    Public ReadOnly connStrBook As String = $"Data Source = {connPathBook}"

    Public ReadOnly connPathRev As String = IO.Path.Combine(CurDir(), "reviewsTable.db")
    Public ReadOnly connStrRev As String = $"Data Source = {connPathRev}"

    Public ReadOnly connPathLogin As String = IO.Path.Combine(CurDir(), "clientInfo.db")
    Public ReadOnly connStrLogin As String = $"Data Source = {connPathLogin}"

    Dim refreshedNum As Integer = 0

    Public Sub initBookTable()
        If Not firstLoad Then
            Using conn As New SQLiteConnection(connStrBook)
                conn.Open()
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
                Using cmd As New SQLiteCommand(refreshSQL, conn)
                    cmd.ExecuteNonQuery()
                End Using
                Using cmd As New SQLiteCommand(createSQL, conn)
                    cmd.ExecuteNonQuery()
                End Using
                conn.Close()
            End Using



            refreshedNum += 1
            If refreshedNum = 4 Then
                firstLoad = True
            End If
        End If
    End Sub

    Public Sub initRequestsTable()
        If Not firstLoad Then
            Using conn As New SQLiteConnection(connStrReq)
                conn.Open()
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
                Using cmd As New SQLiteCommand(refreshRequests, conn)
                    cmd.ExecuteNonQuery()
                End Using
                Using cmd As New SQLiteCommand(createRequestsTable, conn)
                    cmd.ExecuteNonQuery()
                End Using
                conn.Close()
            End Using

            refreshedNum += 1
            If refreshedNum = 4 Then
                firstLoad = True
            End If
        End If
    End Sub

    Public Sub initReviewsTable()
        Dim createTable As String = "CREATE TABLE IF NOT EXISTS reviewsTable(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Rating INTEGER, 
    Name TEXT, 
    Notes TEXT 
)"
        Dim refreshTable As String = "DROP TABLE IF EXISTS reviewsTable"
        If Not firstLoad Then
            Using conn As New SQLiteConnection(connStrRev)
                conn.Open()
                Using cmd As New SQLiteCommand(refreshTable, conn)
                    cmd.ExecuteNonQuery()
                End Using
                Using cmd As New SQLiteCommand(createTable, conn)
                    cmd.ExecuteNonQuery()
                End Using
                conn.Close()
            End Using

            refreshedNum += 1
            If refreshedNum = 4 Then
                firstLoad = True
            End If
        End If
    End Sub

    Public Sub initLoginTable()
        Dim createTable As String = "CREATE TABLE IF NOT EXISTS clientInfoTable( 
        Email TEXT,
        Number TEXT,
        Password TEXT
)"
        Dim refreshTable As String = "DROP TABLE IF EXISTS clientInfoTable"

        If Not firstLoad Then
            Using conn As New SQLiteConnection(connStrLogin)
                conn.Open()
                Using cmd As New SQLiteCommand(refreshTable, conn)
                    cmd.ExecuteNonQuery()
                End Using
                Using cmd As New SQLiteCommand(createTable, conn)
                    cmd.ExecuteNonQuery()
                End Using
                conn.Close()
            End Using
            refreshedNum += 1
            If refreshedNum = 4 Then
                firstLoad = True
            End If
        End If
    End Sub


End Module

Module firstLoading
    Public firstLoad As Boolean = False
End Module

