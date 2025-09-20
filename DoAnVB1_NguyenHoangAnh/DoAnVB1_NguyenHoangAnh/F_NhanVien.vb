Imports System.Data.SqlClient
Public Class F_NhanVien
    Dim Ket_Noi As SqlConnection
    Dim viTriHienTai As Integer = 0
    Private Sub F_NhanVien_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Ket_Noi = New SqlConnection("Data Source=LAPTOP-P3V362DD\SQLEXPRESS;Initial Catalog=QuanLyBanHang_NguyenHoangAnh;Integrated Security=True")
        Ket_Noi.Open()
        Dim Adapter As New SqlDataAdapter("Select * From tblNhanVien", Ket_Noi) ' Lấy dữ liệu từ bảng
        Dim DataSet As New DataSet()  ' Lưu dữ liệu vừa lấy ra
        Adapter.Fill(DataSet, "tblNhanVien")  ' Lấy xong--> đổ vào (Fill) Dataset
        DataNV.DataSource = DataSet.Tables("tblNhanVien")

        viTriHienTai = 0 ' Đặt vị trí dòng đầu tiên
        CapNhatDataGridView()
    End Sub
    Private Sub Load_dulieu()
        Dim dt As New DataTable()
        Dim da As New SqlDataAdapter("Select * From tblNhanVien", Ket_Noi)
        da.Fill(dt)
        DataNV.DataSource = dt
    End Sub
    ' Tạo thủ tục này để di chuyển giữa các bản ghi
    Private Sub CapNhatDataGridView()
        If DataNV.Rows.Count > 0 AndAlso viTriHienTai >= 0 AndAlso viTriHienTai < DataNV.Rows.Count Then
            DataNV.Rows(viTriHienTai).Selected = True
            DataNV.CurrentCell = DataNV.Rows(viTriHienTai).Cells(0) ' Chuyển con trỏ đến cột đầu tiên của dòng mới
        End If
    End Sub

    Private Sub BtThem_Click(sender As Object, e As EventArgs) Handles BtThem.Click
        ' Kiểm tra dữ liệu trước khi thêm
        If TxtMaNV.Text.Trim() = "" Then
            MsgBox("Khóa chính không được để trống", vbYes, "Chú ý...")
            TxtMaNV.Focus()
            Exit Sub
        End If

        Dim SQL_KiemTra As New SqlDataAdapter("SELECT * FROM tblNhanVien WHERE MaNV=@MaNV", Ket_Noi)
        SQL_KiemTra.SelectCommand.Parameters.AddWithValue("@MaNV", TxtMaNV.Text.Trim())
        Dim Db_Check As New DataTable
        SQL_KiemTra.Fill(Db_Check)
        If Db_Check.Rows.Count > 0 Then
            MsgBox("Mã nhân viên này đã có!", vbYes, "Nhập lại đi.")

            TxtMaNV.Clear()
            TxtTenNV.Clear()
            DateNVL.Value = Date.Today ' Hoặc .Now nếu muốn thời gian hiện tại
            CbCV.SelectedIndex = -1    ' Bỏ chọn trong ComboBox

            TxtMaNV.Focus()

            Exit Sub
        End If

        Try
            ' Kiểm tra và mở kết nối nếu chưa mở
            If Ket_Noi.State = ConnectionState.Closed Then
                Ket_Noi.Open()
            End If

            ' Lệnh INSERT:
            Dim SQL_DangKy As New SqlCommand("INSERT INTO tblNhanVien (MaNV, TenNV, NVL, ChucVu) VALUES (@MaNV,@TenNV, @NVL, @ChucVu)", Ket_Noi)
            SQL_DangKy.Parameters.AddWithValue("@MaNV", TxtMaNV.Text.Trim())
            SQL_DangKy.Parameters.AddWithValue("@TenNV", TxtTenNV.Text.Trim())
            SQL_DangKy.Parameters.AddWithValue("@NVL", DateNVL.Value)
            SQL_DangKy.Parameters.AddWithValue("@ChucVu", CbCV.Text.Trim())

            SQL_DangKy.ExecuteNonQuery()
            MsgBox("Thêm thành công!", vbYes, "Chúc mừng.")

            Load_dulieu() ' Cập nhật danh sách

            ' Xóa dữ liệu trên form
            TxtMaNV.Clear()
            TxtTenNV.Clear()
            DateNVL.Value = Date.Today ' Hoặc .Now nếu muốn thời gian hiện tại
            CbCV.SelectedIndex = -1    ' Bỏ chọn trong ComboBox

            TxtMaNV.Focus()

        Catch ex As SqlException
            MsgBox("Lỗi SQL: " & ex.Message, vbYes, "Lỗi")
        Finally
            Ket_Noi.Close()
        End Try
    End Sub

    Private Sub BtSua_Click(sender As Object, e As EventArgs) Handles BtSua.Click
        Dim maNhanVien As String = InputBox("Nhập mã nhân viên cần sửa:", "Sửa Nhân Viên")
        If maNhanVien = "" Then
            MessageBox.Show("Bạn chưa nhập mã nhân viên !", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        ' Kiểm tra xem mã khách hàng có tồn tại không
        Dim query As String = "SELECT * FROM tblNhanVien WHERE MaNV = @MaNV"
        Dim command As New SqlCommand(query, Ket_Noi)
        command.Parameters.AddWithValue("@MaNV", maNhanVien)

        Dim adapter As New SqlDataAdapter(command)
        Dim table As New DataTable()
        adapter.Fill(table)

        If table.Rows.Count > 0 Then
            TxtMaNV.Text = table.Rows(0)("MaNV").ToString()
            TxtTenNV.Text = table.Rows(0)("TenNV").ToString()
            DateNVL.Value = table.Rows(0)("NgayVaoLam").ToString()
            CbCV.Text = table.Rows(0)("ChucVu").ToString()

            ' Mở khóa các ô nhập liệu
            TxtTenNV.Enabled = True
            DateNVL.Enabled = True
            CbCV.Enabled = True

            ' Bật nút Lưu
            BtLuu.Enabled = True
        Else
            MessageBox.Show("Mã nhân viên  không tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub BtXoa_Click(sender As Object, e As EventArgs) Handles BtXoa.Click
        Dim maNhanVien As String = InputBox("Nhập mã nhân viên cần xóa:", "Xóa Nhân Viên")

        If maNhanVien = "" Then
            MessageBox.Show("Bạn chưa nhập mã nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Xác nhận xóa
        If MessageBox.Show("Bạn có chắc muốn xóa nhân viên này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Try
                Dim query As String = "DELETE FROM tblNhanVien WHERE MaNV = @MaNV"
                Dim command As New SqlCommand(query, Ket_Noi)
                command.Parameters.AddWithValue("@MaNV", maNhanVien)

                ' Kiểm tra trạng thái kết nối trước khi mở
                If Ket_Noi.State = ConnectionState.Open Then
                    Ket_Noi.Close()
                End If

                Ket_Noi.Open()
                Dim rowsAffected As Integer = command.ExecuteNonQuery()
                Ket_Noi.Close()

                If rowsAffected > 0 Then
                    MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Load_dulieu() ' Cập nhật lại danh sách
                Else
                    MessageBox.Show("Không tìm thấy nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If

            Catch ex As Exception
                MessageBox.Show("Lỗi khi xóa: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                ' Đảm bảo kết nối luôn đóng sau khi thực hiện lệnh
                If Ket_Noi.State = ConnectionState.Open Then
                    Ket_Noi.Close()
                End If
            End Try
        End If
    End Sub

    Private Sub BtLuu_Click(sender As Object, e As EventArgs) Handles BtLuu.Click
        Try
            ' Mở kết nối nếu chưa mở
            If Ket_Noi.State = ConnectionState.Closed Then
                Ket_Noi.Open()
            End If

            Dim Sql As String = "UPDATE tblNhanVien SET TenNV=@TenNV,NVL=@NVL, ChucVu=@ChucVu WHERE MaNV=@MaNV"
            Using Cmd As New SqlCommand(Sql, Ket_Noi)
                Cmd.Parameters.AddWithValue("@MaNV", TxtMaNV.Text)  ' Giữ nguyên Mã khách hàng
                Cmd.Parameters.AddWithValue("@TenNV", TxtTenNV.Text)
                Cmd.Parameters.AddWithValue("@NVL", DateNVL.Value)
                Cmd.Parameters.AddWithValue("@ChucVu", CbCV.Text)

                TxtMaNV.Clear()
                TxtTenNV.Clear()
                DateNVL.Value = Date.Today ' Hoặc .Now nếu muốn thời gian hiện tại
                CbCV.SelectedIndex = -1    ' Bỏ chọn trong ComboBox

                TxtMaNV.Focus()

                Dim result As Integer = Cmd.ExecuteNonQuery()

                If result > 0 Then
                    MsgBox("Cập nhật thành công!", vbYes, "Thông báo")
                    Load_dulieu() ' Làm mới DataGridView
                Else
                    MsgBox("Không thể lưu, có thể mã nhân viên không tồn tại!", vbYes, "Lỗi")
                End If
            End Using

            Ket_Noi.Close()
        Catch ex As Exception
            MsgBox("Lỗi SQL: " & ex.Message, vbYes, "Lỗi")
        End Try
    End Sub

    Private Sub DataNV_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataNV.CellContentClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = DataNV.Rows(e.RowIndex)
            TxtMaNV.Text = row.Cells("MaNV").Value.ToString()
            TxtTenNV.Text = row.Cells("TenNV").Value.ToString()
            DateNVL.Text = row.Cells("NgayVaoLam").Value.ToString()
            CbCV.Text = row.Cells("ChucVu").Value.ToString()
        End If
    End Sub

    Private Sub BtTim_Click(sender As Object, e As EventArgs) Handles BtTim.Click
        Dim maKhachHang As String = InputBox("Nhập mã nhân viên cần tìm:", "Tìm Kiếm nhân viên")

        If maKhachHang = "" Then
            MessageBox.Show("Bạn chưa nhập mã nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Tìm khách hàng trong database
        Dim query As String = "SELECT * FROM tblNhanVien WHERE MaNV = @MaNV"
        Dim command As New SqlCommand(query, Ket_Noi)
        command.Parameters.AddWithValue("@MaNV", maKhachHang)

        Dim adapter As New SqlDataAdapter(command)
        Dim table As New DataTable()
        adapter.Fill(table)

        If table.Rows.Count > 0 Then
            ' Hiển thị lên TextBox
            TxtMaNV.Text = table.Rows(0)("MaNV").ToString()
            TxtTenNV.Text = table.Rows(0)("TenNV").ToString()
            DateNVL.Text = table.Rows(0)("NgayVaoLam").ToString()
            CbCV.Text = table.Rows(0)("ChucVu").ToString()

            ' Đánh dấu dòng trong DataGridView
            For Each row As DataGridViewRow In DataNV.Rows
                If row.Cells("MaNV").Value.ToString() = maKhachHang Then
                    row.Selected = True
                    DataNV.CurrentCell = row.Cells(0) ' Di chuyển con trỏ đến dòng tìm thấy
                    Exit For
                End If
            Next
        Else
            MessageBox.Show("Không tìm thấy nhân viên có mã này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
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
        If viTriHienTai < DataNV.Rows.Count - 1 Then
            viTriHienTai += 1
            CapNhatDataGridView()
        Else
            MsgBox("Bạn đang ở dòng cuối cùng!", vbInformation, "Thông báo")
        End If
    End Sub

    Private Sub BtCuoi_Click(sender As Object, e As EventArgs) Handles BtCuoi.Click
        viTriHienTai = DataNV.Rows.Count - 1
        CapNhatDataGridView()
    End Sub

    Private Sub BtMenu_Click(sender As Object, e As EventArgs) Handles BtMenu.Click
        F_BanHang.Show()
        Me.Hide()
    End Sub
End Class