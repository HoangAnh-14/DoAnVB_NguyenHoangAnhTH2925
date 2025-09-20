<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class F_SanPham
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
        Me.DataMHSP = New System.Windows.Forms.DataGridView()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.TxtMaMH = New System.Windows.Forms.TextBox()
        Me.TxtTenMH = New System.Windows.Forms.TextBox()
        Me.TxtDonGia = New System.Windows.Forms.TextBox()
        Me.TxtSoLuong = New System.Windows.Forms.TextBox()
        Me.BtTruoc = New System.Windows.Forms.Button()
        Me.BtSau = New System.Windows.Forms.Button()
        Me.BtDau = New System.Windows.Forms.Button()
        Me.BtCuoi = New System.Windows.Forms.Button()
        Me.BtThem = New System.Windows.Forms.Button()
        Me.BtXoa = New System.Windows.Forms.Button()
        Me.BtSua = New System.Windows.Forms.Button()
        Me.BtLuu = New System.Windows.Forms.Button()
        Me.BtTimK = New System.Windows.Forms.Button()
        Me.BtMHC = New System.Windows.Forms.Button()
        CType(Me.DataMHSP, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DataMHSP
        '
        Me.DataMHSP.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataMHSP.Location = New System.Drawing.Point(0, 0)
        Me.DataMHSP.Name = "DataMHSP"
        Me.DataMHSP.RowHeadersWidth = 62
        Me.DataMHSP.RowTemplate.Height = 28
        Me.DataMHSP.Size = New System.Drawing.Size(803, 273)
        Me.DataMHSP.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 286)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(113, 20)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Mã Sản Phẩm:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(12, 321)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(118, 20)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Tên Sản Phẩm:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(12, 355)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(68, 20)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "Đơn giá:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(12, 386)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(82, 20)
        Me.Label4.TabIndex = 4
        Me.Label4.Text = "Số Lượng:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(23, 445)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(92, 20)
        Me.Label5.TabIndex = 5
        Me.Label5.Text = "Thành Tiền:"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.ForeColor = System.Drawing.Color.Red
        Me.Label6.Location = New System.Drawing.Point(149, 445)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(57, 20)
        Me.Label6.TabIndex = 6
        Me.Label6.Text = "Label6"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.ForeColor = System.Drawing.Color.Blue
        Me.Label7.Location = New System.Drawing.Point(279, 445)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(38, 20)
        Me.Label7.TabIndex = 7
        Me.Label7.Text = "Vnđ"
        '
        'TxtMaMH
        '
        Me.TxtMaMH.Location = New System.Drawing.Point(137, 282)
        Me.TxtMaMH.Name = "TxtMaMH"
        Me.TxtMaMH.Size = New System.Drawing.Size(201, 26)
        Me.TxtMaMH.TabIndex = 8
        '
        'TxtTenMH
        '
        Me.TxtTenMH.Location = New System.Drawing.Point(137, 318)
        Me.TxtTenMH.Name = "TxtTenMH"
        Me.TxtTenMH.Size = New System.Drawing.Size(201, 26)
        Me.TxtTenMH.TabIndex = 9
        '
        'TxtDonGia
        '
        Me.TxtDonGia.Location = New System.Drawing.Point(137, 352)
        Me.TxtDonGia.Name = "TxtDonGia"
        Me.TxtDonGia.Size = New System.Drawing.Size(201, 26)
        Me.TxtDonGia.TabIndex = 10
        '
        'TxtSoLuong
        '
        Me.TxtSoLuong.Location = New System.Drawing.Point(137, 383)
        Me.TxtSoLuong.Name = "TxtSoLuong"
        Me.TxtSoLuong.Size = New System.Drawing.Size(201, 26)
        Me.TxtSoLuong.TabIndex = 11
        '
        'BtTruoc
        '
        Me.BtTruoc.Location = New System.Drawing.Point(809, 36)
        Me.BtTruoc.Name = "BtTruoc"
        Me.BtTruoc.Size = New System.Drawing.Size(82, 38)
        Me.BtTruoc.TabIndex = 12
        Me.BtTruoc.Text = "<"
        Me.BtTruoc.UseVisualStyleBackColor = True
        '
        'BtSau
        '
        Me.BtSau.Location = New System.Drawing.Point(897, 36)
        Me.BtSau.Name = "BtSau"
        Me.BtSau.Size = New System.Drawing.Size(82, 38)
        Me.BtSau.TabIndex = 13
        Me.BtSau.Text = ">"
        Me.BtSau.UseVisualStyleBackColor = True
        '
        'BtDau
        '
        Me.BtDau.Location = New System.Drawing.Point(809, 80)
        Me.BtDau.Name = "BtDau"
        Me.BtDau.Size = New System.Drawing.Size(82, 38)
        Me.BtDau.TabIndex = 14
        Me.BtDau.Text = "<<"
        Me.BtDau.UseVisualStyleBackColor = True
        '
        'BtCuoi
        '
        Me.BtCuoi.Location = New System.Drawing.Point(897, 80)
        Me.BtCuoi.Name = "BtCuoi"
        Me.BtCuoi.Size = New System.Drawing.Size(82, 38)
        Me.BtCuoi.TabIndex = 15
        Me.BtCuoi.Text = ">>"
        Me.BtCuoi.UseVisualStyleBackColor = True
        '
        'BtThem
        '
        Me.BtThem.Location = New System.Drawing.Point(527, 458)
        Me.BtThem.Name = "BtThem"
        Me.BtThem.Size = New System.Drawing.Size(82, 38)
        Me.BtThem.TabIndex = 16
        Me.BtThem.Text = "Thêm"
        Me.BtThem.UseVisualStyleBackColor = True
        '
        'BtXoa
        '
        Me.BtXoa.ForeColor = System.Drawing.Color.Red
        Me.BtXoa.Location = New System.Drawing.Point(615, 458)
        Me.BtXoa.Name = "BtXoa"
        Me.BtXoa.Size = New System.Drawing.Size(82, 38)
        Me.BtXoa.TabIndex = 17
        Me.BtXoa.Text = "Xóa"
        Me.BtXoa.UseVisualStyleBackColor = True
        '
        'BtSua
        '
        Me.BtSua.Location = New System.Drawing.Point(703, 458)
        Me.BtSua.Name = "BtSua"
        Me.BtSua.Size = New System.Drawing.Size(82, 38)
        Me.BtSua.TabIndex = 18
        Me.BtSua.Text = "Sửa"
        Me.BtSua.UseVisualStyleBackColor = True
        '
        'BtLuu
        '
        Me.BtLuu.Location = New System.Drawing.Point(791, 458)
        Me.BtLuu.Name = "BtLuu"
        Me.BtLuu.Size = New System.Drawing.Size(82, 38)
        Me.BtLuu.TabIndex = 19
        Me.BtLuu.Text = "Lưu"
        Me.BtLuu.UseVisualStyleBackColor = True
        '
        'BtTimK
        '
        Me.BtTimK.Location = New System.Drawing.Point(879, 458)
        Me.BtTimK.Name = "BtTimK"
        Me.BtTimK.Size = New System.Drawing.Size(82, 38)
        Me.BtTimK.TabIndex = 20
        Me.BtTimK.Text = "Tìm Kiếm"
        Me.BtTimK.UseVisualStyleBackColor = True
        '
        'BtMHC
        '
        Me.BtMHC.Location = New System.Drawing.Point(967, 458)
        Me.BtMHC.Name = "BtMHC"
        Me.BtMHC.Size = New System.Drawing.Size(82, 38)
        Me.BtMHC.TabIndex = 21
        Me.BtMHC.Text = "Quay Về"
        Me.BtMHC.UseVisualStyleBackColor = True
        '
        'F_SanPham
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Lime
        Me.ClientSize = New System.Drawing.Size(1061, 508)
        Me.Controls.Add(Me.BtMHC)
        Me.Controls.Add(Me.BtTimK)
        Me.Controls.Add(Me.BtLuu)
        Me.Controls.Add(Me.BtSua)
        Me.Controls.Add(Me.BtXoa)
        Me.Controls.Add(Me.BtThem)
        Me.Controls.Add(Me.BtCuoi)
        Me.Controls.Add(Me.BtDau)
        Me.Controls.Add(Me.BtSau)
        Me.Controls.Add(Me.BtTruoc)
        Me.Controls.Add(Me.TxtSoLuong)
        Me.Controls.Add(Me.TxtDonGia)
        Me.Controls.Add(Me.TxtTenMH)
        Me.Controls.Add(Me.TxtMaMH)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.DataMHSP)
        Me.Name = "F_SanPham"
        Me.Text = "Sản Phẩm"
        CType(Me.DataMHSP, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DataMHSP As DataGridView
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents TxtMaMH As TextBox
    Friend WithEvents TxtTenMH As TextBox
    Friend WithEvents TxtDonGia As TextBox
    Friend WithEvents TxtSoLuong As TextBox
    Friend WithEvents BtTruoc As Button
    Friend WithEvents BtSau As Button
    Friend WithEvents BtDau As Button
    Friend WithEvents BtCuoi As Button
    Friend WithEvents BtThem As Button
    Friend WithEvents BtXoa As Button
    Friend WithEvents BtSua As Button
    Friend WithEvents BtLuu As Button
    Friend WithEvents BtTimK As Button
    Friend WithEvents BtMHC As Button
End Class
