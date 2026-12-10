Imports System.IO
Imports MySql.Data.MySqlClient
Imports CliWrap
Imports CliWrap.Buffered
Imports Newtonsoft.Json.Linq

Public Class FormF6

    Private isLoadingData As Boolean = False

    Private Sub FormF6_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        UIHelper.TerapkanTemaSIMPKL(Me, "SIM-PKL PNJ  |  Form F6 Penilaian Dosen Pembimbing")
        AturModeBerdasarkanRole()
    End Sub

    Private Sub AturModeBerdasarkanRole()
        If koneksi.CurrentRole = "mahasiswa" Then
            lblPilihMhs.Visible = False
            cmbMahasiswa.Visible = False
            btnSimpan.Visible = False
            btnKembali.Text = "Kembali"
            SetInputReadOnly(True)

            If cmbMahasiswa.Parent.Controls("btnCekPlotting") IsNot Nothing Then
                cmbMahasiswa.Parent.Controls("btnCekPlotting").Visible = False
            End If

            LoadProfilMahasiswa(koneksi.CurrentUsername)
            LoadNilaiF6(koneksi.CurrentUsername)

        ElseIf koneksi.CurrentRole = "dospem" Then
            lblPilihMhs.Visible = True
            cmbMahasiswa.Visible = True
            btnSimpan.Visible = True
            btnKembali.Text = "Logout"
            SetInputReadOnly(False)

            TampilkanTombolCekPlotting()
            LoadDaftarMahasiswaDospem()
        End If
    End Sub

    Private Sub TampilkanTombolCekPlotting()
        Dim container As Control = cmbMahasiswa.Parent
        If container.Controls("btnCekPlotting") Is Nothing Then
            Dim btnCekPlotting As New Button() With {
                .Name = "btnCekPlotting",
                .Text = "Cek Data Plotting",
                .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
                .BackColor = Color.FromArgb(27, 54, 93),
                .ForeColor = Color.White,
                .FlatStyle = FlatStyle.Flat,
                .Size = New Size(145, 28),
                .Location = New Point(cmbMahasiswa.Right + 12, cmbMahasiswa.Top - 2),
                .Cursor = Cursors.Hand
            }
            btnCekPlotting.FlatAppearance.BorderSize = 0
            AddHandler btnCekPlotting.Click, Sub()
                                                 Dim frm As New FormMonitoringPlotting()
                                                 frm.ShowDialog(Me)
                                             End Sub
            container.Controls.Add(btnCekPlotting)
            btnCekPlotting.BringToFront()
        Else
            container.Controls("btnCekPlotting").Visible = True
        End If
    End Sub

    Private Sub SetInputReadOnly(ByVal kunci As Boolean)
        Dim semuaAngka As NumericUpDown() = {numLap1, numLap2, numLap3, numPres1, numPres2, numPres3, numPres4, numBim1, numBim2}
        For Each num In semuaAngka
            num.Enabled = Not kunci
        Next
    End Sub

    Private Sub LoadDaftarMahasiswaDospem()
        Dim db As New koneksi()
        Try
            isLoadingData = True
            Using conn As MySqlConnection = db.GetConn()
                conn.Open()
                Dim query As String = "SELECT p.nim, CONCAT(m.nama_lengkap, ' (', p.nim, ')') AS tampilan " &
                                      "FROM pengajuan_pkl p " &
                                      "INNER JOIN mahasiswa m ON m.nim = p.nim " &
                                      "WHERE p.dosbing_terpilih = @nip"
                Using da As New MySqlDataAdapter(query, conn)
                    da.SelectCommand.Parameters.AddWithValue("@nip", koneksi.CurrentUsername)
                    Dim dt As New DataTable()
                    da.Fill(dt)

                    cmbMahasiswa.DataSource = dt
                    cmbMahasiswa.DisplayMember = "tampilan"
                    cmbMahasiswa.ValueMember = "nim"
                End Using
            End Using
            isLoadingData = False

            If cmbMahasiswa.Items.Count > 0 Then
                cmbMahasiswa.SelectedIndex = 0
                btnSimpan.Enabled = True
                Dim nimTerpilih As String = cmbMahasiswa.SelectedValue.ToString()
                LoadProfilMahasiswa(nimTerpilih)
                LoadNilaiF6(nimTerpilih)
            Else
                lblInfoMhs.Text = "Nama / NIM : Belum ada mahasiswa bimbingan"
                lblJudulMhs.Text = "Tempat Magang : -"
                btnSimpan.Enabled = False
            End If
        Catch ex As Exception
            isLoadingData = False
            MessageBox.Show("Gagal memuat daftar mahasiswa: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub cmbMahasiswa_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbMahasiswa.SelectedIndexChanged
        If Not isLoadingData AndAlso cmbMahasiswa.SelectedValue IsNot Nothing Then
            Dim nimTerpilih As String = cmbMahasiswa.SelectedValue.ToString()
            LoadProfilMahasiswa(nimTerpilih)
            LoadNilaiF6(nimTerpilih)
        End If
    End Sub

    Private Sub LoadProfilMahasiswa(ByVal nim As String)
        Dim db As New koneksi()
        Try
            Using conn As MySqlConnection = db.GetConn()
                conn.Open()
                Dim query As String = "SELECT m.nama_lengkap, i.nama_perusahaan " &
                                      "FROM pengajuan_pkl p " &
                                      "INNER JOIN mahasiswa m ON m.nim = p.nim " &
                                      "LEFT JOIN instansi_mitra i ON i.id = p.instansi_id " &
                                      "WHERE p.nim = @nim LIMIT 1"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@nim", nim)
                    Using rd As MySqlDataReader = cmd.ExecuteReader()
                        If rd.Read() Then
                            lblInfoMhs.Text = "Nama / NIM : " & rd("nama_lengkap").ToString() & " (" & nim & ")"
                            lblJudulMhs.Text = "Tempat Magang : " & rd("nama_perusahaan").ToString()
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            lblInfoMhs.Text = "Nama / NIM : " & koneksi.CurrentNama & " (" & nim & ")"
            lblJudulMhs.Text = "Tempat Magang : -"
        End Try
    End Sub

    Private Sub LoadNilaiF6(ByVal nim As String)
        Dim db As New koneksi()
        ResetNilaiDefault()

        Try
            Using conn As MySqlConnection = db.GetConn()
                conn.Open()
                Dim query As String = "SELECT * FROM nilai_f6_dospem WHERE nim = @nim"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@nim", nim)
                    Using rd As MySqlDataReader = cmd.ExecuteReader()
                        If rd.Read() Then
                            numLap1.Value = Convert.ToDecimal(rd("lap_1_kesesuaian"))
                            numLap2.Value = Convert.ToDecimal(rd("lap_2_tatatulis"))
                            numLap3.Value = Convert.ToDecimal(rd("lap_3_format"))

                            numPres1.Value = Convert.ToDecimal(rd("pres_1_praktis"))
                            numPres2.Value = Convert.ToDecimal(rd("pres_2_tanyajawab"))
                            numPres3.Value = Convert.ToDecimal(rd("pres_3_etika"))
                            numPres4.Value = Convert.ToDecimal(rd("pres_4_justifikasi"))

                            numBim1.Value = Convert.ToDecimal(rd("bim_1_frekuensi"))
                            numBim2.Value = Convert.ToDecimal(rd("bim_2_kemajuan"))
                        End If
                    End Using
                End Using
            End Using
            HitungTotalF6()
        Catch ex As Exception
            HitungTotalF6()
        End Try
    End Sub

    Private Sub ResetNilaiDefault()
        Dim semuaAngka As NumericUpDown() = {numLap1, numLap2, numLap3, numPres1, numPres2, numPres3, numPres4, numBim1, numBim2}
        For Each num In semuaAngka
            num.Value = 5
        Next
        HitungTotalF6()
    End Sub

    Private Sub Nilai_ValueChanged(sender As Object, e As EventArgs) Handles _
        numLap1.ValueChanged, numLap2.ValueChanged, numLap3.ValueChanged,
        numPres1.ValueChanged, numPres2.ValueChanged, numPres3.ValueChanged, numPres4.ValueChanged,
        numBim1.ValueChanged, numBim2.ValueChanged

        HitungTotalF6()
    End Sub

    Private Function HitungTotalF6() As Decimal
        Dim total As Decimal = numLap1.Value + numLap2.Value + numLap3.Value +
                               numPres1.Value + numPres2.Value + numPres3.Value + numPres4.Value +
                               numBim1.Value + numBim2.Value
        lblTotalF6.Text = "Total Nilai F6 : " & total.ToString("0")
        Return total
    End Function

    Private Async Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If cmbMahasiswa.SelectedValue Is Nothing Then Exit Sub

        Dim nimTarget As String = cmbMahasiswa.SelectedValue.ToString()
        Dim totalNilai As Decimal = HitungTotalF6()
        Dim skorLap As Double = Convert.ToDouble(numLap1.Value + numLap2.Value + numLap3.Value)
        Dim skorPres As Double = Convert.ToDouble(numPres1.Value + numPres2.Value + numPres3.Value + numPres4.Value)
        Dim skorBim As Double = Convert.ToDouble(numBim1.Value + numBim2.Value)
        Dim db As New koneksi()

        Try
            Using conn As MySqlConnection = db.GetConn()
                conn.Open()

                Dim cekQuery As String = "SELECT COUNT(*) FROM nilai_f6_dospem WHERE nim = @nim"
                Dim sudahAda As Integer = 0
                Using cmdCek As New MySqlCommand(cekQuery, conn)
                    cmdCek.Parameters.AddWithValue("@nim", nimTarget)
                    sudahAda = Convert.ToInt32(cmdCek.ExecuteScalar())
                End Using

                Dim sql As String
                If sudahAda > 0 Then
                    sql = "UPDATE nilai_f6_dospem SET " &
                          "lap_1_kesesuaian=@l1, lap_2_tatatulis=@l2, lap_3_format=@l3, " &
                          "pres_1_praktis=@p1, pres_2_tanyajawab=@p2, pres_3_etika=@p3, pres_4_justifikasi=@p4, " &
                          "bim_1_frekuensi=@b1, bim_2_kemajuan=@b2, total_f6=@total WHERE nim=@nim"
                Else
                    sql = "INSERT INTO nilai_f6_dospem " &
                          "(nim, lap_1_kesesuaian, lap_2_tatatulis, lap_3_format, " &
                          "pres_1_praktis, pres_2_tanyajawab, pres_3_etika, pres_4_justifikasi, " &
                          "bim_1_frekuensi, bim_2_kemajuan, total_f6) VALUES " &
                          "(@nim, @l1, @l2, @l3, @p1, @p2, @p3, @p4, @b1, @b2, @total)"
                End If

                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@nim", nimTarget)
                    cmd.Parameters.AddWithValue("@l1", numLap1.Value)
                    cmd.Parameters.AddWithValue("@l2", numLap2.Value)
                    cmd.Parameters.AddWithValue("@l3", numLap3.Value)
                    cmd.Parameters.AddWithValue("@p1", numPres1.Value)
                    cmd.Parameters.AddWithValue("@p2", numPres2.Value)
                    cmd.Parameters.AddWithValue("@p3", numPres3.Value)
                    cmd.Parameters.AddWithValue("@p4", numPres4.Value)
                    cmd.Parameters.AddWithValue("@b1", numBim1.Value)
                    cmd.Parameters.AddWithValue("@b2", numBim2.Value)
                    cmd.Parameters.AddWithValue("@total", totalNilai)
                    cmd.ExecuteNonQuery()
                End Using

                ' Sinkronisasi ke tabel penilaian_pkl menggunakan Fuzzy Mamdani (jika F5 sudah dinilai)
                Dim qPid As String = "SELECT id FROM pengajuan_pkl WHERE nim = @nim LIMIT 1"
                Dim pid As Object = Nothing
                Using cmdPid As New MySqlCommand(qPid, conn)
                    cmdPid.Parameters.AddWithValue("@nim", nimTarget)
                    pid = cmdPid.ExecuteScalar()
                End Using

                If pid IsNot Nothing Then
                    Dim nilaiAkhirObj As Object = DBNull.Value
                    Dim gradeObj As Object = DBNull.Value
                    Dim statusObj As String = "belum_lengkap"

                    ' Cek apakah F5 sudah ada untuk dihitung dengan fuzzy.py
                    Dim qF5 As String = "SELECT * FROM nilai_f5_industri WHERE nim = @nim LIMIT 1"
                    Dim adaF5 As Boolean = False
                    Dim soft As Double = 0, hard As Double = 0

                    Using cmdF5 As New MySqlCommand(qF5, conn)
                        cmdF5.Parameters.AddWithValue("@nim", nimTarget)
                        Using rdF5 As MySqlDataReader = cmdF5.ExecuteReader()
                            If rdF5.Read() Then
                                adaF5 = True
                                soft = Convert.ToDouble(rdF5("ss_1_komunikasi")) + Convert.ToDouble(rdF5("ss_2_kritis")) + Convert.ToDouble(rdF5("ss_3_tim")) + Convert.ToDouble(rdF5("ss_4_inisiatif")) + Convert.ToDouble(rdF5("ss_5_literasi"))
                                hard = Convert.ToDouble(rdF5("hs_1_deskripsi")) + Convert.ToDouble(rdF5("hs_2_requirement")) + Convert.ToDouble(rdF5("hs_3_desain")) + Convert.ToDouble(rdF5("hs_4_implementasi")) + Convert.ToDouble(rdF5("hs_5_pengujian"))
                            End If
                        End Using
                    End Using

                    If adaF5 Then
                        Dim scriptPath As String = Path.Combine(Application.StartupPath, "fuzzy.py")
                        If File.Exists(scriptPath) Then
                            Dim inv = System.Globalization.CultureInfo.InvariantCulture
                            Dim resFuzzy = Await Cli.Wrap("py") _
                                .WithArguments({scriptPath, soft.ToString(inv), hard.ToString(inv), skorLap.ToString(inv), skorPres.ToString(inv), skorBim.ToString(inv)}) _
                                .WithValidation(CommandResultValidation.None) _
                                .ExecuteBufferedAsync()

                            If String.IsNullOrEmpty(resFuzzy.StandardError) AndAlso Not String.IsNullOrEmpty(resFuzzy.StandardOutput.Trim()) Then
                                Dim json As JObject = JObject.Parse(resFuzzy.StandardOutput.Trim())
                                nilaiAkhirObj = json("nilai_akhir").Value(Of Double)()
                                gradeObj = json("grade").Value(Of String)()
                                statusObj = If(json("status").Value(Of String)() = "LULUS", "lulus", "tidak_lulus")
                            End If
                        End If
                    End If

                    Dim qSync As String =
                        "INSERT INTO penilaian_pkl (pengajuan_id, nip, skor_laporan, skor_presentasi, skor_bimbingan, rata_rata_kampus, nilai_akhir_angka, nilai_akhir_huruf, status_kelulusan, created_at, updated_at) " &
                        "VALUES (@pid, @nip, @lap, @pres, @bim, @totF6, @na, @nh, @st, NOW(), NOW()) " &
                        "ON DUPLICATE KEY UPDATE " &
                        "nip = @nip, skor_laporan = @lap, skor_presentasi = @pres, skor_bimbingan = @bim, rata_rata_kampus = @totF6, " &
                        "nilai_akhir_angka = @na, nilai_akhir_huruf = @nh, status_kelulusan = @st, updated_at = NOW()"

                    Using cmdSync As New MySqlCommand(qSync, conn)
                        cmdSync.Parameters.AddWithValue("@pid", pid)
                        cmdSync.Parameters.AddWithValue("@nip", koneksi.CurrentUsername)
                        cmdSync.Parameters.AddWithValue("@lap", skorLap)
                        cmdSync.Parameters.AddWithValue("@pres", skorPres)
                        cmdSync.Parameters.AddWithValue("@bim", skorBim)
                        cmdSync.Parameters.AddWithValue("@totF6", totalNilai)
                        cmdSync.Parameters.AddWithValue("@na", nilaiAkhirObj)
                        cmdSync.Parameters.AddWithValue("@nh", gradeObj)
                        cmdSync.Parameters.AddWithValue("@st", statusObj)
                        cmdSync.ExecuteNonQuery()
                    End Using
                End If
            End Using

            MessageBox.Show("Penilaian Dosen Pembimbing (F6) berhasil disimpan & disinkronkan dengan Fuzzy Mamdani!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan nilai F6: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnKembali_Click(sender As Object, e As EventArgs) Handles btnKembali.Click
        If koneksi.CurrentRole = "mahasiswa" Then
            Me.Close()
            FormMenuMahasiswa.Show()
        Else
            koneksi.CurrentUsername = ""
            koneksi.CurrentNama = ""
            koneksi.CurrentRole = ""
            Me.Close()
            Form1.Show()
        End If
    End Sub

    Private Sub grpPresentasi_Enter(sender As Object, e As EventArgs) Handles grpPresentasi.Enter

    End Sub

    Private Sub btnCekPlotting_Click(sender As Object, e As EventArgs) Handles btnCekPlotting.Click
        Dim frm As New FormMonitoringPlotting()
        frm.ShowDialog(Me)
    End Sub
End Class