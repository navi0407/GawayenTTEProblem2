<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.txtTrackTitle = New System.Windows.Forms.TextBox()
        Me.txtArtist = New System.Windows.Forms.TextBox()
        Me.cmbGenre = New System.Windows.Forms.ComboBox()
        Me.txtDuration = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.btnAddTrack = New System.Windows.Forms.Button()
        Me.btnUpdateTrack = New System.Windows.Forms.Button()
        Me.btnDeleteTrack = New System.Windows.Forms.Button()
        Me.btnLoadTrack = New System.Windows.Forms.Button()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.txtHiddenID = New System.Windows.Forms.TextBox()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtTrackTitle
        '
        Me.txtTrackTitle.Location = New System.Drawing.Point(246, 89)
        Me.txtTrackTitle.Margin = New System.Windows.Forms.Padding(4)
        Me.txtTrackTitle.Name = "txtTrackTitle"
        Me.txtTrackTitle.Size = New System.Drawing.Size(310, 22)
        Me.txtTrackTitle.TabIndex = 0
        '
        'txtArtist
        '
        Me.txtArtist.Location = New System.Drawing.Point(246, 138)
        Me.txtArtist.Margin = New System.Windows.Forms.Padding(4)
        Me.txtArtist.Name = "txtArtist"
        Me.txtArtist.Size = New System.Drawing.Size(310, 22)
        Me.txtArtist.TabIndex = 1
        '
        'cmbGenre
        '
        Me.cmbGenre.FormattingEnabled = True
        Me.cmbGenre.Location = New System.Drawing.Point(246, 195)
        Me.cmbGenre.Margin = New System.Windows.Forms.Padding(4)
        Me.cmbGenre.Name = "cmbGenre"
        Me.cmbGenre.Size = New System.Drawing.Size(310, 24)
        Me.cmbGenre.TabIndex = 2
        '
        'txtDuration
        '
        Me.txtDuration.Location = New System.Drawing.Point(246, 252)
        Me.txtDuration.Margin = New System.Windows.Forms.Padding(4)
        Me.txtDuration.Name = "txtDuration"
        Me.txtDuration.Size = New System.Drawing.Size(310, 22)
        Me.txtDuration.TabIndex = 3
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Maroon
        Me.Label1.Location = New System.Drawing.Point(158, 89)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(82, 16)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "Track Title"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Maroon
        Me.Label2.Location = New System.Drawing.Point(200, 138)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(42, 16)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "Artist"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Maroon
        Me.Label3.Location = New System.Drawing.Point(190, 198)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(49, 16)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "Genre"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.Maroon
        Me.Label4.Location = New System.Drawing.Point(174, 255)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(65, 16)
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "Duration"
        '
        'btnAddTrack
        '
        Me.btnAddTrack.ForeColor = System.Drawing.Color.Maroon
        Me.btnAddTrack.Location = New System.Drawing.Point(178, 315)
        Me.btnAddTrack.Margin = New System.Windows.Forms.Padding(4)
        Me.btnAddTrack.Name = "btnAddTrack"
        Me.btnAddTrack.Size = New System.Drawing.Size(152, 28)
        Me.btnAddTrack.TabIndex = 8
        Me.btnAddTrack.Text = "Add Track"
        Me.btnAddTrack.UseVisualStyleBackColor = True
        '
        'btnUpdateTrack
        '
        Me.btnUpdateTrack.ForeColor = System.Drawing.Color.Maroon
        Me.btnUpdateTrack.Location = New System.Drawing.Point(178, 367)
        Me.btnUpdateTrack.Margin = New System.Windows.Forms.Padding(4)
        Me.btnUpdateTrack.Name = "btnUpdateTrack"
        Me.btnUpdateTrack.Size = New System.Drawing.Size(152, 28)
        Me.btnUpdateTrack.TabIndex = 9
        Me.btnUpdateTrack.Text = "Update Track"
        Me.btnUpdateTrack.UseVisualStyleBackColor = True
        '
        'btnDeleteTrack
        '
        Me.btnDeleteTrack.ForeColor = System.Drawing.Color.Maroon
        Me.btnDeleteTrack.Location = New System.Drawing.Point(406, 315)
        Me.btnDeleteTrack.Margin = New System.Windows.Forms.Padding(4)
        Me.btnDeleteTrack.Name = "btnDeleteTrack"
        Me.btnDeleteTrack.Size = New System.Drawing.Size(152, 28)
        Me.btnDeleteTrack.TabIndex = 10
        Me.btnDeleteTrack.Text = "Delete Track"
        Me.btnDeleteTrack.UseVisualStyleBackColor = True
        '
        'btnLoadTrack
        '
        Me.btnLoadTrack.ForeColor = System.Drawing.Color.Maroon
        Me.btnLoadTrack.Location = New System.Drawing.Point(406, 367)
        Me.btnLoadTrack.Margin = New System.Windows.Forms.Padding(4)
        Me.btnLoadTrack.Name = "btnLoadTrack"
        Me.btnLoadTrack.Size = New System.Drawing.Size(152, 28)
        Me.btnLoadTrack.TabIndex = 11
        Me.btnLoadTrack.Text = "Load Track"
        Me.btnLoadTrack.UseVisualStyleBackColor = True
        '
        'DataGridView1
        '
        Me.DataGridView1.BackgroundColor = System.Drawing.SystemColors.ControlLight
        Me.DataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Location = New System.Drawing.Point(605, 59)
        Me.DataGridView1.Margin = New System.Windows.Forms.Padding(4)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(444, 410)
        Me.DataGridView1.TabIndex = 12
        '
        'txtHiddenID
        '
        Me.txtHiddenID.Location = New System.Drawing.Point(246, 49)
        Me.txtHiddenID.Margin = New System.Windows.Forms.Padding(4)
        Me.txtHiddenID.Name = "txtHiddenID"
        Me.txtHiddenID.Size = New System.Drawing.Size(310, 22)
        Me.txtHiddenID.TabIndex = 13
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ControlDark
        Me.ClientSize = New System.Drawing.Size(1112, 562)
        Me.Controls.Add(Me.txtHiddenID)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.btnLoadTrack)
        Me.Controls.Add(Me.btnDeleteTrack)
        Me.Controls.Add(Me.btnUpdateTrack)
        Me.Controls.Add(Me.btnAddTrack)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtDuration)
        Me.Controls.Add(Me.cmbGenre)
        Me.Controls.Add(Me.txtArtist)
        Me.Controls.Add(Me.txtTrackTitle)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Form1"
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtTrackTitle As TextBox
    Friend WithEvents txtArtist As TextBox
    Friend WithEvents cmbGenre As ComboBox
    Friend WithEvents txtDuration As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents btnAddTrack As Button
    Friend WithEvents btnUpdateTrack As Button
    Friend WithEvents btnDeleteTrack As Button
    Friend WithEvents btnLoadTrack As Button
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents txtHiddenID As TextBox
End Class
