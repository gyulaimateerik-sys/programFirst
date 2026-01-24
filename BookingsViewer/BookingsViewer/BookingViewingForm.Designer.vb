<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class BookingsViewForm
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
        Me.BookingsView = New System.Windows.Forms.DataGridView()
        Me.CustomerName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerEmailAddress = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Location = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EventDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.StartTime = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EndTime = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Reception = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ExtraInfo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Paid = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BackButton = New System.Windows.Forms.Button()
        Me.ModifyButton = New System.Windows.Forms.Button()
        Me.RemoveButton = New System.Windows.Forms.Button()
        Me.GuideBox = New System.Windows.Forms.TextBox()
        CType(Me.BookingsView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'BookingsView
        '
        Me.BookingsView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.BookingsView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.CustomerName, Me.CustomerEmailAddress, Me.CustomerNumber, Me.Location, Me.EventDate, Me.StartTime, Me.EndTime, Me.Reception, Me.ExtraInfo, Me.Paid})
        Me.BookingsView.Location = New System.Drawing.Point(21, 45)
        Me.BookingsView.MultiSelect = False
        Me.BookingsView.Name = "BookingsView"
        Me.BookingsView.ReadOnly = True
        Me.BookingsView.Size = New System.Drawing.Size(944, 230)
        Me.BookingsView.TabIndex = 0
        '
        'CustomerName
        '
        Me.CustomerName.HeaderText = "Name"
        Me.CustomerName.Name = "CustomerName"
        Me.CustomerName.ReadOnly = True
        '
        'CustomerEmailAddress
        '
        Me.CustomerEmailAddress.HeaderText = "Email Address"
        Me.CustomerEmailAddress.Name = "CustomerEmailAddress"
        Me.CustomerEmailAddress.ReadOnly = True
        '
        'CustomerNumber
        '
        Me.CustomerNumber.HeaderText = "Phone Number"
        Me.CustomerNumber.Name = "CustomerNumber"
        Me.CustomerNumber.ReadOnly = True
        '
        'Location
        '
        Me.Location.HeaderText = "Event Location"
        Me.Location.Name = "Location"
        Me.Location.ReadOnly = True
        '
        'EventDate
        '
        Me.EventDate.HeaderText = "Event Date"
        Me.EventDate.Name = "EventDate"
        Me.EventDate.ReadOnly = True
        '
        'StartTime
        '
        Me.StartTime.HeaderText = "Event Start"
        Me.StartTime.Name = "StartTime"
        Me.StartTime.ReadOnly = True
        '
        'EndTime
        '
        Me.EndTime.HeaderText = "Event End"
        Me.EndTime.Name = "EndTime"
        Me.EndTime.ReadOnly = True
        '
        'Reception
        '
        Me.Reception.HeaderText = "Event Reception"
        Me.Reception.Name = "Reception"
        Me.Reception.ReadOnly = True
        '
        'ExtraInfo
        '
        Me.ExtraInfo.HeaderText = "Extra Information"
        Me.ExtraInfo.Name = "ExtraInfo"
        Me.ExtraInfo.ReadOnly = True
        '
        'Paid
        '
        Me.Paid.HeaderText = "Paid"
        Me.Paid.Name = "Paid"
        Me.Paid.ReadOnly = True
        '
        'BackButton
        '
        Me.BackButton.BackColor = System.Drawing.Color.Teal
        Me.BackButton.FlatAppearance.BorderSize = 0
        Me.BackButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BackButton.Location = New System.Drawing.Point(24, 389)
        Me.BackButton.Name = "BackButton"
        Me.BackButton.Size = New System.Drawing.Size(100, 49)
        Me.BackButton.TabIndex = 1
        Me.BackButton.Text = "Back"
        Me.BackButton.UseVisualStyleBackColor = False
        '
        'ModifyButton
        '
        Me.ModifyButton.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ModifyButton.FlatAppearance.BorderSize = 0
        Me.ModifyButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ModifyButton.Location = New System.Drawing.Point(21, 281)
        Me.ModifyButton.Name = "ModifyButton"
        Me.ModifyButton.Size = New System.Drawing.Size(114, 52)
        Me.ModifyButton.TabIndex = 2
        Me.ModifyButton.Text = "Modify"
        Me.ModifyButton.UseVisualStyleBackColor = False
        '
        'RemoveButton
        '
        Me.RemoveButton.BackColor = System.Drawing.Color.IndianRed
        Me.RemoveButton.FlatAppearance.BorderSize = 0
        Me.RemoveButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.RemoveButton.Location = New System.Drawing.Point(885, 281)
        Me.RemoveButton.Name = "RemoveButton"
        Me.RemoveButton.Size = New System.Drawing.Size(80, 36)
        Me.RemoveButton.TabIndex = 3
        Me.RemoveButton.Text = "Remove Booking"
        Me.RemoveButton.UseVisualStyleBackColor = False
        '
        'GuideBox
        '
        Me.GuideBox.BackColor = System.Drawing.SystemColors.ButtonShadow
        Me.GuideBox.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.GuideBox.Location = New System.Drawing.Point(277, 281)
        Me.GuideBox.Name = "GuideBox"
        Me.GuideBox.ReadOnly = True
        Me.GuideBox.Size = New System.Drawing.Size(361, 13)
        Me.GuideBox.TabIndex = 4
        Me.GuideBox.Text = "*Double click a cell to deselect it, or the row's header to deselect that row."
        '
        'BookingsViewForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ButtonShadow
        Me.ClientSize = New System.Drawing.Size(986, 450)
        Me.Controls.Add(Me.GuideBox)
        Me.Controls.Add(Me.RemoveButton)
        Me.Controls.Add(Me.ModifyButton)
        Me.Controls.Add(Me.BackButton)
        Me.Controls.Add(Me.BookingsView)
        Me.Name = "BookingsViewForm"
        Me.Text = "Bookings"
        CType(Me.BookingsView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents BookingsView As DataGridView
    Friend WithEvents CustomerName As DataGridViewTextBoxColumn
    Friend WithEvents CustomerEmailAddress As DataGridViewTextBoxColumn
    Friend WithEvents CustomerNumber As DataGridViewTextBoxColumn
    Friend WithEvents Location As DataGridViewTextBoxColumn
    Friend WithEvents EventDate As DataGridViewTextBoxColumn
    Friend WithEvents StartTime As DataGridViewTextBoxColumn
    Friend WithEvents EndTime As DataGridViewTextBoxColumn
    Friend WithEvents Reception As DataGridViewTextBoxColumn
    Friend WithEvents ExtraInfo As DataGridViewTextBoxColumn
    Friend WithEvents Paid As DataGridViewTextBoxColumn
    Friend WithEvents BackButton As Button
    Friend WithEvents ModifyButton As Button
    Friend WithEvents RemoveButton As Button
    Friend WithEvents GuideBox As TextBox
End Class
