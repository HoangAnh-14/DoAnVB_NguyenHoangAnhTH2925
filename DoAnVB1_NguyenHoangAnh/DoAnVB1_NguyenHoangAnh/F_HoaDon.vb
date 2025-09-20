Imports System.Data.SqlClient

Public Class F_HoaDon
    Dim conn As New SqlConnection("Data Source=LAPTOP-P3V362DD\SQLEXPRESS;Initial Catalog=QuanLyBanHang_NguyenHoangAnh;Integrated Security=True")
    Dim da As SqlDataAdapter
    Dim ds As New DataSet
    Dim currentIndex As Integer = -1
    Dim viTriHienTai As Integer = 0
    Dim dtCTHoaDon As New DataTable()

    Private Sub F_HoaDon_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadChiTietHoaDon()
        With dtCTHoaDon
            .Columns.Add("SoHieuHD")
            .Columns.Add("NgayBan")
            .Columns.Add("MaMH")
            .Columns.Add("SoLuong", GetType(Integer))
            .Columns.Add("DonGia", GetType(Decimal))
            .Columns.Add("ThanhTien", GetType(Decimal))
        End With

        dgvCTHoaDon.DataSource = dtCTHoaDon

    End Sub

    Sub LoadChiTietHoaDon()
        conn.Open()
        Dim query As String = "SELECT * FROM tblChiTietHoaDon"
        da = New SqlDataAdapter(query, conn)
        ds = New DataSet()
        da.Fill(ds, "tblChiTietHoaDon")
        dgvCTHoaDon.DataSource = ds.Tables("tblChiTietHoaDon")
        conn.Close()
    End Sub
    Private Sub CapNhatDataGridView()
        If dgvCTHoaDon.Rows.Count > 0 AndAlso viTriHienTai >= 0 AndAlso viTriHienTai < dgvCTHoaDon.Rows.Count Then
            dgvCTHoaDon.Rows(viTriHienTai).Selected = True
            dgvCTHoaDon.CurrentCell = dgvCTHoaDon.Rows(viTriHienTai).Cells(0) ' Chuyển con trỏ đến cột đầu tiên của dòng mới
        End If
    End Sub
    Private Sub txtSoLuong_TextChanged(sender As Object, e As EventArgs) Handles txtSoLuong.TextChanged
        TinhThanhTien()
    End Sub

    Private Sub BtThem_Click(sender As Object, e As EventArgs) Handles BtThem.Click

        ' Kiểm tra dữ liệu bắt buộc
        If TxtSoHieuHD.Text = "" Or TxtMaKH.Text = "" Or txtMaMH.Text = "" Or txtSoLuong.Text = "" Then
            MessageBox.Show("Vui lòng nhập đầy đủ thông tin hóa đơn!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Tính thành tiền nếu chưa tính
        Dim soLuong As Integer
        Dim donGia As Decimal
        Dim thanhTien As Decimal

        Integer.TryParse(txtSoLuong.Text, soLuong)
        Decimal.TryParse(txtDonGia.Text, donGia)
        thanhTien = soLuong * donGia

        dtCTHoaDon.Rows.Add(TxtSoHieuHD.Text, dtpNgayBan.Value.ToShortDateString(),
                    txtMaMH.Text, soLuong, donGia, thanhTien)

        ' Dọn các ô nhập (nếu muốn tiếp tục nhập dòng mới)
        txtMaMH.Text = ""
        txtSoLuong.Text = ""
        txtDonGia.Text = ""
        txtThanhTien.Text = ""
        txtMaMH.Focus()
    End Sub

    Private Sub txtMaSP_TextChanged(sender As Object, e As EventArgs) Handles txtMaMH.TextChanged
        conn.Open()
        Dim cmd As New SqlCommand("SELECT Gia FROM tblMatHang WHERE MaMH = @MaMH", conn)
        cmd.Parameters.AddWithValue("@MaMH", txtMaMH.Text)
        Dim reader As SqlDataReader = cmd.ExecuteReader()
        If reader.Read() Then
            txtDonGia.Text = reader("Gia").ToString()
        Else
            txtDonGia.Text = ""
        End If
        reader.Close()
        conn.Close()
        TinhThanhTien()
    End Sub
    Sub TinhThanhTien()
        If IsNumeric(txtSoLuong.Text) And IsNumeric(txtDonGia.Text) Then
            txtThanhTien.Text = Val(txtSoLuong.Text) * Val(txtDonGia.Text)
        Else
            txtThanhTien.Text = ""
        End If
    End Sub

    Private Sub txtDonGia_TextChanged(sender As Object, e As EventArgs) Handles txtDonGia.TextChanged
        TinhThanhTien()
    End Sub

    Private Sub BtSua_Click(sender As Object, e As EventArgs) Handles BtSua.Click
        conn.Open()
        Dim update As New SqlCommand("UPDATE tblChiTietHoaDon SET SoLuong=@SoLuong, ThanhTien=@ThanhTien WHERE SoHieuHD=@SoHieuHD AND MaMH=@MaMH", conn)
        update.Parameters.AddWithValue("@SoLuong", txtSoLuong.Text)
        update.Parameters.AddWithValue("@ThanhTien", txtThanhTien.Text)
        update.Parameters.AddWithValue("@SoHieuHD", TxtSoHieuHD.Text)
        update.Parameters.AddWithValue("@MaMH", txtMaMH.Text)
        update.ExecuteNonQuery()
        conn.Close()
        LoadChiTietHoaDon()
        MessageBox.Show("Sửa thành công!")
    End Sub

    Private Sub BtXoa_Click(sender As Object, e As EventArgs) Handles BtXoa.Click
        conn.Open()
        Dim delete As New SqlCommand("DELETE FROM tblChiTietHoaDon WHERE SoHieuHD=@SoHieuHD AND MaMH=@MaMH", conn)
        delete.Parameters.AddWithValue("@SoHieuHD", TxtSoHieuHD.Text)
        delete.Parameters.AddWithValue("@MaMH", txtMaMH.Text)
        delete.ExecuteNonQuery()
        conn.Close()
        LoadChiTietHoaDon()
        MessageBox.Show("Xóa thành công!")

    End Sub

    Private Sub BtTim_Click(sender As Object, e As EventArgs) Handles BtTim.Click
        conn.Open()
        Dim cmd As New SqlCommand("SELECT * FROM tblChiTietHoaDon WHERE SoHieuHD=@SoHieuHD", conn)
        cmd.Parameters.AddWithValue("@SoHieuHD", TxtSoHieuHD.Text)
        Dim reader As SqlDataReader = cmd.ExecuteReader()
        If reader.Read() Then
            txtMaMH.Text = reader("MaMH").ToString()
            txtSoLuong.Text = reader("SoLuong").ToString()
            txtThanhTien.Text = reader("ThanhTien").ToString()
        Else
            MessageBox.Show("Không tìm thấy!")
        End If
        reader.Close()
        conn.Close()
    End Sub

    Private Sub BtLuu_Click(sender As Object, e As EventArgs) Handles BtLuu.Click
        ' Kiểm tra rỗng
        If TxtSoHieuHD.Text = "" Or TxtMaKH.Text = "" Or txtMaMH.Text = "" Or txtSoLuong.Text = "" Or txtDonGia.Text = "" Then
            MessageBox.Show("Vui lòng nhập đầy đủ thông tin.")
            Exit Sub
        End If

        ' Kiểm tra hóa đơn đã tồn tại chưa
        Dim sqlCheck As String = "SELECT COUNT(*) FROM tblBanhang WHERE SoHieuHD = @SoHieuHD"
        Dim cmdCheck As New SqlCommand(sqlCheck, conn)
        cmdCheck.Parameters.AddWithValue("@SoHieuHD", TxtSoHieuHD.Text)
        Dim existHD As Integer = cmdCheck.ExecuteScalar()

        ' Nếu chưa tồn tại thì thêm vào bảng tblHoaDon
        If existHD = 0 Then
            Dim sqlHD As String = "INSERT INTO tblBanHang (SoHieuHD, NgayLap, MaKH) VALUES (@SoHieuHD, @NgayLap, @MaKH)"
            Dim cmdHD As New SqlCommand(sqlHD, conn)
            cmdHD.Parameters.AddWithValue("@SoHieuHD", TxtSoHieuHD.Text)
            cmdHD.Parameters.AddWithValue("@NgayLap", dtpNgayBan.Value)
            cmdHD.Parameters.AddWithValue("@MaKH", TxtMaKH.Text)
            cmdHD.ExecuteNonQuery()
        End If

        ' Thêm vào bảng tblChiTietHoaDon
        Dim sqlCT As String = "INSERT INTO tblChiTietHoaDon (MaHD, MaSP, SoLuong, DonGia) VALUES (@MaHD, @MaSP, @SoLuong, @DonGia)"
        Dim cmdCT As New SqlCommand(sqlCT, conn)
        cmdCT.Parameters.AddWithValue("@SoHieuHD", TxtSoHieuHD.Text)
        cmdCT.Parameters.AddWithValue("@MaSP", txtMaMH.Text)
        cmdCT.Parameters.AddWithValue("@SoLuong", txtSoLuong.Text)
        cmdCT.Parameters.AddWithValue("@DonGia", txtDonGia.Text)
        cmdCT.ExecuteNonQuery()

        MessageBox.Show("Lưu hóa đơn thành công.")
        LoadChiTietHoaDon()
    End Sub

    Private Sub BtDau_Click(sender As Object, e As EventArgs) Handles BtDau.Click
        viTriHienTai = 0
        CapNhatDataGridView()
    End Sub

    Private Sub BtTruoc_Click(sender As Object, e As EventArgs) Handles BtTruoc.Click
        If viTriHienTai > 0 Then
            viTriHienTai -= 1
            CapNhatDataGridView()
        Else
            MsgBox("Bạn đang ở dòng đầu tiên!", vbInformation, "Thông báo")
        End If
    End Sub

    Private Sub BtSau_Click(sender As Object, e As EventArgs) Handles BtSau.Click
        If viTriHienTai < dgvCTHoaDon.Rows.Count - 1 Then
            viTriHienTai += 1
            CapNhatDataGridView()
        Else
            MsgBox("Bạn đang ở dòng cuối cùng!", vbInformation, "Thông báo")
        End If
    End Sub

    Private Sub BtCuoi_Click(sender As Object, e As EventArgs) Handles BtCuoi.Click
        viTriHienTai = dgvCTHoaDon.Rows.Count - 1
        CapNhatDataGridView()
    End Sub

    Private Sub BtMenu_Click(sender As Object, e As EventArgs) Handles BtMenu.Click
        F_BanHang.Show()
        Me.Hide()
    End Sub
End Class