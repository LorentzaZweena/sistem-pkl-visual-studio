Imports MySql.Data.MySqlClient

Public Class FormMonitoringPlotting
    Inherits Form

    Private rbSemua As New RadioButton()
    Private rbBimbinganSaya As New RadioButton()
    Private rbSudahAda As New RadioButton()
    Private rbBelumAda As New RadioButton()
    Private txtCari As New TextBox()
    Private dgvPlotting As New DataGridView()
    Private lblRingkasan As New Label()

    Public Sub New()
        InisialisasiTampilan()
        MuatDataPlotting()
    End Sub

    Private Sub InisialisasiTampilan()
        Me.Text = "Monitoring Data Plotting Pembimbing PKL"
        Me.AutoScaleMode = AutoScaleMode.None
        Me.Size = New Size(1280, 660)
        Me.MinimumSize = New Size(1050, 520)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Color.FromArgb(245, 247, 250)
        Me.Font = New Font("Segoe UI", 9.5F)

        ' 1. Header Atas
        Dim pnlHeader As New Panel() With {
            .Dock = DockStyle.Top,
            .Height = 72,
            .Padding = New Padding(20, 12, 20, 6),
            .BackColor = Color.White
        }

        Dim lblJudul As New Label() With {
            .Text = "Daftar Plotting Pembimbing Kampus & Industri (Semua Mahasiswa)",
            .Font = New Font("Segoe UI", 13.5F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(30, 41, 59),
            .Dock = DockStyle.Top,
            .Height = 30
        }

        Dim lblSub As New Label() With {
            .Text = "Akun aktif: " & koneksi.CurrentNama & " (" & koneksi.CurrentRole.ToUpper() & ")  |  Mode lihat semua data (input nilai tetap khusus mahasiswa bimbingan Anda).",
            .ForeColor = Color.FromArgb(71, 85, 105),
            .Dock = DockStyle.Top,
            .Height = 22
        }

        pnlHeader.Controls.Add(lblSub)
        pnlHeader.Controls.Add(lblJudul)

        ' 2. Baris Filter & Pencarian (FlowLayoutPanel agar tidak pernah bertabrakan)
        Dim pnlFilter As New FlowLayoutPanel() With {
            .Dock = DockStyle.Top,
            .Height = 48,
            .Padding = New Padding(18, 10, 18, 6),
            .WrapContents = False,
            .BackColor = Color.FromArgb(245, 247, 250)
        }

        rbSemua.Text = "Semua Mahasiswa"
        rbSemua.AutoSize = True
        rbSemua.Checked = True
        rbSemua.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        rbSemua.Margin = New Padding(0, 3, 18, 0)

        rbBimbinganSaya.Text = "Bimbingan Saya"
        rbBimbinganSaya.AutoSize = True
        rbBimbinganSaya.Margin = New Padding(0, 3, 18, 0)

        rbSudahAda.Text = "Sudah Ada Pembimbing"
        rbSudahAda.AutoSize = True
        rbSudahAda.Margin = New Padding(0, 3, 18, 0)

        rbBelumAda.Text = "Belum Ada Pembimbing"
        rbBelumAda.AutoSize = True
        rbBelumAda.Margin = New Padding(0, 3, 25, 0)

        Dim lblCari As New Label() With {
            .Text = "Cari NIM / Nama / Dosen / PT:",
            .AutoSize = True,
            .Margin = New Padding(0, 5, 8, 0)
        }

        txtCari.Size = New Size(230, 26)
        txtCari.Margin = New Padding(0, 1, 0, 0)

        pnlFilter.Controls.AddRange({rbSemua, rbBimbinganSaya, rbSudahAda, rbBelumAda, lblCari, txtCari})

        ' 3. Footer Bawah
        Dim pnlFooter As New Panel() With {
            .Dock = DockStyle.Bottom,
            .Height = 54,
            .BackColor = Color.FromArgb(245, 247, 250)
        }

        lblRingkasan.Location = New Point(20, 17)
        lblRingkasan.AutoSize = True
        lblRingkasan.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        lblRingkasan.ForeColor = Color.FromArgb(30, 64, 175)

        Dim btnTutup As New Button() With {
            .Text = "Tutup",
            .Size = New Size(120, 34),
            .Location = New Point(pnlFooter.Width - 140, 10),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
            .BackColor = Color.FromArgb(71, 85, 105),
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand
        }
        btnTutup.FlatAppearance.BorderSize = 0
        AddHandler btnTutup.Click, Sub() Me.Close()

        pnlFooter.Controls.Add(lblRingkasan)
        pnlFooter.Controls.Add(btnTutup)

        ' 4. Tabel Utama (Tengah)
        Dim pnlGrid As New Panel() With {
            .Dock = DockStyle.Fill,
            .Padding = New Padding(20, 4, 20, 6)
        }

        With dgvPlotting
            .Dock = DockStyle.Fill
            .ReadOnly = True
            .AllowUserToAddRows = False
            .AllowUserToDeleteRows = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            .BackgroundColor = Color.White
            .BorderStyle = BorderStyle.FixedSingle
            .RowHeadersVisible = False
            .ColumnHeadersHeight = 36
            .ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
            .EnableHeadersVisualStyles = False
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            .ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
            .RowTemplate.Height = 30
            .AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252)
        End With

        pnlGrid.Controls.Add(dgvPlotting)

        ' Event Filter & Pencarian
        AddHandler rbSemua.CheckedChanged, Sub() If rbSemua.Checked Then MuatDataPlotting()
        AddHandler rbBimbinganSaya.CheckedChanged, Sub() If rbBimbinganSaya.Checked Then MuatDataPlotting()
        AddHandler rbSudahAda.CheckedChanged, Sub() If rbSudahAda.Checked Then MuatDataPlotting()
        AddHandler rbBelumAda.CheckedChanged, Sub() If rbBelumAda.Checked Then MuatDataPlotting()
        AddHandler txtCari.TextChanged, Sub() MuatDataPlotting()

        ' Urutan penambahan Dock agar layout rapi
        Me.Controls.Add(pnlGrid)
        Me.Controls.Add(pnlFilter)
        Me.Controls.Add(pnlHeader)
        Me.Controls.Add(pnlFooter)
    End Sub

    Private Sub MuatDataPlotting()
        Dim db As New koneksi()
        Try
            Using conn As MySqlConnection = db.GetConn()
                conn.Open()

                Dim sql As String =
                    "SELECT m.nim AS `NIM`, " &
                    "m.nama_lengkap AS `Nama Mahasiswa`, " &
                    "CONCAT(m.prodi, ' - ', m.kelas) AS `Kelas`, " &
                    "COALESCE(d.nama_lengkap, 'Belum Ada') AS `Dosen Pembimbing`, " &
                    "COALESCE(i.nama_perusahaan, '-') AS `Instansi / PT`, " &
                    "COALESCE(pi.nama_lengkap, 'Belum Ada') AS `Pembimbing Industri`, " &
                    "CASE WHEN p.dosbing_terpilih IS NOT NULL AND p.pembimbing_industri_id IS NOT NULL " &
                    "     THEN 'Sudah Lengkap' ELSE 'Belum Ada Pembimbing' END AS `Status Plotting`, " &
                    "CASE " &
                    "  WHEN pn.status_kelulusan = 'lulus' THEN CONCAT('Lulus (', pn.nilai_akhir_angka, ' / ', pn.nilai_akhir_huruf, ')') " &
                    "  WHEN pn.status_kelulusan = 'tidak_lulus' THEN CONCAT('Tidak Lulus (', pn.nilai_akhir_angka, ' / ', pn.nilai_akhir_huruf, ')') " &
                    "  WHEN pn.id IS NOT NULL THEN 'Sebagian Dinilai' " &
                    "  ELSE 'Belum Dinilai' " &
                    "END AS `Status Nilai` " &
                    "FROM mahasiswa m " &
                    "LEFT JOIN pengajuan_pkl p ON p.nim = m.nim " &
                    "LEFT JOIN dosen d ON d.nip = p.dosbing_terpilih " &
                    "LEFT JOIN instansi_mitra i ON i.id = p.instansi_id " &
                    "LEFT JOIN pembimbing_industri pi ON pi.id = p.pembimbing_industri_id " &
                    "LEFT JOIN penilaian_pkl pn ON pn.pengajuan_id = p.id " &
                    "WHERE 1=1 "

                If rbBimbinganSaya.Checked Then
                    Dim roleAktif As String = koneksi.CurrentRole.ToLower()
                    If roleAktif = "dospem" OrElse roleAktif = "dosen" Then
                        sql &= " AND (p.dosbing_terpilih = @userId OR d.user_id = (SELECT id FROM users WHERE email = @userId LIMIT 1)) "
                    ElseIf roleAktif = "industri" OrElse roleAktif = "pembimbing_industri" Then
                        sql &= " AND p.instansi_id = (SELECT pi2.instansi_id FROM pembimbing_industri pi2 INNER JOIN users u2 ON u2.id = pi2.user_id WHERE u2.email = @userId LIMIT 1) "
                    End If
                ElseIf rbSudahAda.Checked Then
                    sql &= " AND p.dosbing_terpilih IS NOT NULL AND p.pembimbing_industri_id IS NOT NULL "
                ElseIf rbBelumAda.Checked Then
                    sql &= " AND (p.dosbing_terpilih IS NULL OR p.pembimbing_industri_id IS NULL) "
                End If

                If txtCari.Text.Trim() <> "" Then
                    sql &= " AND (m.nim LIKE @cari OR m.nama_lengkap LIKE @cari OR d.nama_lengkap LIKE @cari OR i.nama_perusahaan LIKE @cari OR pi.nama_lengkap LIKE @cari) "
                End If

                sql &= " ORDER BY m.nim ASC"

                Using da As New MySqlDataAdapter(sql, conn)
                    da.SelectCommand.Parameters.AddWithValue("@userId", koneksi.CurrentUsername)
                    da.SelectCommand.Parameters.AddWithValue("@cari", "%" & txtCari.Text.Trim() & "%")

                    Dim dt As New DataTable()
                    da.Fill(dt)
                    dgvPlotting.DataSource = dt
                    AturProporsiKolom()
                    lblRingkasan.Text = "Menampilkan " & dt.Rows.Count & " mahasiswa"
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data plotting: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub AturProporsiKolom()
        If dgvPlotting.Columns.Count < 8 Then Exit Sub

        dgvPlotting.Columns("NIM").FillWeight = 85
        dgvPlotting.Columns("Nama Mahasiswa").FillWeight = 120
        dgvPlotting.Columns("Kelas").FillWeight = 75
        dgvPlotting.Columns("Dosen Pembimbing").FillWeight = 155
        dgvPlotting.Columns("Instansi / PT").FillWeight = 155
        dgvPlotting.Columns("Pembimbing Industri").FillWeight = 140
        dgvPlotting.Columns("Status Plotting").FillWeight = 115
        dgvPlotting.Columns("Status Nilai").FillWeight = 115

        ' Tandai warna kuning lembut untuk mahasiswa yang belum punya pembimbing
        For Each row As DataGridViewRow In dgvPlotting.Rows
            If row.Cells("Status Plotting").Value IsNot Nothing AndAlso
               row.Cells("Status Plotting").Value.ToString() = "Belum Ada Pembimbing" Then
                row.DefaultCellStyle.BackColor = Color.FromArgb(254, 249, 195)
            End If
        Next
    End Sub

End Class