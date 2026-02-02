<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ReviewViewerForm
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
        Me.ReviewView = New System.Windows.Forms.FlowLayoutPanel()
        Me.BackButton = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'ReviewView
        '
        Me.ReviewView.AutoScroll = True
        Me.ReviewView.BackColor = System.Drawing.SystemColors.ButtonShadow
        Me.ReviewView.Dock = System.Windows.Forms.DockStyle.Top
        Me.ReviewView.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
        Me.ReviewView.Location = New System.Drawing.Point(0, 0)
        Me.ReviewView.Name = "ReviewView"
        Me.ReviewView.Size = New System.Drawing.Size(800, 305)
        Me.ReviewView.TabIndex = 0
        Me.ReviewView.WrapContents = False
        '
        'BackButton
        '
        Me.BackButton.BackColor = System.Drawing.Color.Teal
        Me.BackButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BackButton.Location = New System.Drawing.Point(17, 389)
        Me.BackButton.Name = "BackButton"
        Me.BackButton.Size = New System.Drawing.Size(100, 49)
        Me.BackButton.TabIndex = 1
        Me.BackButton.Text = "Back"
        Me.BackButton.UseVisualStyleBackColor = False
        '
        'ReviewViewerForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ButtonShadow
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.BackButton)
        Me.Controls.Add(Me.ReviewView)
        Me.Name = "ReviewViewerForm"
        Me.Text = "Reviews"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents ReviewView As FlowLayoutPanel
    Friend WithEvents BackButton As Button
End Class
