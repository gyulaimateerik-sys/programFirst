<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class CustomerMessageForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.SendButton = New System.Windows.Forms.Button()
        Me.BackButton = New System.Windows.Forms.Button()
        Me.BodyBox = New System.Windows.Forms.TextBox()
        Me.SubjectBox = New System.Windows.Forms.TextBox()
        Me.TitleBox = New System.Windows.Forms.TextBox()
        Me.SubjectBoxLabel = New System.Windows.Forms.TextBox()
        Me.BodyBoxLabel = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'SendButton
        '
        Me.SendButton.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.SendButton.FlatAppearance.BorderSize = 0
        Me.SendButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.SendButton.Location = New System.Drawing.Point(334, 373)
        Me.SendButton.Name = "SendButton"
        Me.SendButton.Size = New System.Drawing.Size(127, 59)
        Me.SendButton.TabIndex = 0
        Me.SendButton.Text = "Send Email"
        Me.SendButton.UseVisualStyleBackColor = False
        '
        'BackButton
        '
        Me.BackButton.BackColor = System.Drawing.Color.Teal
        Me.BackButton.FlatAppearance.BorderSize = 0
        Me.BackButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BackButton.Location = New System.Drawing.Point(12, 389)
        Me.BackButton.Name = "BackButton"
        Me.BackButton.Size = New System.Drawing.Size(100, 49)
        Me.BackButton.TabIndex = 1
        Me.BackButton.Text = "Back"
        Me.BackButton.UseVisualStyleBackColor = False
        '
        'BodyBox
        '
        Me.BodyBox.Location = New System.Drawing.Point(224, 178)
        Me.BodyBox.Multiline = True
        Me.BodyBox.Name = "BodyBox"
        Me.BodyBox.Size = New System.Drawing.Size(356, 150)
        Me.BodyBox.TabIndex = 2
        '
        'SubjectBox
        '
        Me.SubjectBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.SubjectBox.Location = New System.Drawing.Point(225, 111)
        Me.SubjectBox.Name = "SubjectBox"
        Me.SubjectBox.Size = New System.Drawing.Size(354, 26)
        Me.SubjectBox.TabIndex = 3
        '
        'TitleBox
        '
        Me.TitleBox.BackColor = System.Drawing.SystemColors.ButtonShadow
        Me.TitleBox.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TitleBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TitleBox.Location = New System.Drawing.Point(294, 38)
        Me.TitleBox.Name = "TitleBox"
        Me.TitleBox.ReadOnly = True
        Me.TitleBox.Size = New System.Drawing.Size(201, 24)
        Me.TitleBox.TabIndex = 4
        Me.TitleBox.Text = "Send Email to Judit"
        '
        'SubjectBoxLabel
        '
        Me.SubjectBoxLabel.BackColor = System.Drawing.SystemColors.ButtonShadow
        Me.SubjectBoxLabel.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.SubjectBoxLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.SubjectBoxLabel.Location = New System.Drawing.Point(137, 109)
        Me.SubjectBoxLabel.Name = "SubjectBoxLabel"
        Me.SubjectBoxLabel.ReadOnly = True
        Me.SubjectBoxLabel.Size = New System.Drawing.Size(63, 19)
        Me.SubjectBoxLabel.TabIndex = 5
        Me.SubjectBoxLabel.Text = "Subject:"
        '
        'BodyBoxLabel
        '
        Me.BodyBoxLabel.BackColor = System.Drawing.SystemColors.ButtonShadow
        Me.BodyBoxLabel.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.BodyBoxLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.BodyBoxLabel.Location = New System.Drawing.Point(151, 174)
        Me.BodyBoxLabel.Name = "BodyBoxLabel"
        Me.BodyBoxLabel.ReadOnly = True
        Me.BodyBoxLabel.Size = New System.Drawing.Size(45, 19)
        Me.BodyBoxLabel.TabIndex = 6
        Me.BodyBoxLabel.Text = "Body:"
        '
        'CustomerMessageForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ButtonShadow
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.BodyBoxLabel)
        Me.Controls.Add(Me.SubjectBoxLabel)
        Me.Controls.Add(Me.TitleBox)
        Me.Controls.Add(Me.SubjectBox)
        Me.Controls.Add(Me.BodyBox)
        Me.Controls.Add(Me.BackButton)
        Me.Controls.Add(Me.SendButton)
        Me.Name = "CustomerMessageForm"
        Me.Text = "Send Message"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents SendButton As Button
    Friend WithEvents BackButton As Button
    Friend WithEvents BodyBox As TextBox
    Friend WithEvents SubjectBox As TextBox
    Friend WithEvents TitleBox As TextBox
    Friend WithEvents SubjectBoxLabel As TextBox
    Friend WithEvents BodyBoxLabel As TextBox
End Class
