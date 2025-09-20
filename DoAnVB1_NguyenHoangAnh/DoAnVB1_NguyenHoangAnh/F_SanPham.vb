Imports System.Data.SqlClient
Public Class F_SanPham
    Dim Ket_Noi As SqlConnection
    Dim viTriHienTai As Integer = 0

    Private Sub F_SanPham_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Ket_Noi = New SqlConnection("Data Source=LAPTOP-P3V362DD\SQLEXPRESS;Initial Catalog=QuanLyBanHang_NguyenHoangAnh;Integrated Security=True")
        Ket_Noi.Open()


        Dim Adapter As New SqlDataAdapter("Select * From tblMatHang", Ket_Noi) ' Lấy dữ liệu từ bảng
        Dim DataSet As New DataSet()  ' Lưu dữ liệu vừa lấy ra
        Adapter.Fill(DataSet, "tblMatHang")  ' Lấy xong--> đổ vào (Fill) Dataset
        DataMHSP.DataSource = DataSet.Tables("tblMatHang")
        '====================
        viTriHienTai = 0 ' Đặt vị trí dòng đầu tiên
        CapNhatDataGridView()
    End Sub
    Private Sub Load_dulieu()
        Dim dt As New DataTable()
        Dim da As New SqlDataAdapter("Select * From tblMatHang", Ket_Noi)
        da.Fill(dt)
        DataMHSP.DataSource = dt
    End Sub
    ' Tạo thủ tục này để di chuyển giữa các bản ghi
    Private Sub CapNhatDataGridView()
        If DataMHSP.Rows.Count > 0 AndAlso viTriHienTai >= 0 AndAlso viTriHienTai < DataMHSP.Rows.Count Then
            DataMHSP.Rows(viTriHienTai).Selected = True
            DataMHSP.CurrentCell = DataMHSP.Rows(viTriHienTai).Cells(0) ' Chuyển con trỏ đến cột đầu tiên của dòng mới
        End If
    End Sub

    Private Sub BtThem_Click(sender As Object, e As EventArgs) Handles BtThem.Click
        ' Kiểm tra dữ liệu trước khi thêm
        If TxtMaMH.Text.Trim() = "" Then
            MsgBox("Khóa chính không được để trống", vbYes, "Chú ý...")
            TxtMaMH.Focus()
            Exit Sub
        End If

        Dim SQL_KiemTra As New SqlDataAdapter("SELECT * FROM tblMatHang WHERE MaMH=@MaMH", Ket_Noi)
        SQL_KiemTra.SelectCommand.Parameters.AddWithValue("@MaMH", TxtMaMH.Text.Trim())
        Dim Db_Check As New DataTable
        SQL_KiemTra.Fill(Db_Check)
        If Db_Check.Rows.Count > 0 Then
            MsgBox("Mã mặt hàng  này đã có!", vbYes, "Nhập lại đi.")

            TxtMaMH.Clear()
            TxtTenMH.Clear()
            TxtDonGia.Clear()
            TxtSoLuong.Clear()

            TxtMaMH.Focus()

            Exit Sub
        End If

        Try
            ' Kiểm tra và mở kết nối nếu chưa mở
            If Ket_Noi.State = ConnectionState.Closed Then
                Ket_Noi.Open()
            End If

            ' Lệnh INSERT:
            Dim SQL_DangKy As New SqlCommand("INSERT INTO tblMatHang (MaMH,TenMH,GIA,SOLUONG) VALUES (@MaMH,@TenMH,@GIA,@SOLUONG)", Ket_Noi)
            SQL_DangKy.Parameters.AddWithValue("@MaMH", TxtMaMH.Text.Trim())
            SQL_DangKy.Parameters.AddWithValue("@TenMH", TxtTenMH.Text.Trim())
            SQL_DangKy.Parameters.AddWithValue("@GIA", TxtDonGia.Text.Trim())
            SQL_DangKy.Parameters.AddWithValue("@SOLUONG", TxtSoLuong.Text.Trim())

            SQL_DangKy.ExecuteNonQuery()
            MsgBox("Thêm thành công!", vbYes, "Chúc mừng.")

            Load_dulieu() ' Cập nhật danh sách

            ' Xóa dữ liệu trên form
            TxtMaMH.Clear()
            TxtTenMH.Clear()
            TxtDonGia.Clear()
            TxtSoLuong.Clear()

            TxtMaMH.Focus()

        Catch ex As SqlException
            MsgBox("Lỗi SQL: " & ex.Message, vbYes, "Lỗi")
        Finally
            Ket_Noi.Close()
        End Try
    End Sub

    Private Sub BtXoa_Click(sender As Object, e As EventArgs) Handles BtXoa.Click
        Dim maMatHang As String = InputBox("Nhập mã mặt hàng cần xóa:", "Xóa Khách Hàng")

        If maMatHang = "" Then
            MessageBox.Show("Bạn chưa nhập mã mặt hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Xác nhận xóa
        If MessageBox.Show("Bạn có chắc muốn xóa mặt hàng này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Try
                Dim query As String = "DELETE FROM tblMatHang WHERE MaMH = @MaMH"
                Dim command As New SqlCommand(query, Ket_Noi)
                command.Parameters.AddWithValue("@MaMH", maMatHang)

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
                    MessageBox.Show("Không tìm thấy mặt hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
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

    Private Sub BtSua_Click(sender As Object, e As EventArgs) Handles BtSua.Click
        Dim maMatHang As String = InputBox("Nhập mã mặt hàng cần sửa:", "Sửa Khách Hàng")
        If maMatHang = "" Then
            MessageBox.Show("Bạn chưa nhập mã mặt hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        ' Kiểm tra xem mã khách hàng có tồn tại không
        Dim query As String = "SELECT * FROM tblMatHang WHERE MaMH = @MatHang"
        Dim command As New SqlCommand(query, Ket_Noi)
        command.Parameters.AddWithValue("@MatHang", maMatHang)

        Dim adapter As New SqlDataAdapter(command)
        Dim table As New DataTable()
        adapter.Fill(table)

        If table.Rows.Count > 0 Then
            TxtMaMH.Text = table.Rows(0)("MaMH").ToString()
            TxtTenMH.Text = table.Rows(0)("TenMH").ToString()
            TxtDonGia.Text = table.Rows(0)("GIA").ToString()
            TxtSoLuong.Text = table.Rows(0)("SOLUONG").ToString()


            TxtTenMH.Enabled = True
            TxtDonGia.Enabled = True
            TxtSoLuong.Enabled = True

            ' Bật nút Lưu
            BtLuu.Enabled = True
        Else
            MessageBox.Show("Mã mặt hàng không tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub BtLuu_Click(sender As Object, e As EventArgs) Handles BtLuu.Click
        Try
            ' Mở kết nối nếu chưa mở
            If Ket_Noi.State = ConnectionState.Closed Then
                Ket_Noi.Open()
            End If

            Dim Sql As String = "UPDATE tblMatHang SET TenMH=@TenMH,GIA=@GIA, SOLUONG=@SOLUONG WHERE MaMH=@MaMH"
            Using Cmd As New SqlCommand(Sql, Ket_Noi)
                Cmd.Parameters.AddWithValue("@MaMH", TxtMaMH.Text)  ' Giữ nguyên Mã khách hàng
                Cmd.Parameters.AddWithValue("@TenmH", TxtTenMH.Text)
                Cmd.Parameters.AddWithValue("@GIA", TxtDonGia.Text)
                Cmd.Parameters.AddWithValue("@SOLUONG", TxtSoLuong.Text)

                TxtMaMH.Clear()
                TxtTenMH.Clear()
                TxtDonGia.Clear()
                TxtSoLuong.Clear()

                TxtMaMH.Focus()

                Dim result As Integer = Cmd.ExecuteNonQuery()

                If result > 0 Then
                    MsgBox("Cập nhật thành công!", vbYes, "Thông báo")
                    Load_dulieu() ' Làm mới DataGridView
                Else
                    MsgBox("Không thể lưu, có thể mã mặt hàng không tồn tại!", vbYes, "Lỗi")
                End If
            End Using

            Ket_Noi.Close()
        Catch ex As Exception
            MsgBox("Lỗi SQL: " & ex.Message, vbYes, "Lỗi")
        End Try
    End Sub

    Private Sub DataMHSP_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataMHSP.CellContentClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = DataMHSP.Rows(e.RowIndex)
            TxtMaMH.Text = row.Cells("MaSP").Value.ToString()
            TxtTenMH.Text = row.Cells("TenSP").Value.ToString()
            TxtDonGia.Text = row.Cells("GIA").Value.ToString()
            TxtSoLuong.Text = row.Cells("SOLUONG").Value.ToString()
        End If
    End Sub

    Private Sub BtTimK_Click(sender As Object, e As EventArgs) Handles BtTimK.Click
        Dim maMatHang As String = InputBox("Nhập mã mặt hàng cần tìm:", "Tìm Kiếm Mặt Hàng")

        If maMatHang = "" Then
            MessageBox.Show("Bạn chưa nhập mã mặt hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Tìm khách hàng trong database
        Dim query As String = "SELECT * FROM tblMatHang WHERE MaMH = @MaMH"
        Dim command As New SqlCommand(query, Ket_Noi)
        command.Parameters.AddWithValue("@MaMH", maMatHang)

        Dim adapter As New SqlDataAdapter(command)
        Dim table As New DataTable()
        adapter.Fill(table)

        If table.Rows.Count > 0 Then
            ' Hiển thị lên TextBox
            TxtMaMH.Text = table.Rows(0)("MaMH").ToString()
            TxtTenMH.Text = table.Rows(0)("TenMH").ToString()
            TxtDonGia.Text = table.Rows(0)("GIA").ToString()
            TxtSoLuong.Text = table.Rows(0)("SOLUONG").ToString()

            ' Đánh dấu dòng trong DataGridView
            For Each row As DataGridViewRow In DataMHSP.Rows
                If row.Cells("MaMH").Value.ToString() = maMatHang Then
                    row.Selected = True
                    DataMHSP.CurrentCell = row.Cells(0) ' Di chuyển con trỏ đến dòng tìm thấy
                    Exit For
                End If
            Next
        Else
            MessageBox.Show("Không tìm thấy mặt hàng có mã này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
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
        If viTriHienTai < DataMHSP.Rows.Count - 1 Then
            viTriHienTai += 1
            CapNhatDataGridView()
        Else
            MsgBox("Bạn đang ở dòng cuối cùng!", vbInformation, "Thông báo")
        End If
    End Sub

    Private Sub BtCuoi_Click(sender As Object, e As EventArgs) Handles BtCuoi.Click
        viTriHienTai = DataMHSP.Rows.Count - 1
        CapNhatDataGridView()
    End Sub

    Private Sub BtMHC_Click(sender As Object, e As EventArgs) Handles BtMHC.Click
        F_BanHang.Show()
        Me.Hide()
    End Sub
End Class