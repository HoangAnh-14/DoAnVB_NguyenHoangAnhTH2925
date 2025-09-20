<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class F_HoaDon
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
        Me.dgvCTHoaDon = New System.Windows.Forms.DataGridView()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.TxtSoHieuHD = New System.Windows.Forms.TextBox()
        Me.TxtMaKH = New System.Windows.Forms.TextBox()
        Me.txtMaMH = New System.Windows.Forms.TextBox()
        Me.txtSoLuong = New System.Windows.Forms.TextBox()
        Me.txtThanhTien = New System.Windows.Forms.TextBox()
        Me.dtpNgayBan = New System.Windows.Forms.DateTimePicker()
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
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtDonGia = New System.Windows.Forms.TextBox()
        CType(Me.dgvCTHoaDon, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvCTHoaDon
        '
        Me.dgvCTHoaDon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvCTHoaDon.Location = New System.Drawing.Point(0, 0)
        Me.dgvCTHoaDon.Name = "dgvCTHoaDon"
        Me.dgvCTHoaDon.RowHeadersWidth = 62
        Me.dgvCTHoaDon.RowTemplate.Height = 28
        Me.dgvCTHoaDon.Size = New System.Drawing.Size(1079, 271)
        Me.dgvCTHoaDon.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(8, 274)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(129, 20)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Số hiệu hóa đơn:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(10, 315)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(80, 20)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Ngày bán:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(10, 350)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(127, 20)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "Mã Khách Hàng:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(10, 385)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(109, 20)
        Me.Label4.TabIndex = 4
        Me.Label4.Text = "Mã sản phẩm:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(10, 417)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(76, 20)
        Me.Label5.TabIndex = 5
        Me.Label5.Text = "Số lượng:"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(674, 293)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(108, 20)
        Me.Label6.TabIndex = 6
        Me.Label6.Text = "THÀNH TIỀN:"
        '
        'TxtSoHieuHD
        '
        Me.TxtSoHieuHD.Location = New System.Drawing.Point(143, 274)
        Me.TxtSoHieuHD.Name = "TxtSoHieuHD"
        Me.TxtSoHieuHD.Size = New System.Drawing.Size(175, 26)
        Me.TxtSoHieuHD.TabIndex = 7
        '
        'TxtMaKH
        '
        Me.TxtMaKH.Location = New System.Drawing.Point(145, 347)
        Me.TxtMaKH.Name = "TxtMaKH"
        Me.TxtMaKH.Size = New System.Drawing.Size(175, 26)
        Me.TxtMaKH.TabIndex = 8
        '
        'txtMaMH
        '
        Me.txtMaMH.Location = New System.Drawing.Point(145, 382)
        Me.txtMaMH.Name = "txtMaMH"
        Me.txtMaMH.Size = New System.Drawing.Size(175, 26)
        Me.txtMaMH.TabIndex = 9
        '
        'txtSoLuong
        '
        Me.txtSoLuong.Location = New System.Drawing.Point(145, 414)
        Me.txtSoLuong.Name = "txtSoLuong"
        Me.txtSoLuong.Size = New System.Drawing.Size(175, 26)
        Me.txtSoLuong.TabIndex = 10
        '
        'txtThanhTien
        '
        Me.txtThanhTien.Location = New System.Drawing.Point(788, 290)
        Me.txtThanhTien.Name = "txtThanhTien"
        Me.txtThanhTien.Size = New System.Drawing.Size(175, 26)
        Me.txtThanhTien.TabIndex = 11
        '
        'dtpNgayBan
        '
        Me.dtpNgayBan.CustomFormat = "dd/MM/yyyy"
        Me.dtpNgayBan.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpNgayBan.Location = New System.Drawing.Point(143, 310)
        Me.dtpNgayBan.Name = "dtpNgayBan"
        Me.dtpNgayBan.Size = New System.Drawing.Size(213, 26)
        Me.dtpNgayBan.TabIndex = 12
        '
        'BtThem
        '
        Me.BtThem.Location = New System.Drawing.Point(415, 455)
        Me.BtThem.Name = "BtThem"
        Me.BtThem.Size = New System.Drawing.Size(100, 41)
        Me.BtThem.TabIndex = 13
        Me.BtThem.Text = "Thêm"
        Me.BtThem.UseVisualStyleBackColor = True
        '
        'BtXoa
        '
        Me.BtXoa.Location = New System.Drawing.Point(521, 455)
        Me.BtXoa.Name = "BtXoa"
        Me.BtXoa.Size = New System.Drawing.Size(100, 41)
        Me.BtXoa.TabIndex = 14
        Me.BtXoa.Text = "Xóa"
        Me.BtXoa.UseVisualStyleBackColor = True
        '
        'BtSua
        '
        Me.BtSua.Location = New System.Drawing.Point(627, 455)
        Me.BtSua.Name = "BtSua"
        Me.BtSua.Size = New System.Drawing.Size(100, 41)
        Me.BtSua.TabIndex = 15
        Me.BtSua.Text = "Sửa"
        Me.BtSua.UseVisualStyleBackColor = True
        '
        'BtLuu
        '
        Me.BtLuu.Location = New System.Drawing.Point(733, 455)
        Me.BtLuu.Name = "BtLuu"
        Me.BtLuu.Size = New System.Drawing.Size(100, 41)
        Me.BtLuu.TabIndex = 16
        Me.BtLuu.Text = "Lưu"
        Me.BtLuu.UseVisualStyleBackColor = True
        '
        'BtTim
        '
        Me.BtTim.Location = New System.Drawing.Point(839, 453)
        Me.BtTim.Name = "BtTim"
        Me.BtTim.Size = New System.Drawing.Size(100, 41)
        Me.BtTim.TabIndex = 17
        Me.BtTim.Text = "Tìm Kiếm"
        Me.BtTim.UseVisualStyleBackColor = True
        '
        'BtMenu
        '
        Me.BtMenu.Location = New System.Drawing.Point(945, 453)
        Me.BtMenu.Name = "BtMenu"
        Me.BtMenu.Size = New System.Drawing.Size(100, 41)
        Me.BtMenu.TabIndex = 18
        Me.BtMenu.Text = "Quay về"
        Me.BtMenu.UseVisualStyleBackColor = True
        '
        'BtDau
        '
        Me.BtDau.Location = New System.Drawing.Point(521, 408)
        Me.BtDau.Name = "BtDau"
        Me.BtDau.Size = New System.Drawing.Size(100, 41)
        Me.BtDau.TabIndex = 19
        Me.BtDau.Text = "<<"
        Me.BtDau.UseVisualStyleBackColor = True
        '
        'BtTruoc
        '
        Me.BtTruoc.Location = New System.Drawing.Point(627, 408)
        Me.BtTruoc.Name = "BtTruoc"
        Me.BtTruoc.Size = New System.Drawing.Size(100, 41)
        Me.BtTruoc.TabIndex = 20
        Me.BtTruoc.Text = "<"
        Me.BtTruoc.UseVisualStyleBackColor = True
        '
        'BtSau
        '
        Me.BtSau.Location = New System.Drawing.Point(733, 407)
        Me.BtSau.Name = "BtSau"
        Me.BtSau.Size = New System.Drawing.Size(100, 41)
        Me.BtSau.TabIndex = 21
        Me.BtSau.Text = ">"
        Me.BtSau.UseVisualStyleBackColor = True
        '
        'BtCuoi
        '
        Me.BtCuoi.Location = New System.Drawing.Point(839, 407)
        Me.BtCuoi.Name = "BtCuoi"
        Me.BtCuoi.Size = New System.Drawing.Size(100, 41)
        Me.BtCuoi.TabIndex = 22
        Me.BtCuoi.Text = ">>"
        Me.BtCuoi.UseVisualStyleBackColor = True
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(8, 453)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(68, 20)
        Me.Label7.TabIndex = 23
        Me.Label7.Text = "Đơn giá:"
        '
        'txtDonGia
        '
        Me.txtDonGia.Location = New System.Drawing.Point(145, 450)
        Me.txtDonGia.Name = "txtDonGia"
        Me.txtDonGia.Size = New System.Drawing.Size(175, 26)
        Me.txtDonGia.TabIndex = 24
        '
        'F_HoaDon
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1080, 508)
        Me.Controls.Add(Me.txtDonGia)
        Me.Controls.Add(Me.Label7)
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
        Me.Controls.Add(Me.dtpNgayBan)
        Me.Controls.Add(Me.txtThanhTien)
        Me.Controls.Add(Me.txtSoLuong)
        Me.Controls.Add(Me.txtMaMH)
        Me.Controls.Add(Me.TxtMaKH)
        Me.Controls.Add(Me.TxtSoHieuHD)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.dgvCTHoaDon)
        Me.Name = "F_HoaDon"
        Me.Text = "Hóa Đơn"
        CType(Me.dgvCTHoaDon, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvCTHoaDon As DataGridView
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents TxtSoHieuHD As TextBox
    Friend WithEvents TxtMaKH As TextBox
    Friend WithEvents txtMaMH As TextBox
    Friend WithEvents txtSoLuong As TextBox
    Friend WithEvents txtThanhTien As TextBox
    Friend WithEvents dtpNgayBan As DateTimePicker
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
    Friend WithEvents Label7 As Label
    Friend WithEvents txtDonGia As TextBox
End Class
