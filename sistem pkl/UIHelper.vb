Imports System.Drawing
Imports System.Windows.Forms

Module UIHelper

    ' Palet Warna Resmi SIM-PKL PNJ
    Public ReadOnly WarnaHijauPNJ As Color = Color.FromArgb(107, 142, 35)      ' Hijau Zaitun PNJ (Form1)
    Public ReadOnly WarnaHijauHover As Color = Color.FromArgb(85, 114, 28)
    Public ReadOnly WarnaBiruSIM As Color = Color.FromArgb(27, 54, 93)         ' Biru Navy Logo SIM-PKL
    Public ReadOnly WarnaBiruHover As Color = Color.FromArgb(19, 39, 68)
    Public ReadOnly WarnaMerahLogout As Color = Color.FromArgb(185, 28, 28)
    Public ReadOnly WarnaAbuGelap As Color = Color.FromArgb(75, 85, 99)
    Public ReadOnly WarnaBgForm As Color = Color.FromArgb(243, 245, 247)       ' Abu-abu sangat muda
    Public ReadOnly WarnaKartuPutih As Color = Color.White

    ''' <summary>
    ''' Terapkan tema modern SIM-PKL PNJ ke seluruh kontrol di dalam Form secara otomatis
    ''' </summary>
    Public Sub TerapkanTemaSIMPKL(frm As Form, judulHeader As String)
        frm.BackColor = WarnaBgForm
        frm.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular)
        frm.FormBorderStyle = FormBorderStyle.FixedSingle
        frm.MaximizeBox = False
        frm.StartPosition = FormStartPosition.CenterScreen

        ' 1. Buat Top Header Bar Hijau PNJ otomatis jika belum ada
        Dim headerName As String = "pnlAutoHeaderSIMPKL"
        If Not frm.Controls.ContainsKey(headerName) Then
            Dim pnlHeader As New Panel() With {
                .Name = headerName,
                .BackColor = WarnaHijauPNJ,
                .Dock = DockStyle.Top,
                .Height = 58
            }

            Dim lblTitle As New Label() With {
                .Text = "  " & judulHeader,
                .ForeColor = Color.White,
                .Font = New Font("Segoe UI", 12.5F, FontStyle.Bold),
                .AutoSize = False,
                .Dock = DockStyle.Fill,
                .TextAlign = ContentAlignment.MiddleLeft,
                .Padding = New Padding(12, 0, 0, 0)
            }

            pnlHeader.Controls.Add(lblTitle)
            frm.Controls.Add(pnlHeader)
            pnlHeader.SendToBack()

            ' Geser semua kontrol lama ke bawah agar tidak tertutup Header Bar
            For Each ctrl As Control In frm.Controls
                If ctrl.Name <> headerName Then
                    ctrl.Top += 54
                End If
            Next
            frm.Height += 54
        End If

        ' 2. Percantik semua tombol, GroupBox, Panel, dan Label di dalam Form
        HiasKontrolRekursif(frm)
    End Sub

    Private Sub HiasKontrolRekursif(parent As Control)
        For Each ctrl As Control In parent.Controls
            If ctrl.Name = "pnlAutoHeaderSIMPKL" Then Continue For

            If TypeOf ctrl Is Button Then
                Dim btn As Button = DirectCast(ctrl, Button)
                Dim teks As String = btn.Text.ToLower()

                If teks.Contains("logout") OrElse teks.Contains("log out") Then
                    StyleTombol(btn, WarnaMerahLogout, Color.FromArgb(153, 27, 27), True)
                ElseIf teks.Contains("kembali") Then
                    StyleTombol(btn, WarnaAbuGelap, Color.FromArgb(55, 65, 81), True)
                ElseIf teks.Contains("f5") OrElse teks.Contains("plotting") Then
                    StyleTombol(btn, WarnaBiruSIM, WarnaBiruHover, True)
                Else
                    ' Tombol Simpan / F6 / Utama -> Hijau PNJ
                    StyleTombol(btn, WarnaHijauPNJ, WarnaHijauHover, True)
                End If

            ElseIf TypeOf ctrl Is GroupBox Then
                Dim gb As GroupBox = DirectCast(ctrl, GroupBox)
                gb.BackColor = WarnaKartuPutih
                gb.ForeColor = WarnaBiruSIM
                gb.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)

            ElseIf TypeOf ctrl Is Panel Then
                Dim pnl As Panel = DirectCast(ctrl, Panel)
                pnl.BackColor = WarnaKartuPutih
                pnl.BorderStyle = BorderStyle.FixedSingle

            ElseIf TypeOf ctrl Is NumericUpDown Then
                Dim nud As NumericUpDown = DirectCast(ctrl, NumericUpDown)
                nud.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
                nud.TextAlign = HorizontalAlignment.Center

            ElseIf TypeOf ctrl Is ComboBox Then
                Dim cb As ComboBox = DirectCast(ctrl, ComboBox)
                cb.Font = New Font("Segoe UI", 10.0F, FontStyle.Regular)
                cb.FlatStyle = FlatStyle.Flat

            ElseIf TypeOf ctrl Is Label Then
                Dim lbl As Label = DirectCast(ctrl, Label)
                Dim teks As String = lbl.Text.ToLower()

                If teks.Contains("nilai akhir") OrElse teks.Contains("total nilai") Then
                    lbl.ForeColor = WarnaBiruSIM
                    lbl.Font = New Font("Segoe UI", 11.5F, FontStyle.Bold)
                ElseIf teks.Contains("ringkasan") Then
                    lbl.ForeColor = WarnaHijauPNJ
                    lbl.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold)
                Else
                    lbl.ForeColor = Color.FromArgb(31, 41, 55)
                    If lbl.Parent IsNot Nothing AndAlso TypeOf lbl.Parent Is GroupBox Then
                        lbl.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular)
                    End If
                End If
            End If

            ' Lanjutkan ke kontrol anak di dalam Panel / GroupBox
            If ctrl.HasChildren Then
                HiasKontrolRekursif(ctrl)
            End If
        Next
    End Sub

    Public Sub StyleTombol(btn As Button, bgNormal As Color, bgHover As Color, isBold As Boolean)
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.FlatAppearance.MouseOverBackColor = bgHover
        btn.BackColor = bgNormal
        btn.ForeColor = Color.White
        btn.Cursor = Cursors.Hand
        btn.Font = New Font("Segoe UI", If(btn.Height >= 55, 11.0F, 9.5F), If(isBold, FontStyle.Bold, FontStyle.Regular))
    End Sub

End Module