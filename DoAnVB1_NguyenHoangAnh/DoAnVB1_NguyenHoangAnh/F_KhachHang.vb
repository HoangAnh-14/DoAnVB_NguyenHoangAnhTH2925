Imports System.Data.SqlClient
Public Class F_KhachHang
    Dim Ket_Noi As SqlConnection
    Dim viTriHienTai As Integer = 0
    Private Sub F_KhachHang_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Ket_Noi = New SqlConnection("Data Source=LAPTOP-P3V362DD\SQLEXPRESS;Initial Catalog=QuanLyBanHang_NguyenHoangAnh;Integrated Security=True")
        Ket_Noi.Open()
        Dim Adapter As New SqlDataAdapter("Select * From tblKhachHang", Ket_Noi) ' Lấy dữ liệu từ bảng
        Dim DataSet As New DataSet()  ' Lưu dữ liệu vừa lấy ra
        Adapter.Fill(DataSet, "tblKhachHang")  ' Lấy xong--> đổ vào (Fill) Dataset
        Data_DS.DataSource = DataSet.Tables("tblKhachHang")

        viTriHienTai = 0 ' Đặt vị trí dòng đầu tiên
        CapNhatDataGridView()
    End Sub
    Private Sub Load_dulieu()
        Dim dt As New DataTable()
        Dim da As New SqlDataAdapter("Select * From tblKhachHang", Ket_Noi)
        da.Fill(dt)
        Data_DS.DataSource = dt
    End Sub
    ' Tạo thủ tục này để di chuyển giữa các bản ghi
    Private Sub CapNhatDataGridView()
        If Data_DS.Rows.Count > 0 AndAlso viTriHienTai >= 0 AndAlso viTriHienTai < Data_DS.Rows.Count Then
            Data_DS.Rows(viTriHienTai).Selected = True
            Data_DS.CurrentCell = Data_DS.Rows(viTriHienTai).Cells(0) ' Chuyển con trỏ đến cột đầu tiên của dòng mới
        End If
    End Sub

    Private Sub BtThem_Click(sender As Object, e As EventArgs) Handles BtThem.Click
        ' Kiểm tra dữ liệu trước khi thêm
        If TxtMAKH.Text.Trim() = "" Then
            MsgBox("Khóa chính không được để trống", vbYes, "Chú ý...")
            TxtMAKH.Focus()
            Exit Sub
        End If

        Dim SQL_KiemTra As New SqlDataAdapter("SELECT * FROM tblKhachHang WHERE MaKH=@MaKH", Ket_Noi)
        SQL_KiemTra.SelectCommand.Parameters.AddWithValue("@MaKH", TxtMAKH.Text.Trim())
        Dim Db_Check As New DataTable
        SQL_KiemTra.Fill(Db_Check)
        If Db_Check.Rows.Count > 0 Then
            MsgBox("Mã khách này đã có!", vbYes, "Nhập lại đi.")

            TxtMAKH.Clear()
            TxtHT.Clear()
            TxtDC.Clear()
            TxtDT.Clear()

            TxtMAKH.Focus()

            Exit Sub
        End If

        Try
            ' Kiểm tra và mở kết nối nếu chưa mở
            If Ket_Noi.State = ConnectionState.Closed Then
                Ket_Noi.Open()
            End If

            ' Lệnh INSERT:
            Dim SQL_DangKy As New SqlCommand("INSERT INTO tblKhachHang (Makh, TenKH, DiaChi, SoDienThoai) VALUES (@Makh,@TenKH, @DiaChi, @DienThoai)", Ket_Noi)
            SQL_DangKy.Parameters.AddWithValue("@MaKH", TxtMAKH.Text.Trim())
            SQL_DangKy.Parameters.AddWithValue("@TenKH", TxtHT.Text.Trim())
            SQL_DangKy.Parameters.AddWithValue("@DiaChi", TxtDC.Text.Trim())
            SQL_DangKy.Parameters.AddWithValue("@DienThoai", TxtDT.Text.Trim())

            SQL_DangKy.ExecuteNonQuery()
            MsgBox("Thêm thành công!", vbYes, "Chúc mừng.")

            Load_dulieu() ' Cập nhật danh sách

            ' Xóa dữ liệu trên form
            TxtMAKH.Clear()
            TxtHT.Clear()
            TxtDC.Clear()
            TxtDT.Clear()

            TxtMAKH.Focus()

        Catch ex As SqlException
            MsgBox("Lỗi SQL: " & ex.Message, vbYes, "Lỗi")
        Finally
            Ket_Noi.Close()
        End Try
    End Sub

    Private Sub BtSua_Click(sender As Object, e As EventArgs) Handles BtSua.Click
        Dim maKhachHang As String = InputBox("Nhập mã khách hàng cần sửa:", "Sửa Khách Hàng")
        If maKhachHang = "" Then
            MessageBox.Show("Bạn chưa nhập mã khách hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        ' Kiểm tra xem mã khách hàng có tồn tại không
        Dim query As String = "SELECT * FROM tblKhachHang WHERE MaKH = @MaKhach"
        Dim command As New SqlCommand(query, Ket_Noi)
        command.Parameters.AddWithValue("@MaKhach", maKhachHang)

        Dim adapter As New SqlDataAdapter(command)
        Dim table As New DataTable()
        adapter.Fill(table)

        If table.Rows.Count > 0 Then
            TxtMaKH.Text = table.Rows(0)("MaKh").ToString()
            TxtHT.Text = table.Rows(0)("TenKH").ToString()
            TxtDC.Text = table.Rows(0)("DiaChi").ToString()
            TxtDT.Text = table.Rows(0)("SoDienThoai").ToString()

            ' Mở khóa các ô nhập liệu
            TxtHT.Enabled = True
            TxtDC.Enabled = True
            TxtDT.Enabled = True

            ' Bật nút Lưu
            BtLuu.Enabled = True
        Else
            MessageBox.Show("Mã khách hàng không tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If

    End Sub

    Private Sub BtLuu_Click(sender As Object, e As EventArgs) Handles BtLuu.Click
        Try
            ' Mở kết nối nếu chưa mở
            If Ket_Noi.State = ConnectionState.Closed Then
                Ket_Noi.Open()
            End If

            Dim Sql As String = "UPDATE tblKhachHang SET TenKH=@TenKH,DiaChi=@DC, SoDienThoai=@DT WHERE MaKH=@MaKH"
            Using Cmd As New SqlCommand(Sql, Ket_Noi)
                Cmd.Parameters.AddWithValue("@MaKH", TxtMaKH.Text)  ' Giữ nguyên Mã khách hàng
                Cmd.Parameters.AddWithValue("@TenKH", TxtHT.Text)
                Cmd.Parameters.AddWithValue("@DC", TxtDC.Text)
                Cmd.Parameters.AddWithValue("@DT", TxtDT.Text)

                TxtMaKH.Clear()
                TxtHT.Clear()
                TxtDC.Clear()
                TxtDT.Clear()

                TxtMaKH.Focus()

                Dim result As Integer = Cmd.ExecuteNonQuery()

                If result > 0 Then
                    MsgBox("Cập nhật thành công!", vbYes, "Thông báo")
                    Load_dulieu() ' Làm mới DataGridView
                Else
                    MsgBox("Không thể lưu, có thể mã khách không tồn tại!", vbYes, "Lỗi")
                End If
            End Using

            Ket_Noi.Close()
        Catch ex As Exception
            MsgBox("Lỗi SQL: " & ex.Message, vbYes, "Lỗi")
        End Try
    End Sub

    Private Sub Data_DS_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles Data_DS.CellContentClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = Data_DS.Rows(e.RowIndex)
            TxtMaKH.Text = row.Cells("MaKH").Value.ToString()
            TxtHT.Text = row.Cells("TenKH").Value.ToString()
            TxtDC.Text = row.Cells("DiaChi").Value.ToString()
            TxtDT.Text = row.Cells("SoDienThoai").Value.ToString()
        End If
    End Sub

    Private Sub BtTim_Click(sender As Object, e As EventArgs) Handles BtTim.Click
        Dim maKhachHang As String = InputBox("Nhập mã khách hàng cần tìm:", "Tìm Kiếm Khách Hàng")

        If maKhachHang = "" Then
            MessageBox.Show("Bạn chưa nhập mã khách hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Tìm khách hàng trong database
        Dim query As String = "SELECT * FROM tblKhachHang WHERE MaKH = @MaKH"
        Dim command As New SqlCommand(query, Ket_Noi)
        command.Parameters.AddWithValue("@MaKH", maKhachHang)

        Dim adapter As New SqlDataAdapter(command)
        Dim table As New DataTable()
        adapter.Fill(table)

        If table.Rows.Count > 0 Then
            ' Hiển thị lên TextBox
            TxtMaKH.Text = table.Rows(0)("MaKH").ToString()
            TxtHT.Text = table.Rows(0)("TenKH").ToString()
            TxtDC.Text = table.Rows(0)("DiaChi").ToString()
            TxtDT.Text = table.Rows(0)("SoDienThoai").ToString()

            ' Đánh dấu dòng trong DataGridView
            For Each row As DataGridViewRow In Data_DS.Rows
                If row.Cells("MaKH").Value.ToString() = maKhachHang Then
                    row.Selected = True
                    Data_DS.CurrentCell = row.Cells(0) ' Di chuyển con trỏ đến dòng tìm thấy
                    Exit For
                End If
            Next
        Else
            MessageBox.Show("Không tìm thấy khách hàng có mã này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub BtXoa_Click(sender As Object, e As EventArgs) Handles BtXoa.Click
        Dim maKhachHang As String = InputBox("Nhập mã khách hàng cần xóa:", "Xóa Khách Hàng")

        If maKhachHang = "" Then
            MessageBox.Show("Bạn chưa nhập mã khách hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Xác nhận xóa
        If MessageBox.Show("Bạn có chắc muốn xóa khách hàng này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Try
                Dim query As String = "DELETE FROM tblKhachHang WHERE MaKH = @MaKH"
                Dim command As New SqlCommand(query, Ket_Noi)
                command.Parameters.AddWithValue("@MaKH", maKhachHang)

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
                    MessageBox.Show("Không tìm thấy khách hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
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
        If viTriHienTai < Data_DS.Rows.Count - 1 Then
            viTriHienTai += 1
            CapNhatDataGridView()
        Else
            MsgBox("Bạn đang ở dòng cuối cùng!", vbInformation, "Thông báo")
        End If
    End Sub

    Private Sub BtCuoi_Click(sender As Object, e As EventArgs) Handles BtCuoi.Click
        viTriHienTai = Data_DS.Rows.Count - 1
        CapNhatDataGridView()

    End Sub

    Private Sub BtMenu_Click(sender As Object, e As EventArgs) Handles BtMenu.Click
        F_BanHang.Show() ' Hiển thị form bán hàng
        Me.Hide() ' Ẩn form khách hàng
    End Sub
End Class