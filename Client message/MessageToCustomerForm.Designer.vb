<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MessageToCustomerForm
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
        Me.TitleBox = New System.Windows.Forms.TextBox()
        Me.SubjectBox = New System.Windows.Forms.TextBox()
        Me.BodyBox = New System.Windows.Forms.TextBox()
        Me.SubjectBoxLabel = New System.Windows.Forms.TextBox()
        Me.BodyBoxLabel = New System.Windows.Forms.TextBox()
        Me.EmailAddBoxLabel = New System.Windows.Forms.TextBox()
        Me.EmailAddBox = New System.Windows.Forms.TextBox()
        Me.SendButton = New System.Windows.Forms.Button()
        Me.BackButton = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'TitleBox
        '
        Me.TitleBox.BackColor = System.Drawing.SystemColors.ButtonShadow
        Me.TitleBox.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TitleBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TitleBox.Location = New System.Drawing.Point(255, 40)
        Me.TitleBox.Name = "TitleBox"
        Me.TitleBox.ReadOnly = True
        Me.TitleBox.Size = New System.Drawing.Size(269, 25)
        Me.TitleBox.TabIndex = 0
        Me.TitleBox.Text = "Send message to customer"
        '
        'SubjectBox
        '
        Me.SubjectBox.BackColor = System.Drawing.SystemColors.Window
        Me.SubjectBox.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.SubjectBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.SubjectBox.Location = New System.Drawing.Point(245, 164)
        Me.SubjectBox.Name = "SubjectBox"
        Me.SubjectBox.Size = New System.Drawing.Size(370, 19)
        Me.SubjectBox.TabIndex = 1
        '
        'BodyBox
        '
        Me.BodyBox.BackColor = System.Drawing.SystemColors.Window
        Me.BodyBox.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.BodyBox.Location = New System.Drawing.Point(245, 207)
        Me.BodyBox.Multiline = True
        Me.BodyBox.Name = "BodyBox"
        Me.BodyBox.Size = New System.Drawing.Size(370, 126)
        Me.BodyBox.TabIndex = 2
        '
        'SubjectBoxLabel
        '
        Me.SubjectBoxLabel.BackColor = System.Drawing.SystemColors.ButtonShadow
        Me.SubjectBoxLabel.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.SubjectBoxLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.SubjectBoxLabel.Location = New System.Drawing.Point(168, 164)
        Me.SubjectBoxLabel.Name = "SubjectBoxLabel"
        Me.SubjectBoxLabel.ReadOnly = True
        Me.SubjectBoxLabel.Size = New System.Drawing.Size(68, 19)
        Me.SubjectBoxLabel.TabIndex = 3
        Me.SubjectBoxLabel.Text = "Subject:"
        '
        'BodyBoxLabel
        '
        Me.BodyBoxLabel.BackColor = System.Drawing.SystemColors.ButtonShadow
        Me.BodyBoxLabel.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.BodyBoxLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.BodyBoxLabel.Location = New System.Drawing.Point(182, 207)
        Me.BodyBoxLabel.Name = "BodyBoxLabel"
        Me.BodyBoxLabel.ReadOnly = True
        Me.BodyBoxLabel.Size = New System.Drawing.Size(54, 19)
        Me.BodyBoxLabel.TabIndex = 4
        Me.BodyBoxLabel.Text = "Body:"
        '
        'EmailAddBoxLabel
        '
        Me.EmailAddBoxLabel.BackColor = System.Drawing.SystemColors.ButtonShadow
        Me.EmailAddBoxLabel.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.EmailAddBoxLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.EmailAddBoxLabel.Location = New System.Drawing.Point(120, 120)
        Me.EmailAddBoxLabel.Name = "EmailAddBoxLabel"
        Me.EmailAddBoxLabel.ReadOnly = True
        Me.EmailAddBoxLabel.Size = New System.Drawing.Size(116, 19)
        Me.EmailAddBoxLabel.TabIndex = 5
        Me.EmailAddBoxLabel.Text = "Email Address:"
        '
        'EmailAddBox
        '
        Me.EmailAddBox.BackColor = System.Drawing.SystemColors.Window
        Me.EmailAddBox.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.EmailAddBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.EmailAddBox.Location = New System.Drawing.Point(245, 120)
        Me.EmailAddBox.Name = "EmailAddBox"
        Me.EmailAddBox.Size = New System.Drawing.Size(370, 19)
        Me.EmailAddBox.TabIndex = 6
        '
        'SendButton
        '
        Me.SendButton.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.SendButton.FlatAppearance.BorderSize = 0
        Me.SendButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.SendButton.Location = New System.Drawing.Point(328, 382)
        Me.SendButton.Name = "SendButton"
        Me.SendButton.Size = New System.Drawing.Size(127, 59)
        Me.SendButton.TabIndex = 7
        Me.SendButton.Text = "Send"
        Me.SendButton.UseVisualStyleBackColor = False
        '
        'BackButton
        '
        Me.BackButton.BackColor = System.Drawing.Color.Teal
        Me.BackButton.FlatAppearance.BorderSize = 0
        Me.BackButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BackButton.Location = New System.Drawing.Point(12, 392)
        Me.BackButton.Name = "BackButton"
        Me.BackButton.Size = New System.Drawing.Size(100, 49)
        Me.BackButton.TabIndex = 8
        Me.BackButton.Text = "Back"
        Me.BackButton.UseVisualStyleBackColor = False
        '
        'MessageToCustomerForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ButtonShadow
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.BackButton)
        Me.Controls.Add(Me.SendButton)
        Me.Controls.Add(Me.EmailAddBox)
        Me.Controls.Add(Me.EmailAddBoxLabel)
        Me.Controls.Add(Me.BodyBoxLabel)
        Me.Controls.Add(Me.SubjectBoxLabel)
        Me.Controls.Add(Me.BodyBox)
        Me.Controls.Add(Me.SubjectBox)
        Me.Controls.Add(Me.TitleBox)
        Me.Name = "MessageToCustomerForm"
        Me.Text = "Send Message"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents TitleBox As TextBox
    Friend WithEvents SubjectBox As TextBox
    Friend WithEvents BodyBox As TextBox
    Friend WithEvents SubjectBoxLabel As TextBox
    Friend WithEvents BodyBoxLabel As TextBox
    Friend WithEvents EmailAddBoxLabel As TextBox
    Friend WithEvents EmailAddBox As TextBox
    Friend WithEvents SendButton As Button
    Friend WithEvents BackButton As Button
End Class
