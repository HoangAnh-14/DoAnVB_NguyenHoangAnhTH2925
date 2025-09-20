Imports Microsoft.Office.Interop.PowerPoint
Imports Microsoft.Office.Core
Imports System.IO
Public Class F_BanHang
    Private Sub ThôngTinToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ThôngTinToolStripMenuItem.Click

        Dim TTKH As New Microsoft.Office.Interop.PowerPoint.Application
        Dim TrChieu_PP As Microsoft.Office.Interop.PowerPoint.Presentation
        Dim Duong_dan As String = "C:\Users\HP\OneDrive\Desktop\ThongTinCtyHoangAnh.pptx"
        If File.Exists(Duong_dan) Then
            TrChieu_PP = TTKH.Presentations.Open(Duong_dan)
        End If
    End Sub

    Private Sub ThoátToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ThoátToolStripMenuItem.Click
        Close()
    End Sub

    Private Sub SảnToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SảnToolStripMenuItem.Click
        F_SanPham.Show()
        Hide()
    End Sub

    Private Sub KháchHàngToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles KháchHàngToolStripMenuItem.Click
        F_KhachHang.Show()
        Hide()
    End Sub

    Private Sub HóaĐơnToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles HóaĐơnToolStripMenuItem.Click
        F_HoaDon.Show()
        Hide()
    End Sub

    Private Sub NhânViênToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles NhânViênToolStripMenuItem.Click
        F_NhanVien.Show()
        Hide()
    End Sub

    Private Sub ChiNhánhToolStripMenuItem_Click(sender As Object, e As EventArgs) 

    End Sub
End Class
