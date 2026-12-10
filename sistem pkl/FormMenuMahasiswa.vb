Imports System.IO
Imports MySql.Data.MySqlClient
Imports CliWrap
Imports CliWrap.Buffered
Imports Newtonsoft.Json.Linq

Public Class FormMenuMahasiswa

    Private detailFuzzyInfo As String = ""

    Private Async Sub FormMenuMahasiswa_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        UIHelper.TerapkanTemaSIMPKL(Me, "SIM-PKL PNJ  |  Dashboard Mahasiswa")
        lblNamaNim.Text = koneksi.CurrentNama & " (" & koneksi.CurrentUsername & ")"
        lblNilaiAkhir.Cursor = Cursors.Hand
        Await LoadDataMahasiswaAsync()
    End Sub

    Private Async Sub FormMenuMahasiswa_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged
        If Me.Visible AndAlso Not String.IsNullOrEmpty(koneksi.CurrentUsername) Then
            lblNamaNim.Text = koneksi.CurrentNama & " (" & koneksi.CurrentUsername & ")"
            Await LoadDataMahasiswaAsync()
        End If
    End Sub

    Private Async Function LoadDataMahasiswaAsync() As Task
        Dim db As New koneksi()
        Dim nilaiF5 As Double = 0
        Dim nilaiF6 As Double = 0
        Dim softSkill As Double = 0
        Dim hardSkill As Double = 0
        Dim pelaporan As Double = 0
        Dim presentasi As Double = 0
        Dim bimbingan As Double = 0
        Dim adaF5 As Boolean = False
        Dim adaF6 As Boolean = False
        detailFuzzyInfo = ""

        Using conn As MySqlConnection = db.GetConn()
            Try
                conn.Open()
            Catch ex As Exception
                lblJudul.Text = "Tempat Magang: Gagal terhubung ke database"
                lblNilaiAkhir.Text = "Nilai Akhir : Menunggu Penilaian Lengkap"
                Exit Function
            End Try

            ' 1. Ambil info tempat magang & dosen pembimbing
            Try
                Dim qMhs As String =
                    "SELECT i.nama_perusahaan, d.nama_lengkap AS nama_dospem " &
                    "FROM pengajuan_pkl p " &
                    "LEFT JOIN instansi_mitra i ON i.id = p.instansi_id " &
                    "LEFT JOIN dosen d ON d.nip = p.dosbing_terpilih " &
                    "WHERE p.nim = @nim ORDER BY p.id DESC LIMIT 1"

                Using cmdMhs As New MySqlCommand(qMhs, conn)
                    cmdMhs.Parameters.AddWithValue("@nim", koneksi.CurrentUsername)
                    Using rd As MySqlDataReader = cmdMhs.ExecuteReader()
                        If rd.Read() Then
                            Dim perusahaan As String = If(IsDBNull(rd("nama_perusahaan")), "-", rd("nama_perusahaan").ToString())
                            Dim dospem As String = If(IsDBNull(rd("nama_dospem")), "Belum ditentukan", rd("nama_dospem").ToString())
                            lblJudul.Text = "Tempat Magang: " & perusahaan & "  |  Dospem: " & dospem
                        Else
                            lblJudul.Text = "Tempat Magang: (Belum terdaftar di pengajuan PKL)"
                        End If
                    End Using
                End Using
            Catch ex As Exception
                lblJudul.Text = "Tempat Magang: -"
            End Try

            ' 2. Ambil rincian nilai F5 (Industri - 60%) langsung dari kolom asli
            Try
                Dim qF5 As String = "SELECT * FROM nilai_f5_industri WHERE nim = @nim LIMIT 1"
                Using cmdF5 As New MySqlCommand(qF5, conn)
                    cmdF5.Parameters.AddWithValue("@nim", koneksi.CurrentUsername)
                    Using rdF5 As MySqlDataReader = cmdF5.ExecuteReader()
                        If rdF5.Read() Then
                            nilaiF5 = Convert.ToDouble(rdF5("total_f5"))
                            softSkill = Convert.ToDouble(rdF5("ss_1_komunikasi")) + Convert.ToDouble(rdF5("ss_2_kritis")) +
                                        Convert.ToDouble(rdF5("ss_3_tim")) + Convert.ToDouble(rdF5("ss_4_inisiatif")) +
                                        Convert.ToDouble(rdF5("ss_5_literasi"))
                            hardSkill = Convert.ToDouble(rdF5("hs_1_deskripsi")) + Convert.ToDouble(rdF5("hs_2_requirement")) +
                                        Convert.ToDouble(rdF5("hs_3_desain")) + Convert.ToDouble(rdF5("hs_4_implementasi")) +
                                        Convert.ToDouble(rdF5("hs_5_pengujian"))
                            adaF5 = True
                            lblStatusF5.Text = "F5 (Industri - 60%) : " & nilaiF5.ToString("0.0")
                        Else
                            lblStatusF5.Text = "F5 (Industri - 60%) : Belum Dinilai"
                        End If
                    End Using
                End Using
            Catch ex As Exception
                lblStatusF5.Text = "F5 (Industri - 60%) : Belum Dinilai"
            End Try

            ' 3. Ambil rincian nilai F6 (Dospem - 40%) langsung dari kolom asli
            Try
                Dim qF6 As String = "SELECT * FROM nilai_f6_dospem WHERE nim = @nim LIMIT 1"
                Using cmdF6 As New MySqlCommand(qF6, conn)
                    cmdF6.Parameters.AddWithValue("@nim", koneksi.CurrentUsername)
                    Using rdF6 As MySqlDataReader = cmdF6.ExecuteReader()
                        If rdF6.Read() Then
                            nilaiF6 = Convert.ToDouble(rdF6("total_f6"))
                            pelaporan = Convert.ToDouble(rdF6("lap_1_kesesuaian")) + Convert.ToDouble(rdF6("lap_2_tatatulis")) +
                                        Convert.ToDouble(rdF6("lap_3_format"))
                            presentasi = Convert.ToDouble(rdF6("pres_1_praktis")) + Convert.ToDouble(rdF6("pres_2_tanyajawab")) +
                                         Convert.ToDouble(rdF6("pres_3_etika")) + Convert.ToDouble(rdF6("pres_4_justifikasi"))
                            bimbingan = Convert.ToDouble(rdF6("bim_1_frekuensi")) + Convert.ToDouble(rdF6("bim_2_kemajuan"))
                            adaF6 = True
                            lblStatusF6.Text = "F6 (Dospem - 40%)   : " & nilaiF6.ToString("0.0")
                        Else
                            lblStatusF6.Text = "F6 (Dospem - 40%)   : Belum Dinilai"
                        End If
                    End Using
                End Using
            Catch ex As Exception
                lblStatusF6.Text = "F6 (Dospem - 40%)   : Belum Dinilai"
            End Try
        End Using

        ' 4. Hitung Nilai Akhir via Python Fuzzy Mamdani (5 argumen sub-kriteria asli)
        If adaF5 AndAlso adaF6 Then
            Await HitungNilaiAkhirFuzzyAsync(nilaiF5, nilaiF6, softSkill, hardSkill, pelaporan, presentasi, bimbingan)
        Else
            lblNilaiAkhir.Text = "Nilai Akhir : Menunggu Penilaian Lengkap"
        End If
    End Function

    Private Async Function HitungNilaiAkhirFuzzyAsync(
        ByVal f5 As Double, ByVal f6 As Double,
        ByVal soft As Double, ByVal hard As Double,
        ByVal lap As Double, ByVal pres As Double, ByVal bimb As Double) As Task

        Try
            Dim scriptPath As String = Path.Combine(Application.StartupPath, "fuzzy.py")
            If Not File.Exists(scriptPath) Then
                lblNilaiAkhir.Text = "Nilai Akhir : File fuzzy.py tidak ditemukan"
                Exit Function
            End If

            lblNilaiAkhir.Text = "Nilai Akhir : Memproses Fuzzy Mamdani..."

            Dim invCulture = System.Globalization.CultureInfo.InvariantCulture
            Dim result = Await Cli.Wrap("py") _
                .WithArguments({
                    scriptPath,
                    soft.ToString(invCulture),
                    hard.ToString(invCulture),
                    lap.ToString(invCulture),
                    pres.ToString(invCulture),
                    bimb.ToString(invCulture)
                }) _
                .WithValidation(CommandResultValidation.None) _
                .ExecuteBufferedAsync()

            If Not String.IsNullOrEmpty(result.StandardError) Then
                MessageBox.Show("Python Fuzzy Error: " & result.StandardError, "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                lblNilaiAkhir.Text = "Nilai Akhir : Error Perhitungan Fuzzy"
                Exit Function
            End If

            Dim jsonOutput As String = result.StandardOutput.Trim()
            If Not String.IsNullOrEmpty(jsonOutput) Then
                Dim json As JObject = JObject.Parse(jsonOutput)
                Dim nilaiAkhir As Double = json("nilai_akhir").Value(Of Double)()
                Dim grade As String = json("grade").Value(Of String)()
                Dim status As String = json("status").Value(Of String)()

                lblNilaiAkhir.Text = "Nilai Akhir (Mamdani) : " & nilaiAkhir.ToString("0.00") & " (" & grade & ") - " & status & "  [Klik detail]"

                Dim rulesF5Text As String = If(json("rules_f5") IsNot Nothing, json("rules_f5").ToString().Replace(vbLf, vbCrLf), "-")
                Dim rulesF6Text As String = If(json("rules_f6") IsNot Nothing, json("rules_f6").ToString().Replace(vbLf, vbCrLf), "-")

                If json("fuzzifikasi_f5") IsNot Nothing AndAlso json("fuzzifikasi_f6") IsNot Nothing Then
                    detailFuzzyInfo =
                        "=== RINCIAN PERHITUNGAN FUZZY MAMDANI ===" & vbCrLf & vbCrLf &
                        "Input Sub-Kriteria:" & vbCrLf &
                        "• F5 (Industri) : Soft Skill = " & soft.ToString("0.0") & " | Hard Skill = " & hard.ToString("0.0") & " (Total Mentah: " & f5.ToString("0.00") & ")" & vbCrLf &
                        "• F6 (Dospem)   : Laporan = " & lap.ToString("0.0") & " | Presentasi = " & pres.ToString("0.0") & " | Bimbingan = " & bimb.ToString("0.0") & " (Total Mentah: " & f6.ToString("0.00") & ")" & vbCrLf & vbCrLf &
                        "1. Evaluasi 9 Aturan F5 (Industri):" & vbCrLf &
                        rulesF5Text & vbCrLf &
                        "-> Agregasi MAX: Rendah = " & json("fuzzifikasi_f5")("kurang").ToString() &
                        " | Tinggi = " & json("fuzzifikasi_f5")("baik").ToString() &
                        " | Defuzzifikasi F5 = " & json("fuzzifikasi_f5")("cukup").ToString() & vbCrLf & vbCrLf &
                        "2. Evaluasi 27 Aturan F6 (Dospem):" & vbCrLf &
                        rulesF6Text & vbCrLf &
                        "-> Agregasi MAX: Rendah = " & json("fuzzifikasi_f6")("kurang").ToString() &
                        " | Tinggi = " & json("fuzzifikasi_f6")("baik").ToString() &
                        " | Defuzzifikasi F6 = " & json("fuzzifikasi_f6")("cukup").ToString() & vbCrLf & vbCrLf &
                        "3. Penggabungan Bobot Akhir (60% F5 + 40% F6):" & vbCrLf &
                        "• Nilai Akhir : " & nilaiAkhir.ToString("0.00") & " (" & grade & ")" & vbCrLf &
                        "• Status      : " & status
                End If

                ' Sinkronkan nilai akhir Fuzzy Mamdani ke tabel penilaian_pkl (Website Laravel)
                Dim db As New koneksi()
                Using conn As MySqlConnection = db.GetConn()
                    conn.Open()
                    Dim statusDb As String = If(status = "LULUS", "lulus", "tidak_lulus")
                    Dim qSync As String =
                        "INSERT INTO penilaian_pkl (pengajuan_id, nilai_akhir_angka, nilai_akhir_huruf, status_kelulusan, created_at, updated_at) " &
                        "SELECT id, @na, @nh, @st, NOW(), NOW() FROM pengajuan_pkl WHERE nim = @nim ORDER BY id DESC LIMIT 1 " &
                        "ON DUPLICATE KEY UPDATE " &
                        "nilai_akhir_angka = VALUES(nilai_akhir_angka), " &
                        "nilai_akhir_huruf = VALUES(nilai_akhir_huruf), " &
                        "status_kelulusan = VALUES(status_kelulusan), " &
                        "updated_at = NOW()"

                    Using cmd As New MySqlCommand(qSync, conn)
                        cmd.Parameters.AddWithValue("@na", nilaiAkhir)
                        cmd.Parameters.AddWithValue("@nh", grade)
                        cmd.Parameters.AddWithValue("@st", statusDb)
                        cmd.Parameters.AddWithValue("@nim", koneksi.CurrentUsername)
                        cmd.ExecuteNonQuery()
                    End Using
                End Using
            End If
        Catch ex As Exception
            MessageBox.Show("Gagal menjalankan fuzzy.py: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Private Sub lblNilaiAkhir_Click(sender As Object, e As EventArgs) Handles lblNilaiAkhir.Click
        If Not String.IsNullOrEmpty(detailFuzzyInfo) Then
            MessageBox.Show(detailFuzzyInfo, "Detail Fuzzifikasi & Defuzzifikasi Mamdani", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnF5_Click(sender As Object, e As EventArgs) Handles btnF5.Click
        Me.Hide()
        FormF5.Show()
    End Sub

    Private Sub btnF6_Click(sender As Object, e As EventArgs) Handles btnF6.Click
        Me.Hide()
        FormF6.Show()
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        koneksi.CurrentUsername = ""
        koneksi.CurrentNama = ""
        koneksi.CurrentRole = ""
        Me.Close()
        Form1.Show()
    End Sub

End Class