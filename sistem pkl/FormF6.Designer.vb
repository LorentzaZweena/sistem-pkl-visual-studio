<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormF6
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        lblPilihMhs = New Label()
        cmbMahasiswa = New ComboBox()
        btnKembali = New Button()
        lblInfoMhs = New Label()
        lblJudulMhs = New Label()
        grpPelaporan = New GroupBox()
        numLap3 = New NumericUpDown()
        lblLap3 = New Label()
        numLap2 = New NumericUpDown()
        lblLap2 = New Label()
        numLap1 = New NumericUpDown()
        lblLap1 = New Label()
        grpPresentasi = New GroupBox()
        numPres4 = New NumericUpDown()
        lblPres4 = New Label()
        numPres3 = New NumericUpDown()
        lblPres3 = New Label()
        numPres2 = New NumericUpDown()
        lblPres2 = New Label()
        numPres1 = New NumericUpDown()
        lblPres1 = New Label()
        grpBimbingan = New GroupBox()
        numBim2 = New NumericUpDown()
        lblBim2 = New Label()
        numBim1 = New NumericUpDown()
        lblBim1 = New Label()
        lblTotalF6 = New Label()
        btnSimpan = New Button()
        btnCekPlotting = New Button()
        grpPelaporan.SuspendLayout()
        CType(numLap3, ComponentModel.ISupportInitialize).BeginInit()
        CType(numLap2, ComponentModel.ISupportInitialize).BeginInit()
        CType(numLap1, ComponentModel.ISupportInitialize).BeginInit()
        grpPresentasi.SuspendLayout()
        CType(numPres4, ComponentModel.ISupportInitialize).BeginInit()
        CType(numPres3, ComponentModel.ISupportInitialize).BeginInit()
        CType(numPres2, ComponentModel.ISupportInitialize).BeginInit()
        CType(numPres1, ComponentModel.ISupportInitialize).BeginInit()
        grpBimbingan.SuspendLayout()
        CType(numBim2, ComponentModel.ISupportInitialize).BeginInit()
        CType(numBim1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblPilihMhs
        ' 
        lblPilihMhs.AutoSize = True
        lblPilihMhs.Font = New Font("Segoe UI", 9.75F)
        lblPilihMhs.Location = New Point(20, 20)
        lblPilihMhs.Name = "lblPilihMhs"
        lblPilihMhs.Size = New Size(207, 36)
        lblPilihMhs.TabIndex = 0
        lblPilihMhs.Text = "Pilih Mahasiswa :"
        ' 
        ' cmbMahasiswa
        ' 
        cmbMahasiswa.DropDownStyle = ComboBoxStyle.DropDownList
        cmbMahasiswa.Font = New Font("Segoe UI", 9.75F)
        cmbMahasiswa.FormattingEnabled = True
        cmbMahasiswa.Location = New Point(233, 20)
        cmbMahasiswa.Name = "cmbMahasiswa"
        cmbMahasiswa.Size = New Size(330, 44)
        cmbMahasiswa.TabIndex = 1
        ' 
        ' btnKembali
        ' 
        btnKembali.BackColor = Color.WhiteSmoke
        btnKembali.FlatStyle = FlatStyle.Flat
        btnKembali.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        btnKembali.ForeColor = Color.Black
        btnKembali.Location = New Point(1035, 12)
        btnKembali.Name = "btnKembali"
        btnKembali.Size = New Size(165, 77)
        btnKembali.TabIndex = 2
        btnKembali.Text = "Kembali"
        btnKembali.UseVisualStyleBackColor = False
        ' 
        ' lblInfoMhs
        ' 
        lblInfoMhs.AutoSize = True
        lblInfoMhs.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblInfoMhs.Location = New Point(20, 55)
        lblInfoMhs.Name = "lblInfoMhs"
        lblInfoMhs.Size = New Size(175, 32)
        lblInfoMhs.TabIndex = 3
        lblInfoMhs.Text = "Nama / NIM : -"
        ' 
        ' lblJudulMhs
        ' 
        lblJudulMhs.AutoSize = True
        lblJudulMhs.Font = New Font("Segoe UI", 9.75F)
        lblJudulMhs.Location = New Point(20, 82)
        lblJudulMhs.Name = "lblJudulMhs"
        lblJudulMhs.Size = New Size(206, 36)
        lblJudulMhs.TabIndex = 4
        lblJudulMhs.Text = "Judul Magang : -"
        ' 
        ' grpPelaporan
        ' 
        grpPelaporan.Controls.Add(numLap3)
        grpPelaporan.Controls.Add(lblLap3)
        grpPelaporan.Controls.Add(numLap2)
        grpPelaporan.Controls.Add(lblLap2)
        grpPelaporan.Controls.Add(numLap1)
        grpPelaporan.Controls.Add(lblLap1)
        grpPelaporan.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        grpPelaporan.Location = New Point(20, 115)
        grpPelaporan.Name = "grpPelaporan"
        grpPelaporan.Size = New Size(570, 210)
        grpPelaporan.TabIndex = 5
        grpPelaporan.TabStop = False
        grpPelaporan.Text = "1. Pelaporan (30%) - Skala 5 s/d 10"
        ' 
        ' numLap3
        ' 
        numLap3.Location = New Point(489, 140)
        numLap3.Maximum = New Decimal(New Integer() {10, 0, 0, 0})
        numLap3.Minimum = New Decimal(New Integer() {5, 0, 0, 0})
        numLap3.Name = "numLap3"
        numLap3.Size = New Size(75, 42)
        numLap3.TabIndex = 5
        numLap3.Value = New Decimal(New Integer() {5, 0, 0, 0})
        ' 
        ' lblLap3
        ' 
        lblLap3.AutoSize = True
        lblLap3.Font = New Font("Segoe UI", 9.5F)
        lblLap3.Location = New Point(15, 125)
        lblLap3.Name = "lblLap3"
        lblLap3.Size = New Size(236, 36)
        lblLap3.TabIndex = 4
        lblLap3.Text = "Format && kerangka"
        ' 
        ' numLap2
        ' 
        numLap2.Location = New Point(489, 94)
        numLap2.Maximum = New Decimal(New Integer() {10, 0, 0, 0})
        numLap2.Minimum = New Decimal(New Integer() {5, 0, 0, 0})
        numLap2.Name = "numLap2"
        numLap2.Size = New Size(75, 42)
        numLap2.TabIndex = 3
        numLap2.Value = New Decimal(New Integer() {5, 0, 0, 0})
        ' 
        ' lblLap2
        ' 
        lblLap2.AutoSize = True
        lblLap2.Font = New Font("Segoe UI", 9.5F)
        lblLap2.Location = New Point(15, 80)
        lblLap2.Name = "lblLap2"
        lblLap2.Size = New Size(281, 36)
        lblLap2.TabIndex = 2
        lblLap2.Text = "Tata bahasa && tata tulis"
        ' 
        ' numLap1
        ' 
        numLap1.Location = New Point(489, 41)
        numLap1.Maximum = New Decimal(New Integer() {10, 0, 0, 0})
        numLap1.Minimum = New Decimal(New Integer() {5, 0, 0, 0})
        numLap1.Name = "numLap1"
        numLap1.Size = New Size(75, 42)
        numLap1.TabIndex = 1
        numLap1.Value = New Decimal(New Integer() {5, 0, 0, 0})
        ' 
        ' lblLap1
        ' 
        lblLap1.AutoSize = True
        lblLap1.Font = New Font("Segoe UI", 9.5F)
        lblLap1.Location = New Point(15, 35)
        lblLap1.Name = "lblLap1"
        lblLap1.Size = New Size(389, 36)
        lblLap1.TabIndex = 0
        lblLap1.Text = "Kesesuaian judul dengan produk"
        ' 
        ' grpPresentasi
        ' 
        grpPresentasi.Controls.Add(numPres4)
        grpPresentasi.Controls.Add(lblPres4)
        grpPresentasi.Controls.Add(numPres3)
        grpPresentasi.Controls.Add(lblPres3)
        grpPresentasi.Controls.Add(numPres2)
        grpPresentasi.Controls.Add(lblPres2)
        grpPresentasi.Controls.Add(numPres1)
        grpPresentasi.Controls.Add(lblPres1)
        grpPresentasi.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        grpPresentasi.Location = New Point(613, 100)
        grpPresentasi.Name = "grpPresentasi"
        grpPresentasi.Size = New Size(622, 210)
        grpPresentasi.TabIndex = 6
        grpPresentasi.TabStop = False
        grpPresentasi.Text = "2. Presentasi (40%) - Skala 5 s/d 10"
        ' 
        ' numPres4
        ' 
        numPres4.Location = New Point(541, 162)
        numPres4.Maximum = New Decimal(New Integer() {10, 0, 0, 0})
        numPres4.Minimum = New Decimal(New Integer() {5, 0, 0, 0})
        numPres4.Name = "numPres4"
        numPres4.Size = New Size(75, 42)
        numPres4.TabIndex = 7
        numPres4.Value = New Decimal(New Integer() {5, 0, 0, 0})
        ' 
        ' lblPres4
        ' 
        lblPres4.AutoSize = True
        lblPres4.Font = New Font("Segoe UI", 9.5F)
        lblPres4.Location = New Point(15, 155)
        lblPres4.Name = "lblPres4"
        lblPres4.Size = New Size(312, 36)
        lblPres4.TabIndex = 6
        lblPres4.Text = "Justifikasi profil lulusan PS"
        ' 
        ' numPres3
        ' 
        numPres3.Location = New Point(541, 125)
        numPres3.Maximum = New Decimal(New Integer() {10, 0, 0, 0})
        numPres3.Minimum = New Decimal(New Integer() {5, 0, 0, 0})
        numPres3.Name = "numPres3"
        numPres3.Size = New Size(75, 42)
        numPres3.TabIndex = 5
        numPres3.Value = New Decimal(New Integer() {5, 0, 0, 0})
        ' 
        ' lblPres3
        ' 
        lblPres3.AutoSize = True
        lblPres3.Font = New Font("Segoe UI", 9.5F)
        lblPres3.Location = New Point(15, 115)
        lblPres3.Name = "lblPres3"
        lblPres3.Size = New Size(268, 36)
        lblPres3.TabIndex = 4
        lblPres3.Text = "Etika / sikap yang baik"
        ' 
        ' numPres2
        ' 
        numPres2.Location = New Point(541, 83)
        numPres2.Maximum = New Decimal(New Integer() {10, 0, 0, 0})
        numPres2.Minimum = New Decimal(New Integer() {5, 0, 0, 0})
        numPres2.Name = "numPres2"
        numPres2.Size = New Size(75, 42)
        numPres2.TabIndex = 3
        numPres2.Value = New Decimal(New Integer() {5, 0, 0, 0})
        ' 
        ' lblPres2
        ' 
        lblPres2.AutoSize = True
        lblPres2.Font = New Font("Segoe UI", 9.5F)
        lblPres2.Location = New Point(15, 75)
        lblPres2.Name = "lblPres2"
        lblPres2.Size = New Size(421, 36)
        lblPres2.TabIndex = 2
        lblPres2.Text = "Menjawab pertanyaan tepat && jelas"
        ' 
        ' numPres1
        ' 
        numPres1.Location = New Point(541, 35)
        numPres1.Maximum = New Decimal(New Integer() {10, 0, 0, 0})
        numPres1.Minimum = New Decimal(New Integer() {5, 0, 0, 0})
        numPres1.Name = "numPres1"
        numPres1.Size = New Size(75, 42)
        numPres1.TabIndex = 1
        numPres1.Value = New Decimal(New Integer() {5, 0, 0, 0})
        ' 
        ' lblPres1
        ' 
        lblPres1.AutoSize = True
        lblPres1.Font = New Font("Segoe UI", 9.5F)
        lblPres1.Location = New Point(11, 36)
        lblPres1.Name = "lblPres1"
        lblPres1.Size = New Size(357, 36)
        lblPres1.TabIndex = 0
        lblPres1.Text = " Pengetahuan praktis magang"
        ' 
        ' grpBimbingan
        ' 
        grpBimbingan.Controls.Add(numBim2)
        grpBimbingan.Controls.Add(lblBim2)
        grpBimbingan.Controls.Add(numBim1)
        grpBimbingan.Controls.Add(lblBim1)
        grpBimbingan.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        grpBimbingan.Location = New Point(20, 340)
        grpBimbingan.Name = "grpBimbingan"
        grpBimbingan.Size = New Size(835, 125)
        grpBimbingan.TabIndex = 7
        grpBimbingan.TabStop = False
        grpBimbingan.Text = "3. Bimbingan (30%) - Skala 5 s/d 15"
        ' 
        ' numBim2
        ' 
        numBim2.Location = New Point(740, 73)
        numBim2.Maximum = New Decimal(New Integer() {15, 0, 0, 0})
        numBim2.Minimum = New Decimal(New Integer() {5, 0, 0, 0})
        numBim2.Name = "numBim2"
        numBim2.Size = New Size(75, 42)
        numBim2.TabIndex = 3
        numBim2.Value = New Decimal(New Integer() {5, 0, 0, 0})
        ' 
        ' lblBim2
        ' 
        lblBim2.AutoSize = True
        lblBim2.Font = New Font("Segoe UI", 9.5F)
        lblBim2.Location = New Point(15, 75)
        lblBim2.Name = "lblBim2"
        lblBim2.Size = New Size(489, 36)
        lblBim2.TabIndex = 2
        lblBim2.Text = "Bukti kemajuan bimbingan secara berkala"
        ' 
        ' numBim1
        ' 
        numBim1.Location = New Point(740, 33)
        numBim1.Maximum = New Decimal(New Integer() {15, 0, 0, 0})
        numBim1.Minimum = New Decimal(New Integer() {5, 0, 0, 0})
        numBim1.Name = "numBim1"
        numBim1.Size = New Size(75, 42)
        numBim1.TabIndex = 1
        numBim1.Value = New Decimal(New Integer() {5, 0, 0, 0})
        ' 
        ' lblBim1
        ' 
        lblBim1.AutoSize = True
        lblBim1.Font = New Font("Segoe UI", 9.5F)
        lblBim1.Location = New Point(15, 35)
        lblBim1.Name = "lblBim1"
        lblBim1.Size = New Size(432, 36)
        lblBim1.TabIndex = 0
        lblBim1.Text = "Melakukan bimbingan minimal 4 kali"
        ' 
        ' lblTotalF6
        ' 
        lblTotalF6.AutoSize = True
        lblTotalF6.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        lblTotalF6.Location = New Point(20, 490)
        lblTotalF6.Name = "lblTotalF6"
        lblTotalF6.Size = New Size(279, 45)
        lblTotalF6.TabIndex = 8
        lblTotalF6.Text = "Total Nilai F6 : 45"
        ' 
        ' btnSimpan
        ' 
        btnSimpan.BackColor = Color.WhiteSmoke
        btnSimpan.FlatStyle = FlatStyle.Flat
        btnSimpan.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        btnSimpan.ForeColor = Color.Black
        btnSimpan.Location = New Point(384, 478)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(265, 73)
        btnSimpan.TabIndex = 9
        btnSimpan.Text = "Simpan Nilai F6"
        btnSimpan.UseVisualStyleBackColor = False
        ' 
        ' btnCekPlotting
        ' 
        btnCekPlotting.Location = New Point(834, 13)
        btnCekPlotting.Name = "btnCekPlotting"
        btnCekPlotting.Size = New Size(185, 78)
        btnCekPlotting.TabIndex = 11
        btnCekPlotting.Text = "Cek Plotting"
        btnCekPlotting.UseVisualStyleBackColor = True
        ' 
        ' FormF6
        ' 
        AutoScaleMode = AutoScaleMode.None
        AutoScroll = True
        BackColor = Color.WhiteSmoke
        ClientSize = New Size(1251, 589)
        Controls.Add(btnCekPlotting)
        Controls.Add(btnSimpan)
        Controls.Add(lblTotalF6)
        Controls.Add(grpBimbingan)
        Controls.Add(grpPresentasi)
        Controls.Add(grpPelaporan)
        Controls.Add(lblJudulMhs)
        Controls.Add(lblInfoMhs)
        Controls.Add(btnKembali)
        Controls.Add(cmbMahasiswa)
        Controls.Add(lblPilihMhs)
        Name = "FormF6"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Form F6 - Penilaian Dosen Pembimbing PNJ"
        grpPelaporan.ResumeLayout(False)
        grpPelaporan.PerformLayout()
        CType(numLap3, ComponentModel.ISupportInitialize).EndInit()
        CType(numLap2, ComponentModel.ISupportInitialize).EndInit()
        CType(numLap1, ComponentModel.ISupportInitialize).EndInit()
        grpPresentasi.ResumeLayout(False)
        grpPresentasi.PerformLayout()
        CType(numPres4, ComponentModel.ISupportInitialize).EndInit()
        CType(numPres3, ComponentModel.ISupportInitialize).EndInit()
        CType(numPres2, ComponentModel.ISupportInitialize).EndInit()
        CType(numPres1, ComponentModel.ISupportInitialize).EndInit()
        grpBimbingan.ResumeLayout(False)
        grpBimbingan.PerformLayout()
        CType(numBim2, ComponentModel.ISupportInitialize).EndInit()
        CType(numBim1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents lblPilihMhs As Label
    Friend WithEvents cmbMahasiswa As ComboBox
    Friend WithEvents btnKembali As Button
    Friend WithEvents lblInfoMhs As Label
    Friend WithEvents lblJudulMhs As Label
    Friend WithEvents grpPelaporan As GroupBox
    Friend WithEvents numLap3 As NumericUpDown
    Friend WithEvents lblLap3 As Label
    Friend WithEvents numLap2 As NumericUpDown
    Friend WithEvents lblLap2 As Label
    Friend WithEvents numLap1 As NumericUpDown
    Friend WithEvents lblLap1 As Label
    Friend WithEvents grpPresentasi As GroupBox
    Friend WithEvents numPres4 As NumericUpDown
    Friend WithEvents lblPres4 As Label
    Friend WithEvents numPres3 As NumericUpDown
    Friend WithEvents lblPres3 As Label
    Friend WithEvents numPres2 As NumericUpDown
    Friend WithEvents lblPres2 As Label
    Friend WithEvents numPres1 As NumericUpDown
    Friend WithEvents lblPres1 As Label
    Friend WithEvents grpBimbingan As GroupBox
    Friend WithEvents numBim2 As NumericUpDown
    Friend WithEvents lblBim2 As Label
    Friend WithEvents numBim1 As NumericUpDown
    Friend WithEvents lblBim1 As Label
    Friend WithEvents lblTotalF6 As Label
    Friend WithEvents btnSimpan As Button
    Friend WithEvents btnCekPlotting As Button
End Class