Imports System.IO
Imports MySql.Data.MySqlClient
Imports CliWrap
Imports CliWrap.Buffered
Imports Newtonsoft.Json.Linq

Public Class FormF5

    Private isLoadingData As Boolean = False

    Private Sub FormF5_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        UIHelper.TerapkanTemaSIMPKL(Me, "SIM-PKL PNJ  |  Form F5 Penilaian Industri")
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
            LoadNilaiF5(koneksi.CurrentUsername)

        ElseIf koneksi.CurrentRole = "industri" OrElse koneksi.CurrentRole = "pembimbing_industri" Then
            lblPilihMhs.Visible = True
            cmbMahasiswa.Visible = True
            btnSimpan.Visible = True
            btnKembali.Text = "Logout"
            SetInputReadOnly(False)

            TampilkanTombolCekPlotting()
            LoadDaftarMahasiswaIndustri()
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
        Dim semuaAngka As NumericUpDown() = {numSS1, numSS2, numSS3, numSS4, numSS5, numHS1, numHS2, numHS3, numHS4, numHS5}
        For Each num In semuaAngka
            num.Enabled = Not kunci
        Next

        txtSaran1.ReadOnly = kunci
        txtSaran2.ReadOnly = kunci
        txtSaran3.ReadOnly = kunci
    End Sub

    Private Sub LoadDaftarMahasiswaIndustri()
        Dim db As New koneksi()
        Try
            isLoadingData = True
            Using conn As MySqlConnection = db.GetConn()
                conn.Open()
                Dim query As String = "SELECT DISTINCT p.nim, CONCAT(m.nama_lengkap, ' (', p.nim, ')') AS tampilan " &
                                      "FROM pengajuan_pkl p " &
                                      "INNER JOIN mahasiswa m ON m.nim = p.nim " &
                                      "INNER JOIN pembimbing_industri pi ON (pi.id = p.pembimbing_industri_id OR pi.instansi_id = p.instansi_id) " &
                                      "INNER JOIN users u ON u.id = pi.user_id " &
                                      "WHERE u.email = @loginUser OR CAST(pi.id AS CHAR) = @loginUser"
                Using da As New MySqlDataAdapter(query, conn)
                    da.SelectCommand.Parameters.AddWithValue("@loginUser", koneksi.CurrentUsername)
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
                LoadNilaiF5(nimTerpilih)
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
            LoadNilaiF5(nimTerpilih)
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

    Private Sub LoadNilaiF5(ByVal nim As String)
        Dim db As New koneksi()
        ResetNilaiDefault()

        Try
            Using conn As MySqlConnection = db.GetConn()
                conn.Open()
                Dim query As String = "SELECT * FROM nilai_f5_industri WHERE nim = @nim"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@nim", nim)
                    Using rd As MySqlDataReader = cmd.ExecuteReader()
                        If rd.Read() Then
                            numSS1.Value = Convert.ToDecimal(rd("ss_1_komunikasi"))
                            numSS2.Value = Convert.ToDecimal(rd("ss_2_kritis"))
                            numSS3.Value = Convert.ToDecimal(rd("ss_3_tim"))
                            numSS4.Value = Convert.ToDecimal(rd("ss_4_inisiatif"))
                            numSS5.Value = Convert.ToDecimal(rd("ss_5_literasi"))

                            numHS1.Value = Convert.ToDecimal(rd("hs_1_deskripsi"))
                            numHS2.Value = Convert.ToDecimal(rd("hs_2_requirement"))
                            numHS3.Value = Convert.ToDecimal(rd("hs_3_desain"))
                            numHS4.Value = Convert.ToDecimal(rd("hs_4_implementasi"))
                            numHS5.Value = Convert.ToDecimal(rd("hs_5_pengujian"))

                            txtSaran1.Text = rd("saran_1").ToString()
                            txtSaran2.Text = rd("saran_2").ToString()
                            txtSaran3.Text = rd("saran_3").ToString()
                        End If
                    End Using
                End Using
            End Using
            HitungTotalF5()
        Catch ex As Exception
            HitungTotalF5()
        End Try
    End Sub

    Private Sub ResetNilaiDefault()
        Dim semuaAngka As NumericUpDown() = {numSS1, numSS2, numSS3, numSS4, numSS5, numHS1, numHS2, numHS3, numHS4, numHS5}
        For Each num In semuaAngka
            num.Value = 5
        Next
        txtSaran1.Clear()
        txtSaran2.Clear()
        txtSaran3.Clear()
        HitungTotalF5()
    End Sub

    Private Sub Nilai_ValueChanged(sender As Object, e As EventArgs) Handles _
        numSS1.ValueChanged, numSS2.ValueChanged, numSS3.ValueChanged, numSS4.ValueChanged, numSS5.ValueChanged,
        numHS1.ValueChanged, numHS2.ValueChanged, numHS3.ValueChanged, numHS4.ValueChanged, numHS5.ValueChanged

        HitungTotalF5()
    End Sub

    Private Function HitungTotalF5() As Decimal
        Dim total As Decimal = numSS1.Value + numSS2.Value + numSS3.Value + numSS4.Value + numSS5.Value +
                               numHS1.Value + numHS2.Value + numHS3.Value + numHS4.Value + numHS5.Value
        lblTotalF5.Text = "Total Nilai F5 : " & total.ToString("0")
        Return total
    End Function

    Private Async Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If cmbMahasiswa.SelectedValue Is Nothing Then Exit Sub

        Dim nimTarget As String = cmbMahasiswa.SelectedValue.ToString()
        Dim totalNilai As Decimal = HitungTotalF5()
        Dim skorSS As Double = Convert.ToDouble(numSS1.Value + numSS2.Value + numSS3.Value + numSS4.Value + numSS5.Value)
        Dim skorHS As Double = Convert.ToDouble(numHS1.Value + numHS2.Value + numHS3.Value + numHS4.Value + numHS5.Value)
        Dim db As New koneksi()

        Try
            Using conn As MySqlConnection = db.GetConn()
                conn.Open()

                Dim cekQuery As String = "SELECT COUNT(*) FROM nilai_f5_industri WHERE nim = @nim"
                Dim sudahAda As Integer = 0
                Using cmdCek As New MySqlCommand(cekQuery, conn)
                    cmdCek.Parameters.AddWithValue("@nim", nimTarget)
                    sudahAda = Convert.ToInt32(cmdCek.ExecuteScalar())
                End Using

                Dim sql As String
                If sudahAda > 0 Then
                    sql = "UPDATE nilai_f5_industri SET " &
                          "ss_1_komunikasi=@ss1, ss_2_kritis=@ss2, ss_3_tim=@ss3, ss_4_inisiatif=@ss4, ss_5_literasi=@ss5, " &
                          "hs_1_deskripsi=@hs1, hs_2_requirement=@hs2, hs_3_desain=@hs3, hs_4_implementasi=@hs4, hs_5_pengujian=@hs5, " &
                          "total_f5=@total, saran_1=@s1, saran_2=@s2, saran_3=@s3 WHERE nim=@nim"
                Else
                    sql = "INSERT INTO nilai_f5_industri " &
                          "(nim, ss_1_komunikasi, ss_2_kritis, ss_3_tim, ss_4_inisiatif, ss_5_literasi, " &
                          "hs_1_deskripsi, hs_2_requirement, hs_3_desain, hs_4_implementasi, hs_5_pengujian, " &
                          "total_f5, saran_1, saran_2, saran_3) VALUES " &
                          "(@nim, @ss1, @ss2, @ss3, @ss4, @ss5, @hs1, @hs2, @hs3, @hs4, @hs5, @total, @s1, @s2, @s3)"
                End If

                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@nim", nimTarget)
                    cmd.Parameters.AddWithValue("@ss1", numSS1.Value)
                    cmd.Parameters.AddWithValue("@ss2", numSS2.Value)
                    cmd.Parameters.AddWithValue("@ss3", numSS3.Value)
                    cmd.Parameters.AddWithValue("@ss4", numSS4.Value)
                    cmd.Parameters.AddWithValue("@ss5", numSS5.Value)
                    cmd.Parameters.AddWithValue("@hs1", numHS1.Value)
                    cmd.Parameters.AddWithValue("@hs2", numHS2.Value)
                    cmd.Parameters.AddWithValue("@hs3", numHS3.Value)
                    cmd.Parameters.AddWithValue("@hs4", numHS4.Value)
                    cmd.Parameters.AddWithValue("@hs5", numHS5.Value)
                    cmd.Parameters.AddWithValue("@total", totalNilai)
                    cmd.Parameters.AddWithValue("@s1", txtSaran1.Text.Trim())
                    cmd.Parameters.AddWithValue("@s2", txtSaran2.Text.Trim())
                    cmd.Parameters.AddWithValue("@s3", txtSaran3.Text.Trim())
                    cmd.ExecuteNonQuery()
                End Using

                ' Ambil ID integer pembimbing_industri dari email yang login
                Dim pembimbingIndIdObj As Object = DBNull.Value
                Dim qIndId As String = "SELECT pi.id FROM pembimbing_industri pi INNER JOIN users u ON u.id = pi.user_id WHERE u.email = @loginUser OR CAST(pi.id AS CHAR) = @loginUser LIMIT 1"
                Using cmdInd As New MySqlCommand(qIndId, conn)
                    cmdInd.Parameters.AddWithValue("@loginUser", koneksi.CurrentUsername)
                    Dim resInd = cmdInd.ExecuteScalar()
                    If resInd IsNot Nothing AndAlso resInd IsNot DBNull.Value Then
                        pembimbingIndIdObj = Convert.ToInt32(resInd)
                    End If
                End Using

                ' Sinkronisasi ke tabel penilaian_pkl menggunakan Fuzzy Mamdani (jika F6 sudah dinilai)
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

                    ' Cek apakah F6 sudah ada untuk dihitung dengan fuzzy.py
                    Dim qF6 As String = "SELECT * FROM nilai_f6_dospem WHERE nim = @nim LIMIT 1"
                    Dim adaF6 As Boolean = False
                    Dim lap As Double = 0, pres As Double = 0, bimb As Double = 0

                    Using cmdF6 As New MySqlCommand(qF6, conn)
                        cmdF6.Parameters.AddWithValue("@nim", nimTarget)
                        Using rdF6 As MySqlDataReader = cmdF6.ExecuteReader()
                            If rdF6.Read() Then
                                adaF6 = True
                                lap = Convert.ToDouble(rdF6("lap_1_kesesuaian")) + Convert.ToDouble(rdF6("lap_2_tatatulis")) + Convert.ToDouble(rdF6("lap_3_format"))
                                pres = Convert.ToDouble(rdF6("pres_1_praktis")) + Convert.ToDouble(rdF6("pres_2_tanyajawab")) + Convert.ToDouble(rdF6("pres_3_etika")) + Convert.ToDouble(rdF6("pres_4_justifikasi"))
                                bimb = Convert.ToDouble(rdF6("bim_1_frekuensi")) + Convert.ToDouble(rdF6("bim_2_kemajuan"))
                            End If
                        End Using
                    End Using

                    If adaF6 Then
                        Dim scriptPath As String = Path.Combine(Application.StartupPath, "fuzzy.py")
                        If File.Exists(scriptPath) Then
                            Dim inv = System.Globalization.CultureInfo.InvariantCulture
                            Dim resFuzzy = Await Cli.Wrap("py") _
                                .WithArguments({scriptPath, skorSS.ToString(inv), skorHS.ToString(inv), lap.ToString(inv), pres.ToString(inv), bimb.ToString(inv)}) _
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
                        "INSERT INTO penilaian_pkl (pengajuan_id, pembimbing_industri_id, skor_softskill, skor_hardskill, rata_rata_industri, nilai_akhir_angka, nilai_akhir_huruf, status_kelulusan, created_at, updated_at) " &
                        "VALUES (@pid, @idInd, @ss, @hs, @totF5, @na, @nh, @st, NOW(), NOW()) " &
                        "ON DUPLICATE KEY UPDATE " &
                        "pembimbing_industri_id = @idInd, skor_softskill = @ss, skor_hardskill = @hs, rata_rata_industri = @totF5, " &
                        "nilai_akhir_angka = @na, nilai_akhir_huruf = @nh, status_kelulusan = @st, updated_at = NOW()"

                    Using cmdSync As New MySqlCommand(qSync, conn)
                        cmdSync.Parameters.AddWithValue("@pid", pid)
                        cmdSync.Parameters.AddWithValue("@idInd", pembimbingIndIdObj)
                        cmdSync.Parameters.AddWithValue("@ss", skorSS)
                        cmdSync.Parameters.AddWithValue("@hs", skorHS)
                        cmdSync.Parameters.AddWithValue("@totF5", totalNilai)
                        cmdSync.Parameters.AddWithValue("@na", nilaiAkhirObj)
                        cmdSync.Parameters.AddWithValue("@nh", gradeObj)
                        cmdSync.Parameters.AddWithValue("@st", statusObj)
                        cmdSync.ExecuteNonQuery()
                    End Using
                End If
            End Using

            MessageBox.Show("Penilaian Industri (F5) berhasil disimpan & disinkronkan dengan Fuzzy Mamdani!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan nilai F5: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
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

    Private Sub btnCekPlotting_Click(sender As Object, e As EventArgs) Handles btnCekPlotting.Click
        Dim frm As New FormMonitoringPlotting()
        frm.ShowDialog(Me)
    End Sub
End Class