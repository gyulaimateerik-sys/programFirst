<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class InfoPage1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(InfoPage1))
        Me.BookButton = New System.Windows.Forms.Button()
        Me.BookingBox = New System.Windows.Forms.TextBox()
        Me.ExitButton = New System.Windows.Forms.Button()
        Me.TitleBox = New System.Windows.Forms.TextBox()
        Me.HeaderBox = New System.Windows.Forms.TextBox()
        Me.BodyBox1 = New System.Windows.Forms.TextBox()
        Me.BodyBox2 = New System.Windows.Forms.TextBox()
        Me.ContactBox = New System.Windows.Forms.TextBox()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.EmailCustomerButton = New System.Windows.Forms.Button()
        Me.ReviewBox = New System.Windows.Forms.TextBox()
        Me.ReviewButton = New System.Windows.Forms.Button()
        Me.ReviewViewButton = New System.Windows.Forms.Button()
        Me.SignInButton = New System.Windows.Forms.Button()
        Me.BookRequestsButton = New System.Windows.Forms.Button()
        Me.BookingViewButton = New System.Windows.Forms.Button()
        Me.EmailClientButton = New System.Windows.Forms.Button()
        Me.ReviewButtonClient = New System.Windows.Forms.Button()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'BookButton
        '
        Me.BookButton.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.BookButton.FlatAppearance.BorderSize = 0
        Me.BookButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BookButton.Location = New System.Drawing.Point(591, 357)
        Me.BookButton.Name = "BookButton"
        Me.BookButton.Size = New System.Drawing.Size(126, 37)
        Me.BookButton.TabIndex = 0
        Me.BookButton.Text = "Book Now"
        Me.BookButton.UseVisualStyleBackColor = False
        '
        'BookingBox
        '
        Me.BookingBox.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.BookingBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.BookingBox.Location = New System.Drawing.Point(591, 310)
        Me.BookingBox.Multiline = True
        Me.BookingBox.Name = "BookingBox"
        Me.BookingBox.ReadOnly = True
        Me.BookingBox.Size = New System.Drawing.Size(126, 41)
        Me.BookingBox.TabIndex = 1
        Me.BookingBox.Text = "Would you like to make a booking?"
        Me.BookingBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'ExitButton
        '
        Me.ExitButton.BackColor = System.Drawing.Color.IndianRed
        Me.ExitButton.FlatAppearance.BorderSize = 0
        Me.ExitButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ExitButton.Location = New System.Drawing.Point(692, 12)
        Me.ExitButton.Name = "ExitButton"
        Me.ExitButton.Size = New System.Drawing.Size(100, 49)
        Me.ExitButton.TabIndex = 2
        Me.ExitButton.Text = "Exit Application"
        Me.ExitButton.UseVisualStyleBackColor = False
        '
        'TitleBox
        '
        Me.TitleBox.BackColor = System.Drawing.SystemColors.ButtonShadow
        Me.TitleBox.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TitleBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TitleBox.Location = New System.Drawing.Point(252, 12)
        Me.TitleBox.Name = "TitleBox"
        Me.TitleBox.ReadOnly = True
        Me.TitleBox.Size = New System.Drawing.Size(281, 24)
        Me.TitleBox.TabIndex = 4
        Me.TitleBox.Text = "Welcome to Judit's Body Art!"
        '
        'HeaderBox
        '
        Me.HeaderBox.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.HeaderBox.Cursor = System.Windows.Forms.Cursors.Default
        Me.HeaderBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.HeaderBox.Location = New System.Drawing.Point(11, 69)
        Me.HeaderBox.Multiline = True
        Me.HeaderBox.Name = "HeaderBox"
        Me.HeaderBox.ReadOnly = True
        Me.HeaderBox.Size = New System.Drawing.Size(173, 23)
        Me.HeaderBox.TabIndex = 5
        Me.HeaderBox.Text = "What is Judit's Body Art?"
        '
        'BodyBox1
        '
        Me.BodyBox1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.BodyBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.BodyBox1.Location = New System.Drawing.Point(11, 89)
        Me.BodyBox1.Multiline = True
        Me.BodyBox1.Name = "BodyBox1"
        Me.BodyBox1.ReadOnly = True
        Me.BodyBox1.Size = New System.Drawing.Size(173, 167)
        Me.BodyBox1.TabIndex = 6
        Me.BodyBox1.Text = resources.GetString("BodyBox1.Text")
        '
        'BodyBox2
        '
        Me.BodyBox2.AcceptsReturn = True
        Me.BodyBox2.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.BodyBox2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.BodyBox2.Location = New System.Drawing.Point(11, 254)
        Me.BodyBox2.Multiline = True
        Me.BodyBox2.Name = "BodyBox2"
        Me.BodyBox2.ReadOnly = True
        Me.BodyBox2.Size = New System.Drawing.Size(173, 149)
        Me.BodyBox2.TabIndex = 7
        Me.BodyBox2.Text = "-Face painting " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "-Glitter tattoos " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "-Ink tattoos " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "-Hair extensions " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "-Hair braid" &
    "ing " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "-Face jewellery " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "-Bracelets " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "-Hand-crocheted handbags and tops" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'ContactBox
        '
        Me.ContactBox.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.ContactBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ContactBox.Location = New System.Drawing.Point(569, 119)
        Me.ContactBox.Multiline = True
        Me.ContactBox.Name = "ContactBox"
        Me.ContactBox.ReadOnly = True
        Me.ContactBox.Size = New System.Drawing.Size(224, 85)
        Me.ContactBox.TabIndex = 9
        Me.ContactBox.Text = "You can contact Judit via email at example@email.com or on Facebook using this li" &
    "nk: https://www.facebook.com/juditsbodyart ."
        '
        'PictureBox2
        '
        Me.PictureBox2.Image = Global.Info_Page.My.Resources.Resources.examplePhoto2Resized
        Me.PictureBox2.Location = New System.Drawing.Point(442, 119)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(121, 116)
        Me.PictureBox2.TabIndex = 10
        Me.PictureBox2.TabStop = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.Info_Page.My.Resources.Resources.examplePhoto1
        Me.PictureBox1.Location = New System.Drawing.Point(190, 69)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(218, 216)
        Me.PictureBox1.TabIndex = 8
        Me.PictureBox1.TabStop = False
        '
        'EmailCustomerButton
        '
        Me.EmailCustomerButton.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.EmailCustomerButton.FlatAppearance.BorderSize = 0
        Me.EmailCustomerButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.EmailCustomerButton.Location = New System.Drawing.Point(609, 221)
        Me.EmailCustomerButton.Name = "EmailCustomerButton"
        Me.EmailCustomerButton.Size = New System.Drawing.Size(129, 53)
        Me.EmailCustomerButton.TabIndex = 11
        Me.EmailCustomerButton.Text = "Email Judit"
        Me.EmailCustomerButton.UseVisualStyleBackColor = False
        '
        'ReviewBox
        '
        Me.ReviewBox.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.ReviewBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.ReviewBox.Location = New System.Drawing.Point(352, 312)
        Me.ReviewBox.Multiline = True
        Me.ReviewBox.Name = "ReviewBox"
        Me.ReviewBox.ReadOnly = True
        Me.ReviewBox.Size = New System.Drawing.Size(181, 40)
        Me.ReviewBox.TabIndex = 12
        Me.ReviewBox.Text = "Want to talk about your own experience? Leave a review!"
        '
        'ReviewButton
        '
        Me.ReviewButton.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ReviewButton.FlatAppearance.BorderSize = 0
        Me.ReviewButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ReviewButton.Location = New System.Drawing.Point(391, 358)
        Me.ReviewButton.Name = "ReviewButton"
        Me.ReviewButton.Size = New System.Drawing.Size(102, 43)
        Me.ReviewButton.TabIndex = 13
        Me.ReviewButton.Text = "Leave a review"
        Me.ReviewButton.UseVisualStyleBackColor = False
        '
        'ReviewViewButton
        '
        Me.ReviewViewButton.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ReviewViewButton.FlatAppearance.BorderSize = 0
        Me.ReviewViewButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ReviewViewButton.Location = New System.Drawing.Point(206, 312)
        Me.ReviewViewButton.Name = "ReviewViewButton"
        Me.ReviewViewButton.Size = New System.Drawing.Size(113, 77)
        Me.ReviewViewButton.TabIndex = 14
        Me.ReviewViewButton.Text = "See what others say"
        Me.ReviewViewButton.UseVisualStyleBackColor = False
        '
        'SignInButton
        '
        Me.SignInButton.FlatAppearance.BorderSize = 0
        Me.SignInButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.SignInButton.Location = New System.Drawing.Point(2, 3)
        Me.SignInButton.Name = "SignInButton"
        Me.SignInButton.Size = New System.Drawing.Size(78, 23)
        Me.SignInButton.TabIndex = 3
        Me.SignInButton.Text = "Admin sign in"
        Me.SignInButton.UseVisualStyleBackColor = True
        '
        'BookRequestsButton
        '
        Me.BookRequestsButton.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.BookRequestsButton.FlatAppearance.BorderSize = 0
        Me.BookRequestsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BookRequestsButton.Location = New System.Drawing.Point(580, 312)
        Me.BookRequestsButton.Name = "BookRequestsButton"
        Me.BookRequestsButton.Size = New System.Drawing.Size(148, 62)
        Me.BookRequestsButton.TabIndex = 15
        Me.BookRequestsButton.Text = "Booking requests"
        Me.BookRequestsButton.UseVisualStyleBackColor = False
        Me.BookRequestsButton.Visible = False
        '
        'BookingViewButton
        '
        Me.BookingViewButton.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.BookingViewButton.FlatAppearance.BorderSize = 0
        Me.BookingViewButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BookingViewButton.Location = New System.Drawing.Point(580, 380)
        Me.BookingViewButton.Name = "BookingViewButton"
        Me.BookingViewButton.Size = New System.Drawing.Size(147, 62)
        Me.BookingViewButton.TabIndex = 16
        Me.BookingViewButton.Text = "Bookings"
        Me.BookingViewButton.UseVisualStyleBackColor = False
        Me.BookingViewButton.Visible = False
        '
        'EmailClientButton
        '
        Me.EmailClientButton.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.EmailClientButton.FlatAppearance.BorderSize = 0
        Me.EmailClientButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.EmailClientButton.Location = New System.Drawing.Point(609, 229)
        Me.EmailClientButton.Name = "EmailClientButton"
        Me.EmailClientButton.Size = New System.Drawing.Size(129, 53)
        Me.EmailClientButton.TabIndex = 17
        Me.EmailClientButton.Text = "Email customer"
        Me.EmailClientButton.UseVisualStyleBackColor = False
        Me.EmailClientButton.Visible = False
        '
        'ReviewButtonClient
        '
        Me.ReviewButtonClient.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ReviewButtonClient.FlatAppearance.BorderSize = 0
        Me.ReviewButtonClient.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ReviewButtonClient.Location = New System.Drawing.Point(266, 358)
        Me.ReviewButtonClient.Name = "ReviewButtonClient"
        Me.ReviewButtonClient.Size = New System.Drawing.Size(142, 64)
        Me.ReviewButtonClient.TabIndex = 18
        Me.ReviewButtonClient.Text = "See reviews"
        Me.ReviewButtonClient.UseVisualStyleBackColor = False
        Me.ReviewButtonClient.Visible = False
        '
        'InfoPage1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ButtonShadow
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.ReviewButtonClient)
        Me.Controls.Add(Me.EmailClientButton)
        Me.Controls.Add(Me.BookingViewButton)
        Me.Controls.Add(Me.BookRequestsButton)
        Me.Controls.Add(Me.ReviewViewButton)
        Me.Controls.Add(Me.ReviewButton)
        Me.Controls.Add(Me.ReviewBox)
        Me.Controls.Add(Me.EmailCustomerButton)
        Me.Controls.Add(Me.PictureBox2)
        Me.Controls.Add(Me.ContactBox)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.BodyBox2)
        Me.Controls.Add(Me.BodyBox1)
        Me.Controls.Add(Me.HeaderBox)
        Me.Controls.Add(Me.TitleBox)
        Me.Controls.Add(Me.SignInButton)
        Me.Controls.Add(Me.ExitButton)
        Me.Controls.Add(Me.BookingBox)
        Me.Controls.Add(Me.BookButton)
        Me.Name = "InfoPage1"
        Me.Text = "Judit's Body Art"
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents BookButton As Button
    Friend WithEvents BookingBox As TextBox
    Friend WithEvents ExitButton As Button
    Friend WithEvents TitleBox As TextBox
    Friend WithEvents HeaderBox As TextBox
    Friend WithEvents BodyBox1 As TextBox
    Friend WithEvents BodyBox2 As TextBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents ContactBox As TextBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents EmailCustomerButton As Button
    Friend WithEvents ReviewBox As TextBox
    Friend WithEvents ReviewButton As Button
    Friend WithEvents ReviewViewButton As Button
    Friend WithEvents SignInButton As Button
    Friend WithEvents BookRequestsButton As Button
    Friend WithEvents BookingViewButton As Button
    Friend WithEvents EmailClientButton As Button
    Friend WithEvents ReviewButtonClient As Button
End Class
