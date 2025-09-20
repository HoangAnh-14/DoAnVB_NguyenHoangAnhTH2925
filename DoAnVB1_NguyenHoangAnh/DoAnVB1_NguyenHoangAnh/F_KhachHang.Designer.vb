<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class F_KhachHang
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
        Me.Data_DS = New System.Windows.Forms.DataGridView()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.TxtMaKH = New System.Windows.Forms.TextBox()
        Me.TxtHT = New System.Windows.Forms.TextBox()
        Me.TxtDC = New System.Windows.Forms.TextBox()
        Me.TxtDT = New System.Windows.Forms.TextBox()
        Me.BtThem = New System.Windows.Forms.Button()
        Me.BtXoa = New System.Windows.Forms.Button()
        Me.BtSua = New System.Windows.Forms.Button()
        Me.BtLuu = New System.Windows.Forms.Button()
        Me.BtTim = New System.Windows.Forms.Button()
        Me.BtMenu = New System.Windows.Forms.Button()
        Me.BtDau = New System.Windows.Forms.Button()
        Me.BtTruoc = New System.Windows.Forms.Button()
        Me.BtSau = New System.Windows.Forms.Button()
        Me.BtCuoi = New System.Windows.Forms.Button()
        CType(Me.Data_DS, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Data_DS
        '
        Me.Data_DS.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.Data_DS.Location = New System.Drawing.Point(0, 0)
        Me.Data_DS.Name = "Data_DS"
        Me.Data_DS.RowHeadersWidth = 62
        Me.Data_DS.RowTemplate.Height = 28
        Me.Data_DS.Size = New System.Drawing.Size(1074, 320)
        Me.Data_DS.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(11, 334)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(127, 20)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Mã Khách Hàng:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(11, 375)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(132, 20)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Tên Khách Hàng:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(11, 410)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(61, 20)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "Địa chỉ:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(11, 445)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(113, 20)
        Me.Label4.TabIndex = 4
        Me.Label4.Text = "Số Điện Thoại:"
        '
        'TxtMaKH
        '
        Me.TxtMaKH.Location = New System.Drawing.Point(144, 331)
        Me.TxtMaKH.Name = "TxtMaKH"
        Me.TxtMaKH.Size = New System.Drawing.Size(224, 26)
        Me.TxtMaKH.TabIndex = 5
        '
        'TxtHT
        '
        Me.TxtHT.Location = New System.Drawing.Point(144, 372)
        Me.TxtHT.Name = "TxtHT"
        Me.TxtHT.Size = New System.Drawing.Size(224, 26)
        Me.TxtHT.TabIndex = 6
        '
        'TxtDC
        '
        Me.TxtDC.Location = New System.Drawing.Point(144, 407)
        Me.TxtDC.Name = "TxtDC"
        Me.TxtDC.Size = New System.Drawing.Size(224, 26)
        Me.TxtDC.TabIndex = 7
        '
        'TxtDT
        '
        Me.TxtDT.Location = New System.Drawing.Point(144, 442)
        Me.TxtDT.Name = "TxtDT"
        Me.TxtDT.Size = New System.Drawing.Size(224, 26)
        Me.TxtDT.TabIndex = 8
        '
        'BtThem
        '
        Me.BtThem.Location = New System.Drawing.Point(420, 467)
        Me.BtThem.Name = "BtThem"
        Me.BtThem.Size = New System.Drawing.Size(96, 38)
        Me.BtThem.TabIndex = 9
        Me.BtThem.Text = "Thêm"
        Me.BtThem.UseVisualStyleBackColor = True
        '
        'BtXoa
        '
        Me.BtXoa.Location = New System.Drawing.Point(522, 467)
        Me.BtXoa.Name = "BtXoa"
        Me.BtXoa.Size = New System.Drawing.Size(96, 38)
        Me.BtXoa.TabIndex = 10
        Me.BtXoa.Text = "Xóa"
        Me.BtXoa.UseVisualStyleBackColor = True
        '
        'BtSua
        '
        Me.BtSua.Location = New System.Drawing.Point(624, 467)
        Me.BtSua.Name = "BtSua"
        Me.BtSua.Size = New System.Drawing.Size(96, 38)
        Me.BtSua.TabIndex = 11
        Me.BtSua.Text = "Sửa"
        Me.BtSua.UseVisualStyleBackColor = True
        '
        'BtLuu
        '
        Me.BtLuu.Location = New System.Drawing.Point(726, 467)
        Me.BtLuu.Name = "BtLuu"
        Me.BtLuu.Size = New System.Drawing.Size(96, 38)
        Me.BtLuu.TabIndex = 12
        Me.BtLuu.Text = "Lưu"
        Me.BtLuu.UseVisualStyleBackColor = True
        '
        'BtTim
        '
        Me.BtTim.Location = New System.Drawing.Point(828, 467)
        Me.BtTim.Name = "BtTim"
        Me.BtTim.Size = New System.Drawing.Size(96, 38)
        Me.BtTim.TabIndex = 13
        Me.BtTim.Text = "Tìm Kiếm"
        Me.BtTim.UseVisualStyleBackColor = True
        '
        'BtMenu
        '
        Me.BtMenu.Location = New System.Drawing.Point(930, 467)
        Me.BtMenu.Name = "BtMenu"
        Me.BtMenu.Size = New System.Drawing.Size(96, 38)
        Me.BtMenu.TabIndex = 14
        Me.BtMenu.Text = "Quay Về"
        Me.BtMenu.UseVisualStyleBackColor = True
        '
        'BtDau
        '
        Me.BtDau.Location = New System.Drawing.Point(522, 423)
        Me.BtDau.Name = "BtDau"
        Me.BtDau.Size = New System.Drawing.Size(96, 38)
        Me.BtDau.TabIndex = 15
        Me.BtDau.Text = "<<"
        Me.BtDau.UseVisualStyleBackColor = True
        '
        'BtTruoc
        '
        Me.BtTruoc.Location = New System.Drawing.Point(624, 423)
        Me.BtTruoc.Name = "BtTruoc"
        Me.BtTruoc.Size = New System.Drawing.Size(96, 38)
        Me.BtTruoc.TabIndex = 16
        Me.BtTruoc.Text = "<"
        Me.BtTruoc.UseVisualStyleBackColor = True
        '
        'BtSau
        '
        Me.BtSau.Location = New System.Drawing.Point(726, 423)
        Me.BtSau.Name = "BtSau"
        Me.BtSau.Size = New System.Drawing.Size(96, 38)
        Me.BtSau.TabIndex = 17
        Me.BtSau.Text = ">"
        Me.BtSau.UseVisualStyleBackColor = True
        '
        'BtCuoi
        '
        Me.BtCuoi.Location = New System.Drawing.Point(828, 423)
        Me.BtCuoi.Name = "BtCuoi"
        Me.BtCuoi.Size = New System.Drawing.Size(96, 38)
        Me.BtCuoi.TabIndex = 18
        Me.BtCuoi.Text = ">>"
        Me.BtCuoi.UseVisualStyleBackColor = True
        '
        'F_KhachHang
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1075, 517)
        Me.Controls.Add(Me.BtCuoi)
        Me.Controls.Add(Me.BtSau)
        Me.Controls.Add(Me.BtTruoc)
        Me.Controls.Add(Me.BtDau)
        Me.Controls.Add(Me.BtMenu)
        Me.Controls.Add(Me.BtTim)
        Me.Controls.Add(Me.BtLuu)
        Me.Controls.Add(Me.BtSua)
        Me.Controls.Add(Me.BtXoa)
        Me.Controls.Add(Me.BtThem)
        Me.Controls.Add(Me.TxtDT)
        Me.Controls.Add(Me.TxtDC)
        Me.Controls.Add(Me.TxtHT)
        Me.Controls.Add(Me.TxtMaKH)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Data_DS)
        Me.Name = "F_KhachHang"
        Me.Text = "Khách Hàng"
        CType(Me.Data_DS, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Data_DS As DataGridView
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents TxtMaKH As TextBox
    Friend WithEvents TxtHT As TextBox
    Friend WithEvents TxtDC As TextBox
    Friend WithEvents TxtDT As TextBox
    Friend WithEvents BtThem As Button
    Friend WithEvents BtXoa As Button
    Friend WithEvents BtSua As Button
    Friend WithEvents BtLuu As Button
    Friend WithEvents BtTim As Button
    Friend WithEvents BtMenu As Button
    Friend WithEvents BtDau As Button
    Friend WithEvents BtTruoc As Button
    Friend WithEvents BtSau As Button
    Friend WithEvents BtCuoi As Button
End Class
