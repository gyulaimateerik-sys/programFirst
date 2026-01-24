<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ReviewForm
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
        Me.SubmitButton = New System.Windows.Forms.Button()
        Me.BackButton = New System.Windows.Forms.Button()
        Me.NameBoxLabel = New System.Windows.Forms.TextBox()
        Me.NotesBoxLabel = New System.Windows.Forms.TextBox()
        Me.NameBox = New System.Windows.Forms.TextBox()
        Me.NotesBox = New System.Windows.Forms.TextBox()
        Me.Star1 = New System.Windows.Forms.Label()
        Me.Star5 = New System.Windows.Forms.Label()
        Me.Star4 = New System.Windows.Forms.Label()
        Me.Star3 = New System.Windows.Forms.Label()
        Me.Star2 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'SubmitButton
        '
        Me.SubmitButton.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.SubmitButton.FlatAppearance.BorderSize = 0
        Me.SubmitButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.SubmitButton.Location = New System.Drawing.Point(306, 348)
        Me.SubmitButton.Name = "SubmitButton"
        Me.SubmitButton.Size = New System.Drawing.Size(165, 81)
        Me.SubmitButton.TabIndex = 0
        Me.SubmitButton.Text = "Submit review"
        Me.SubmitButton.UseVisualStyleBackColor = False
        '
        'BackButton
        '
        Me.BackButton.BackColor = System.Drawing.Color.Teal
        Me.BackButton.FlatAppearance.BorderSize = 0
        Me.BackButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BackButton.Location = New System.Drawing.Point(29, 380)
        Me.BackButton.Name = "BackButton"
        Me.BackButton.Size = New System.Drawing.Size(100, 49)
        Me.BackButton.TabIndex = 1
        Me.BackButton.Text = "Back"
        Me.BackButton.UseVisualStyleBackColor = False
        '
        'NameBoxLabel
        '
        Me.NameBoxLabel.BackColor = System.Drawing.SystemColors.ButtonShadow
        Me.NameBoxLabel.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.NameBoxLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.NameBoxLabel.Location = New System.Drawing.Point(174, 137)
        Me.NameBoxLabel.Name = "NameBoxLabel"
        Me.NameBoxLabel.ReadOnly = True
        Me.NameBoxLabel.Size = New System.Drawing.Size(49, 19)
        Me.NameBoxLabel.TabIndex = 2
        Me.NameBoxLabel.Text = "Name:"
        '
        'NotesBoxLabel
        '
        Me.NotesBoxLabel.BackColor = System.Drawing.SystemColors.ButtonShadow
        Me.NotesBoxLabel.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.NotesBoxLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.NotesBoxLabel.Location = New System.Drawing.Point(174, 178)
        Me.NotesBoxLabel.Name = "NotesBoxLabel"
        Me.NotesBoxLabel.ReadOnly = True
        Me.NotesBoxLabel.Size = New System.Drawing.Size(49, 19)
        Me.NotesBoxLabel.TabIndex = 3
        Me.NotesBoxLabel.Text = "Notes:"
        '
        'NameBox
        '
        Me.NameBox.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.NameBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.NameBox.Location = New System.Drawing.Point(260, 137)
        Me.NameBox.Name = "NameBox"
        Me.NameBox.Size = New System.Drawing.Size(312, 19)
        Me.NameBox.TabIndex = 4
        '
        'NotesBox
        '
        Me.NotesBox.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.NotesBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.NotesBox.Location = New System.Drawing.Point(260, 178)
        Me.NotesBox.Multiline = True
        Me.NotesBox.Name = "NotesBox"
        Me.NotesBox.Size = New System.Drawing.Size(312, 145)
        Me.NotesBox.TabIndex = 5
        '
        'Star1
        '
        Me.Star1.AutoSize = True
        Me.Star1.Font = New System.Drawing.Font("Microsoft Sans Serif", 48.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Star1.ForeColor = System.Drawing.Color.Gold
        Me.Star1.Location = New System.Drawing.Point(204, 27)
        Me.Star1.Name = "Star1"
        Me.Star1.Size = New System.Drawing.Size(76, 73)
        Me.Star1.TabIndex = 6
        Me.Star1.Text = "★"
        '
        'Star5
        '
        Me.Star5.AutoSize = True
        Me.Star5.Font = New System.Drawing.Font("Microsoft Sans Serif", 48.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Star5.ForeColor = System.Drawing.Color.Gold
        Me.Star5.Location = New System.Drawing.Point(532, 27)
        Me.Star5.Name = "Star5"
        Me.Star5.Size = New System.Drawing.Size(76, 73)
        Me.Star5.TabIndex = 7
        Me.Star5.Text = "☆"
        '
        'Star4
        '
        Me.Star4.AutoSize = True
        Me.Star4.Font = New System.Drawing.Font("Microsoft Sans Serif", 48.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Star4.ForeColor = System.Drawing.Color.Gold
        Me.Star4.Location = New System.Drawing.Point(450, 27)
        Me.Star4.Name = "Star4"
        Me.Star4.Size = New System.Drawing.Size(76, 73)
        Me.Star4.TabIndex = 8
        Me.Star4.Text = "☆"
        '
        'Star3
        '
        Me.Star3.AutoSize = True
        Me.Star3.Font = New System.Drawing.Font("Microsoft Sans Serif", 48.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Star3.ForeColor = System.Drawing.Color.Gold
        Me.Star3.Location = New System.Drawing.Point(368, 27)
        Me.Star3.Name = "Star3"
        Me.Star3.Size = New System.Drawing.Size(76, 73)
        Me.Star3.TabIndex = 9
        Me.Star3.Text = "☆"
        '
        'Star2
        '
        Me.Star2.AutoSize = True
        Me.Star2.Font = New System.Drawing.Font("Microsoft Sans Serif", 48.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.Star2.ForeColor = System.Drawing.Color.Gold
        Me.Star2.Location = New System.Drawing.Point(286, 27)
        Me.Star2.Name = "Star2"
        Me.Star2.Size = New System.Drawing.Size(76, 73)
        Me.Star2.TabIndex = 10
        Me.Star2.Text = "☆"
        '
        'ReviewForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ButtonShadow
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.Star2)
        Me.Controls.Add(Me.Star3)
        Me.Controls.Add(Me.Star4)
        Me.Controls.Add(Me.Star5)
        Me.Controls.Add(Me.Star1)
        Me.Controls.Add(Me.NotesBox)
        Me.Controls.Add(Me.NameBox)
        Me.Controls.Add(Me.NotesBoxLabel)
        Me.Controls.Add(Me.NameBoxLabel)
        Me.Controls.Add(Me.BackButton)
        Me.Controls.Add(Me.SubmitButton)
        Me.Name = "ReviewForm"
        Me.Text = "Leave a review!"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents SubmitButton As Button
    Friend WithEvents BackButton As Button
    Friend WithEvents NameBoxLabel As TextBox
    Friend WithEvents NotesBoxLabel As TextBox
    Friend WithEvents NameBox As TextBox
    Friend WithEvents NotesBox As TextBox
    Friend WithEvents Star1 As Label
    Friend WithEvents Star5 As Label
    Friend WithEvents Star4 As Label
    Friend WithEvents Star3 As Label
    Friend WithEvents Star2 As Label
End Class
