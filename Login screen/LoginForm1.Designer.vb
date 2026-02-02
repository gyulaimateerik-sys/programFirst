<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class LoginForm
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
        Me.Header1 = New System.Windows.Forms.TextBox()
        Me.EmailBox = New System.Windows.Forms.TextBox()
        Me.PasswordBox = New System.Windows.Forms.TextBox()
        Me.FieldLabel2 = New System.Windows.Forms.TextBox()
        Me.FieldLabel1 = New System.Windows.Forms.TextBox()
        Me.LoginButton = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Header1
        '
        Me.Header1.BackColor = System.Drawing.SystemColors.ControlDark
        Me.Header1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.Header1.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Header1.Location = New System.Drawing.Point(237, 24)
        Me.Header1.Name = "Header1"
        Me.Header1.ReadOnly = True
        Me.Header1.Size = New System.Drawing.Size(209, 37)
        Me.Header1.TabIndex = 0
        Me.Header1.TabStop = False
        Me.Header1.Text = "Account Login"
        '
        'EmailBox
        '
        Me.EmailBox.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.EmailBox.Location = New System.Drawing.Point(272, 141)
        Me.EmailBox.Name = "EmailBox"
        Me.EmailBox.Size = New System.Drawing.Size(234, 13)
        Me.EmailBox.TabIndex = 1
        '
        'PasswordBox
        '
        Me.PasswordBox.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.PasswordBox.Location = New System.Drawing.Point(272, 208)
        Me.PasswordBox.Name = "PasswordBox"
        Me.PasswordBox.Size = New System.Drawing.Size(234, 13)
        Me.PasswordBox.TabIndex = 2
        '
        'FieldLabel2
        '
        Me.FieldLabel2.BackColor = System.Drawing.SystemColors.ControlDark
        Me.FieldLabel2.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.FieldLabel2.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FieldLabel2.Location = New System.Drawing.Point(142, 205)
        Me.FieldLabel2.Name = "FieldLabel2"
        Me.FieldLabel2.ReadOnly = True
        Me.FieldLabel2.Size = New System.Drawing.Size(107, 23)
        Me.FieldLabel2.TabIndex = 3
        Me.FieldLabel2.Text = "Password:"
        '
        'FieldLabel1
        '
        Me.FieldLabel1.BackColor = System.Drawing.SystemColors.ControlDark
        Me.FieldLabel1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.FieldLabel1.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FieldLabel1.Location = New System.Drawing.Point(103, 138)
        Me.FieldLabel1.Name = "FieldLabel1"
        Me.FieldLabel1.ReadOnly = True
        Me.FieldLabel1.Size = New System.Drawing.Size(146, 23)
        Me.FieldLabel1.TabIndex = 4
        Me.FieldLabel1.Text = "Email address:"
        '
        'LoginButton
        '
        Me.LoginButton.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.LoginButton.FlatAppearance.BorderSize = 0
        Me.LoginButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.LoginButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LoginButton.Location = New System.Drawing.Point(237, 296)
        Me.LoginButton.Name = "LoginButton"
        Me.LoginButton.Size = New System.Drawing.Size(170, 58)
        Me.LoginButton.TabIndex = 5
        Me.LoginButton.Text = "Login"
        Me.LoginButton.UseVisualStyleBackColor = False
        '
        'LoginForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ButtonShadow
        Me.ClientSize = New System.Drawing.Size(694, 388)
        Me.Controls.Add(Me.LoginButton)
        Me.Controls.Add(Me.FieldLabel1)
        Me.Controls.Add(Me.FieldLabel2)
        Me.Controls.Add(Me.PasswordBox)
        Me.Controls.Add(Me.EmailBox)
        Me.Controls.Add(Me.Header1)
        Me.Name = "LoginForm"
        Me.Text = "Login form"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Header1 As TextBox
    Friend WithEvents EmailBox As TextBox
    Friend WithEvents PasswordBox As TextBox
    Friend WithEvents FieldLabel2 As TextBox
    Friend WithEvents FieldLabel1 As TextBox
    Friend WithEvents LoginButton As Button
End Class
