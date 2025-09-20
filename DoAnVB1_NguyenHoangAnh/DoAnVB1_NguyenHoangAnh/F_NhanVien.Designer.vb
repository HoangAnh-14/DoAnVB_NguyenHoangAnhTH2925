<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class F_NhanVien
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
        Me.DataNV = New System.Windows.Forms.DataGridView()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.CbCV = New System.Windows.Forms.ComboBox()
        Me.TxtMaNV = New System.Windows.Forms.TextBox()
        Me.TxtTenNV = New System.Windows.Forms.TextBox()
        Me.DateNVL = New System.Windows.Forms.DateTimePicker()
        Me.BtThem = New System.Windows.Forms.Button()
        Me.BtXoa = New System.Windows.Forms.Button()
        Me.BtSua = New System.Windows.Forms.Button()
        Me.BtLuu = New System.Windows.Forms.Button()
        Me.BtTim = New System.Windows.Forms.Button()
        Me.BtMenu = New System.Windows.Forms.Button()
        Me.BtTruoc = New System.Windows.Forms.Button()
        Me.BtDau = New System.Windows.Forms.Button()
        Me.BtSau = New System.Windows.Forms.Button()
        Me.BtCuoi = New System.Windows.Forms.Button()
        CType(Me.DataNV, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DataNV
        '
        Me.DataNV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataNV.Location = New System.Drawing.Point(0, 0)
        Me.DataNV.Name = "DataNV"
        Me.DataNV.RowHeadersWidth = 62
        Me.DataNV.RowTemplate.Height = 28
        Me.DataNV.Size = New System.Drawing.Size(676, 289)
        Me.DataNV.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 292)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(113, 20)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Mã Nhân Viên:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(12, 323)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(118, 20)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Tên Nhân Viên:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(12, 356)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(117, 20)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "Ngày Vào Làm:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(12, 386)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(74, 20)
        Me.Label4.TabIndex = 4
        Me.Label4.Text = "Chức Vụ:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(682, 9)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(58, 20)
        Me.Label5.TabIndex = 5
        Me.Label5.Text = "Lương:"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(826, 9)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(57, 20)
        Me.Label6.TabIndex = 6
        Me.Label6.Text = "Label6"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(996, 9)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(43, 20)
        Me.Label7.TabIndex = 7
        Me.Label7.Text = "VND"
        '
        'CbCV
        '
        Me.CbCV.FormattingEnabled = True
        Me.CbCV.Location = New System.Drawing.Point(124, 383)
        Me.CbCV.Name = "CbCV"
        Me.CbCV.Size = New System.Drawing.Size(206, 28)
        Me.CbCV.TabIndex = 8
        '
        'TxtMaNV
        '
        Me.TxtMaNV.Location = New System.Drawing.Point(124, 289)
        Me.TxtMaNV.Name = "TxtMaNV"
        Me.TxtMaNV.Size = New System.Drawing.Size(206, 26)
        Me.TxtMaNV.TabIndex = 9
        '
        'TxtTenNV
        '
        Me.TxtTenNV.Location = New System.Drawing.Point(124, 321)
        Me.TxtTenNV.Name = "TxtTenNV"
        Me.TxtTenNV.Size = New System.Drawing.Size(206, 26)
        Me.TxtTenNV.TabIndex = 10
        '
        'DateNVL
        '
        Me.DateNVL.CustomFormat = "dd/MM/yyyy"
        Me.DateNVL.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.DateNVL.Location = New System.Drawing.Point(124, 351)
        Me.DateNVL.Name = "DateNVL"
        Me.DateNVL.Size = New System.Drawing.Size(311, 26)
        Me.DateNVL.TabIndex = 11
        '
        'BtThem
        '
        Me.BtThem.Location = New System.Drawing.Point(501, 411)
        Me.BtThem.Name = "BtThem"
        Me.BtThem.Size = New System.Drawing.Size(87, 39)
        Me.BtThem.TabIndex = 12
        Me.BtThem.Text = "Thêm"
        Me.BtThem.UseVisualStyleBackColor = True
        '
        'BtXoa
        '
        Me.BtXoa.Location = New System.Drawing.Point(594, 411)
        Me.BtXoa.Name = "BtXoa"
        Me.BtXoa.Size = New System.Drawing.Size(87, 39)
        Me.BtXoa.TabIndex = 13
        Me.BtXoa.Text = "Xóa"
        Me.BtXoa.UseVisualStyleBackColor = True
        '
        'BtSua
        '
        Me.BtSua.Location = New System.Drawing.Point(687, 411)
        Me.BtSua.Name = "BtSua"
        Me.BtSua.Size = New System.Drawing.Size(87, 39)
        Me.BtSua.TabIndex = 14
        Me.BtSua.Text = "Sửa"
        Me.BtSua.UseVisualStyleBackColor = True
        '
        'BtLuu
        '
        Me.BtLuu.Location = New System.Drawing.Point(780, 411)
        Me.BtLuu.Name = "BtLuu"
        Me.BtLuu.Size = New System.Drawing.Size(87, 39)
        Me.BtLuu.TabIndex = 15
        Me.BtLuu.Text = "Lưu"
        Me.BtLuu.UseVisualStyleBackColor = True
        '
        'BtTim
        '
        Me.BtTim.Location = New System.Drawing.Point(873, 411)
        Me.BtTim.Name = "BtTim"
        Me.BtTim.Size = New System.Drawing.Size(87, 39)
        Me.BtTim.TabIndex = 16
        Me.BtTim.Text = "Tìm Kiếm"
        Me.BtTim.UseVisualStyleBackColor = True
        '
        'BtMenu
        '
        Me.BtMenu.Location = New System.Drawing.Point(966, 411)
        Me.BtMenu.Name = "BtMenu"
        Me.BtMenu.Size = New System.Drawing.Size(87, 39)
        Me.BtMenu.TabIndex = 17
        Me.BtMenu.Text = "Quay Về"
        Me.BtMenu.UseVisualStyleBackColor = True
        '
        'BtTruoc
        '
        Me.BtTruoc.Location = New System.Drawing.Point(780, 367)
        Me.BtTruoc.Name = "BtTruoc"
        Me.BtTruoc.Size = New System.Drawing.Size(87, 39)
        Me.BtTruoc.TabIndex = 18
        Me.BtTruoc.Text = "<"
        Me.BtTruoc.UseVisualStyleBackColor = True
        '
        'BtDau
        '
        Me.BtDau.Location = New System.Drawing.Point(686, 367)
        Me.BtDau.Name = "BtDau"
        Me.BtDau.Size = New System.Drawing.Size(87, 39)
        Me.BtDau.TabIndex = 19
        Me.BtDau.Text = "<<"
        Me.BtDau.UseVisualStyleBackColor = True
        '
        'BtSau
        '
        Me.BtSau.Location = New System.Drawing.Point(873, 367)
        Me.BtSau.Name = "BtSau"
        Me.BtSau.Size = New System.Drawing.Size(87, 39)
        Me.BtSau.TabIndex = 20
        Me.BtSau.Text = ">"
        Me.BtSau.UseVisualStyleBackColor = True
        '
        'BtCuoi
        '
        Me.BtCuoi.Location = New System.Drawing.Point(966, 367)
        Me.BtCuoi.Name = "BtCuoi"
        Me.BtCuoi.Size = New System.Drawing.Size(87, 39)
        Me.BtCuoi.TabIndex = 21
        Me.BtCuoi.Text = ">>"
        Me.BtCuoi.UseVisualStyleBackColor = True
        '
        'F_NhanVien
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1065, 462)
        Me.Controls.Add(Me.BtCuoi)
        Me.Controls.Add(Me.BtSau)
        Me.Controls.Add(Me.BtDau)
        Me.Controls.Add(Me.BtTruoc)
        Me.Controls.Add(Me.BtMenu)
        Me.Controls.Add(Me.BtTim)
        Me.Controls.Add(Me.BtLuu)
        Me.Controls.Add(Me.BtSua)
        Me.Controls.Add(Me.BtXoa)
        Me.Controls.Add(Me.BtThem)
        Me.Controls.Add(Me.DateNVL)
        Me.Controls.Add(Me.TxtTenNV)
        Me.Controls.Add(Me.TxtMaNV)
        Me.Controls.Add(Me.CbCV)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.DataNV)
        Me.Name = "F_NhanVien"
        Me.Text = "Nhân Viên"
        CType(Me.DataNV, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DataNV As DataGridView
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents CbCV As ComboBox
    Friend WithEvents TxtMaNV As TextBox
    Friend WithEvents TxtTenNV As TextBox
    Friend WithEvents DateNVL As DateTimePicker
    Friend WithEvents BtThem As Button
    Friend WithEvents BtXoa As Button
    Friend WithEvents BtSua As Button
    Friend WithEvents BtLuu As Button
    Friend WithEvents BtTim As Button
    Friend WithEvents BtMenu As Button
    Friend WithEvents BtTruoc As Button
    Friend WithEvents BtDau As Button
    Friend WithEvents BtSau As Button
    Friend WithEvents BtCuoi As Button
End Class
