<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form3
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form3))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtfirst2 = New System.Windows.Forms.TextBox()
        Me.txtsecond2 = New System.Windows.Forms.TextBox()
        Me.txtanswer2 = New System.Windows.Forms.TextBox()
        Me.btnsub1 = New System.Windows.Forms.Button()
        Me.btnclear2 = New System.Windows.Forms.Button()
        Me.btnback2 = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.PictureBox1)
        Me.GroupBox1.Location = New System.Drawing.Point(0, -31)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(826, 199)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "GroupBox1"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Elephant", 35.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(172, 73)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(451, 60)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "SUBTRACTION"
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(23, 41)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(143, 127)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 0
        Me.PictureBox1.TabStop = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.0!)
        Me.Label2.Location = New System.Drawing.Point(104, 200)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(231, 31)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "FIRST INTEGER:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.0!)
        Me.Label3.Location = New System.Drawing.Point(67, 251)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(268, 31)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "SECOND INTEGER:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.0!)
        Me.Label4.Location = New System.Drawing.Point(194, 307)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(141, 31)
        Me.Label4.TabIndex = 5
        Me.Label4.Text = "ANSWER:"
        '
        'txtfirst2
        '
        Me.txtfirst2.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.0!)
        Me.txtfirst2.Location = New System.Drawing.Point(341, 197)
        Me.txtfirst2.Name = "txtfirst2"
        Me.txtfirst2.Size = New System.Drawing.Size(255, 38)
        Me.txtfirst2.TabIndex = 6
        '
        'txtsecond2
        '
        Me.txtsecond2.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.0!)
        Me.txtsecond2.Location = New System.Drawing.Point(341, 248)
        Me.txtsecond2.Name = "txtsecond2"
        Me.txtsecond2.Size = New System.Drawing.Size(255, 38)
        Me.txtsecond2.TabIndex = 7
        '
        'txtanswer2
        '
        Me.txtanswer2.Enabled = False
        Me.txtanswer2.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.0!)
        Me.txtanswer2.Location = New System.Drawing.Point(341, 304)
        Me.txtanswer2.Name = "txtanswer2"
        Me.txtanswer2.Size = New System.Drawing.Size(255, 38)
        Me.txtanswer2.TabIndex = 8
        '
        'btnsub1
        '
        Me.btnsub1.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!)
        Me.btnsub1.Location = New System.Drawing.Point(341, 348)
        Me.btnsub1.Name = "btnsub1"
        Me.btnsub1.Size = New System.Drawing.Size(122, 48)
        Me.btnsub1.TabIndex = 9
        Me.btnsub1.Text = "-"
        Me.btnsub1.UseVisualStyleBackColor = True
        '
        'btnclear2
        '
        Me.btnclear2.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.0!)
        Me.btnclear2.Location = New System.Drawing.Point(474, 348)
        Me.btnclear2.Name = "btnclear2"
        Me.btnclear2.Size = New System.Drawing.Size(122, 48)
        Me.btnclear2.TabIndex = 10
        Me.btnclear2.Text = "CLEAR"
        Me.btnclear2.UseVisualStyleBackColor = True
        '
        'btnback2
        '
        Me.btnback2.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.0!)
        Me.btnback2.Location = New System.Drawing.Point(341, 402)
        Me.btnback2.Name = "btnback2"
        Me.btnback2.Size = New System.Drawing.Size(255, 48)
        Me.btnback2.TabIndex = 11
        Me.btnback2.Text = "BACK"
        Me.btnback2.UseVisualStyleBackColor = True
        '
        'Form3
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btnback2)
        Me.Controls.Add(Me.btnclear2)
        Me.Controls.Add(Me.btnsub1)
        Me.Controls.Add(Me.txtanswer2)
        Me.Controls.Add(Me.txtsecond2)
        Me.Controls.Add(Me.txtfirst2)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "Form3"
        Me.Text = "Form3"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtfirst2 As TextBox
    Friend WithEvents txtsecond2 As TextBox
    Friend WithEvents txtanswer2 As TextBox
    Friend WithEvents btnsub1 As Button
    Friend WithEvents btnclear2 As Button
    Friend WithEvents btnback2 As Button
End Class
