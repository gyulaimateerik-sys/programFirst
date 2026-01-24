<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class BookingRequestViewer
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
        Me.BackButton = New System.Windows.Forms.Button()
        Me.RejectButton = New System.Windows.Forms.Button()
        Me.AcceptRequestButton = New System.Windows.Forms.Button()
        Me.RequestsView = New System.Windows.Forms.DataGridView()
        Me.GuideBox = New System.Windows.Forms.TextBox()
        Me.TitleBox = New System.Windows.Forms.TextBox()
        Me.Namecolumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Emailcolumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Numbercolumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Locationcolumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Datecolumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Startcolumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Endcolumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Receptioncolumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Infocolumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Questioncolumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.RequestsView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'BackButton
        '
        Me.BackButton.BackColor = System.Drawing.Color.Teal
        Me.BackButton.FlatAppearance.BorderSize = 0
        Me.BackButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BackButton.Location = New System.Drawing.Point(12, 472)
        Me.BackButton.Name = "BackButton"
        Me.BackButton.Size = New System.Drawing.Size(100, 49)
        Me.BackButton.TabIndex = 0
        Me.BackButton.Text = "Back"
        Me.BackButton.UseVisualStyleBackColor = False
        '
        'RejectButton
        '
        Me.RejectButton.BackColor = System.Drawing.Color.IndianRed
        Me.RejectButton.FlatAppearance.BorderSize = 0
        Me.RejectButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.RejectButton.Location = New System.Drawing.Point(262, 392)
        Me.RejectButton.Name = "RejectButton"
        Me.RejectButton.Size = New System.Drawing.Size(137, 62)
        Me.RejectButton.TabIndex = 1
        Me.RejectButton.Text = "Reject"
        Me.RejectButton.UseVisualStyleBackColor = False
        '
        'AcceptRequestButton
        '
        Me.AcceptRequestButton.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.AcceptRequestButton.FlatAppearance.BorderSize = 0
        Me.AcceptRequestButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.AcceptRequestButton.Location = New System.Drawing.Point(420, 392)
        Me.AcceptRequestButton.Name = "AcceptRequestButton"
        Me.AcceptRequestButton.Size = New System.Drawing.Size(137, 62)
        Me.AcceptRequestButton.TabIndex = 2
        Me.AcceptRequestButton.Text = "Accept"
        Me.AcceptRequestButton.UseVisualStyleBackColor = False
        '
        'RequestsView
        '
        Me.RequestsView.BackgroundColor = System.Drawing.SystemColors.ScrollBar
        Me.RequestsView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.RequestsView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Namecolumn, Me.Emailcolumn, Me.Numbercolumn, Me.Locationcolumn, Me.Datecolumn, Me.Startcolumn, Me.Endcolumn, Me.Receptioncolumn, Me.Infocolumn, Me.Questioncolumn})
        Me.RequestsView.Location = New System.Drawing.Point(78, 147)
        Me.RequestsView.MultiSelect = False
        Me.RequestsView.Name = "RequestsView"
        Me.RequestsView.ReadOnly = True
        Me.RequestsView.Size = New System.Drawing.Size(674, 215)
        Me.RequestsView.TabIndex = 3
        '
        'GuideBox
        '
        Me.GuideBox.BackColor = System.Drawing.SystemColors.ButtonShadow
        Me.GuideBox.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.GuideBox.Location = New System.Drawing.Point(88, 364)
        Me.GuideBox.Name = "GuideBox"
        Me.GuideBox.Size = New System.Drawing.Size(403, 13)
        Me.GuideBox.TabIndex = 4
        Me.GuideBox.Text = "*Click on the cell to the left of the row you wish to select, double click it to " &
    "deselect it. "
        '
        'TitleBox
        '
        Me.TitleBox.BackColor = System.Drawing.SystemColors.ButtonShadow
        Me.TitleBox.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TitleBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.TitleBox.Location = New System.Drawing.Point(235, 81)
        Me.TitleBox.Multiline = True
        Me.TitleBox.Name = "TitleBox"
        Me.TitleBox.Size = New System.Drawing.Size(352, 39)
        Me.TitleBox.TabIndex = 5
        Me.TitleBox.Text = "Accept or reject booking requests below:"
        '
        'Namecolumn
        '
        Me.Namecolumn.HeaderText = "Name"
        Me.Namecolumn.Name = "Namecolumn"
        Me.Namecolumn.ReadOnly = True
        '
        'Emailcolumn
        '
        Me.Emailcolumn.HeaderText = "Email"
        Me.Emailcolumn.Name = "Emailcolumn"
        Me.Emailcolumn.ReadOnly = True
        '
        'Numbercolumn
        '
        Me.Numbercolumn.HeaderText = "Phone Number"
        Me.Numbercolumn.Name = "Numbercolumn"
        Me.Numbercolumn.ReadOnly = True
        '
        'Locationcolumn
        '
        Me.Locationcolumn.HeaderText = "Location"
        Me.Locationcolumn.Name = "Locationcolumn"
        Me.Locationcolumn.ReadOnly = True
        '
        'Datecolumn
        '
        Me.Datecolumn.HeaderText = "Date"
        Me.Datecolumn.Name = "Datecolumn"
        Me.Datecolumn.ReadOnly = True
        '
        'Startcolumn
        '
        Me.Startcolumn.HeaderText = "Start Time"
        Me.Startcolumn.Name = "Startcolumn"
        Me.Startcolumn.ReadOnly = True
        '
        'Endcolumn
        '
        Me.Endcolumn.HeaderText = "End Time"
        Me.Endcolumn.Name = "Endcolumn"
        Me.Endcolumn.ReadOnly = True
        '
        'Receptioncolumn
        '
        Me.Receptioncolumn.HeaderText = "Reception"
        Me.Receptioncolumn.Name = "Receptioncolumn"
        Me.Receptioncolumn.ReadOnly = True
        '
        'Infocolumn
        '
        Me.Infocolumn.HeaderText = "Info"
        Me.Infocolumn.Name = "Infocolumn"
        Me.Infocolumn.ReadOnly = True
        '
        'Questioncolumn
        '
        Me.Questioncolumn.HeaderText = "Questions"
        Me.Questioncolumn.Name = "Questioncolumn"
        Me.Questioncolumn.ReadOnly = True
        '
        'BookingRequestViewer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ButtonShadow
        Me.ClientSize = New System.Drawing.Size(836, 533)
        Me.Controls.Add(Me.TitleBox)
        Me.Controls.Add(Me.GuideBox)
        Me.Controls.Add(Me.RequestsView)
        Me.Controls.Add(Me.AcceptRequestButton)
        Me.Controls.Add(Me.RejectButton)
        Me.Controls.Add(Me.BackButton)
        Me.Name = "BookingRequestViewer"
        Me.Text = "Booking Requests"
        CType(Me.RequestsView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents BackButton As Button
    Friend WithEvents RejectButton As Button
    Friend WithEvents AcceptRequestButton As Button
    Friend WithEvents RequestsView As DataGridView
    Friend WithEvents GuideBox As TextBox
    Friend WithEvents TitleBox As TextBox
    Friend WithEvents Namecolumn As DataGridViewTextBoxColumn
    Friend WithEvents Emailcolumn As DataGridViewTextBoxColumn
    Friend WithEvents Numbercolumn As DataGridViewTextBoxColumn
    Friend WithEvents Locationcolumn As DataGridViewTextBoxColumn
    Friend WithEvents Datecolumn As DataGridViewTextBoxColumn
    Friend WithEvents Startcolumn As DataGridViewTextBoxColumn
    Friend WithEvents Endcolumn As DataGridViewTextBoxColumn
    Friend WithEvents Receptioncolumn As DataGridViewTextBoxColumn
    Friend WithEvents Infocolumn As DataGridViewTextBoxColumn
    Friend WithEvents Questioncolumn As DataGridViewTextBoxColumn
End Class
