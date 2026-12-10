<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormF5
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        lblPilihMhs = New Label()
        cmbMahasiswa = New ComboBox()
        lblInfoMhs = New Label()
        lblJudulMhs = New Label()
        btnKembali = New Button()
        grpSoftskill = New GroupBox()
        numSS5 = New NumericUpDown()
        numSS4 = New NumericUpDown()
        numSS3 = New NumericUpDown()
        numSS2 = New NumericUpDown()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        numSS1 = New NumericUpDown()
        grpHardskill = New GroupBox()
        numHS5 = New NumericUpDown()
        numHS4 = New NumericUpDown()
        numHS3 = New NumericUpDown()
        numHS2 = New NumericUpDown()
        Label6 = New Label()
        Label7 = New Label()
        Label8 = New Label()
        Label9 = New Label()
        Label10 = New Label()
        numHS1 = New NumericUpDown()
        grpSaran = New GroupBox()
        txtSaran3 = New TextBox()
        txtSaran2 = New TextBox()
        txtSaran1 = New TextBox()
        lblTotalF5 = New Label()
        btnSimpan = New Button()
        btnCekPlotting = New Button()
        grpSoftskill.SuspendLayout()
        CType(numSS5, ComponentModel.ISupportInitialize).BeginInit()
        CType(numSS4, ComponentModel.ISupportInitialize).BeginInit()
        CType(numSS3, ComponentModel.ISupportInitialize).BeginInit()
        CType(numSS2, ComponentModel.ISupportInitialize).BeginInit()
        CType(numSS1, ComponentModel.ISupportInitialize).BeginInit()
        grpHardskill.SuspendLayout()
        CType(numHS5, ComponentModel.ISupportInitialize).BeginInit()
        CType(numHS4, ComponentModel.ISupportInitialize).BeginInit()
        CType(numHS3, ComponentModel.ISupportInitialize).BeginInit()
        CType(numHS2, ComponentModel.ISupportInitialize).BeginInit()
        CType(numHS1, ComponentModel.ISupportInitialize).BeginInit()
        grpSaran.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblPilihMhs
        ' 
        lblPilihMhs.AutoSize = True
        lblPilihMhs.Location = New Point(16, 10)
        lblPilihMhs.Name = "lblPilihMhs"
        lblPilihMhs.Size = New Size(186, 32)
        lblPilihMhs.TabIndex = 0
        lblPilihMhs.Text = "Pilih Mahasiswa:"
        ' 
        ' cmbMahasiswa
        ' 
        cmbMahasiswa.DropDownStyle = ComboBoxStyle.DropDownList
        cmbMahasiswa.FormattingEnabled = True
        cmbMahasiswa.Location = New Point(208, 12)
        cmbMahasiswa.Name = "cmbMahasiswa"
        cmbMahasiswa.Size = New Size(319, 40)
        cmbMahasiswa.TabIndex = 1
        ' 
        ' lblInfoMhs
        ' 
        lblInfoMhs.AutoSize = True
        lblInfoMhs.Location = New Point(16, 56)
        lblInfoMhs.Name = "lblInfoMhs"
        lblInfoMhs.Size = New Size(158, 32)
        lblInfoMhs.TabIndex = 2
        lblInfoMhs.Text = "Nama / NIM :"
        ' 
        ' lblJudulMhs
        ' 
        lblJudulMhs.AutoSize = True
        lblJudulMhs.Location = New Point(16, 105)
        lblJudulMhs.Name = "lblJudulMhs"
        lblJudulMhs.Size = New Size(171, 32)
        lblJudulMhs.TabIndex = 3
        lblJudulMhs.Text = "Judul Magang:"
        ' 
        ' btnKembali
        ' 
        btnKembali.Location = New Point(858, 12)
        btnKembali.Name = "btnKembali"
        btnKembali.Size = New Size(150, 46)
        btnKembali.TabIndex = 4
        btnKembali.Text = "Kembali"
        btnKembali.UseVisualStyleBackColor = True
        ' 
        ' grpSoftskill
        ' 
        grpSoftskill.Controls.Add(numSS5)
        grpSoftskill.Controls.Add(numSS4)
        grpSoftskill.Controls.Add(numSS3)
        grpSoftskill.Controls.Add(numSS2)
        grpSoftskill.Controls.Add(Label5)
        grpSoftskill.Controls.Add(Label4)
        grpSoftskill.Controls.Add(Label3)
        grpSoftskill.Controls.Add(Label2)
        grpSoftskill.Controls.Add(Label1)
        grpSoftskill.Controls.Add(numSS1)
        grpSoftskill.Location = New Point(16, 158)
        grpSoftskill.Name = "grpSoftskill"
        grpSoftskill.Size = New Size(477, 271)
        grpSoftskill.TabIndex = 5
        grpSoftskill.TabStop = False
        grpSoftskill.Text = "1. Softskill (50%) - Skala 5 s/d 10"
        ' 
        ' numSS5
        ' 
        numSS5.Location = New Point(304, 204)
        numSS5.Maximum = New Decimal(New Integer() {10, 0, 0, 0})
        numSS5.Minimum = New Decimal(New Integer() {5, 0, 0, 0})
        numSS5.Name = "numSS5"
        numSS5.Size = New Size(152, 39)
        numSS5.TabIndex = 6
        numSS5.Value = New Decimal(New Integer() {5, 0, 0, 0})
        ' 
        ' numSS4
        ' 
        numSS4.Location = New Point(304, 159)
        numSS4.Maximum = New Decimal(New Integer() {10, 0, 0, 0})
        numSS4.Minimum = New Decimal(New Integer() {5, 0, 0, 0})
        numSS4.Name = "numSS4"
        numSS4.Size = New Size(152, 39)
        numSS4.TabIndex = 8
        numSS4.Value = New Decimal(New Integer() {5, 0, 0, 0})
        ' 
        ' numSS3
        ' 
        numSS3.Location = New Point(304, 112)
        numSS3.Maximum = New Decimal(New Integer() {10, 0, 0, 0})
        numSS3.Minimum = New Decimal(New Integer() {5, 0, 0, 0})
        numSS3.Name = "numSS3"
        numSS3.Size = New Size(152, 39)
        numSS3.TabIndex = 7
        numSS3.Value = New Decimal(New Integer() {5, 0, 0, 0})
        ' 
        ' numSS2
        ' 
        numSS2.Location = New Point(304, 71)
        numSS2.Maximum = New Decimal(New Integer() {10, 0, 0, 0})
        numSS2.Minimum = New Decimal(New Integer() {5, 0, 0, 0})
        numSS2.Name = "numSS2"
        numSS2.Size = New Size(152, 39)
        numSS2.TabIndex = 6
        numSS2.Value = New Decimal(New Integer() {5, 0, 0, 0})
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(21, 204)
        Label5.Name = "Label5"
        Label5.Size = New Size(199, 32)
        Label5.TabIndex = 5
        Label5.Text = "Literasi Teknologi"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(21, 161)
        Label4.Name = "Label4"
        Label4.Size = New Size(246, 32)
        Label4.TabIndex = 4
        Label4.Text = "Inisiatif,Kreatif.Adaptif"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(21, 119)
        Label3.Name = "Label3"
        Label3.Size = New Size(226, 32)
        Label3.TabIndex = 3
        Label3.Text = "Kerja Individu/Team"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(21, 78)
        Label2.Name = "Label2"
        Label2.Size = New Size(152, 32)
        Label2.TabIndex = 2
        Label2.Text = "Berpikir kritis"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(21, 36)
        Label1.Name = "Label1"
        Label1.Size = New Size(136, 32)
        Label1.TabIndex = 1
        Label1.Text = "Komunikasi"
        ' 
        ' numSS1
        ' 
        numSS1.Location = New Point(304, 29)
        numSS1.Maximum = New Decimal(New Integer() {10, 0, 0, 0})
        numSS1.Minimum = New Decimal(New Integer() {5, 0, 0, 0})
        numSS1.Name = "numSS1"
        numSS1.Size = New Size(152, 39)
        numSS1.TabIndex = 0
        numSS1.Value = New Decimal(New Integer() {5, 0, 0, 0})
        ' 
        ' grpHardskill
        ' 
        grpHardskill.Controls.Add(numHS5)
        grpHardskill.Controls.Add(numHS4)
        grpHardskill.Controls.Add(numHS3)
        grpHardskill.Controls.Add(numHS2)
        grpHardskill.Controls.Add(Label6)
        grpHardskill.Controls.Add(Label7)
        grpHardskill.Controls.Add(Label8)
        grpHardskill.Controls.Add(Label9)
        grpHardskill.Controls.Add(Label10)
        grpHardskill.Controls.Add(numHS1)
        grpHardskill.Location = New Point(562, 158)
        grpHardskill.Name = "grpHardskill"
        grpHardskill.Size = New Size(477, 271)
        grpHardskill.TabIndex = 6
        grpHardskill.TabStop = False
        grpHardskill.Text = "2. HARDSKILL (50%)  [Skala: 5-10]"
        ' 
        ' numHS5
        ' 
        numHS5.Location = New Point(304, 204)
        numHS5.Maximum = New Decimal(New Integer() {10, 0, 0, 0})
        numHS5.Minimum = New Decimal(New Integer() {5, 0, 0, 0})
        numHS5.Name = "numHS5"
        numHS5.Size = New Size(152, 39)
        numHS5.TabIndex = 6
        numHS5.Value = New Decimal(New Integer() {5, 0, 0, 0})
        ' 
        ' numHS4
        ' 
        numHS4.Location = New Point(304, 159)
        numHS4.Maximum = New Decimal(New Integer() {10, 0, 0, 0})
        numHS4.Minimum = New Decimal(New Integer() {5, 0, 0, 0})
        numHS4.Name = "numHS4"
        numHS4.Size = New Size(152, 39)
        numHS4.TabIndex = 8
        numHS4.Value = New Decimal(New Integer() {5, 0, 0, 0})
        ' 
        ' numHS3
        ' 
        numHS3.Location = New Point(304, 112)
        numHS3.Maximum = New Decimal(New Integer() {10, 0, 0, 0})
        numHS3.Minimum = New Decimal(New Integer() {5, 0, 0, 0})
        numHS3.Name = "numHS3"
        numHS3.Size = New Size(152, 39)
        numHS3.TabIndex = 7
        numHS3.Value = New Decimal(New Integer() {5, 0, 0, 0})
        ' 
        ' numHS2
        ' 
        numHS2.Location = New Point(304, 71)
        numHS2.Maximum = New Decimal(New Integer() {10, 0, 0, 0})
        numHS2.Minimum = New Decimal(New Integer() {5, 0, 0, 0})
        numHS2.Name = "numHS2"
        numHS2.Size = New Size(152, 39)
        numHS2.TabIndex = 6
        numHS2.Value = New Decimal(New Integer() {5, 0, 0, 0})
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(21, 204)
        Label6.Name = "Label6"
        Label6.Size = New Size(201, 32)
        Label6.TabIndex = 5
        Label6.Text = "Pengujian Produk"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(21, 161)
        Label7.Name = "Label7"
        Label7.Size = New Size(158, 32)
        Label7.TabIndex = 4
        Label7.Text = "Implementasi"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(21, 119)
        Label8.Name = "Label8"
        Label8.Size = New Size(169, 32)
        Label8.TabIndex = 3
        Label8.Text = "Desain produk"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(21, 78)
        Label9.Name = "Label9"
        Label9.Size = New Size(161, 32)
        Label9.TabIndex = 2
        Label9.Text = "Requirements"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New Point(21, 36)
        Label10.Name = "Label10"
        Label10.Size = New Size(193, 32)
        Label10.TabIndex = 1
        Label10.Text = "Deskripsi produk"
        ' 
        ' numHS1
        ' 
        numHS1.Location = New Point(304, 29)
        numHS1.Maximum = New Decimal(New Integer() {10, 0, 0, 0})
        numHS1.Minimum = New Decimal(New Integer() {5, 0, 0, 0})
        numHS1.Name = "numHS1"
        numHS1.Size = New Size(152, 39)
        numHS1.TabIndex = 0
        numHS1.Value = New Decimal(New Integer() {5, 0, 0, 0})
        ' 
        ' grpSaran
        ' 
        grpSaran.Controls.Add(txtSaran3)
        grpSaran.Controls.Add(txtSaran2)
        grpSaran.Controls.Add(txtSaran1)
        grpSaran.Location = New Point(16, 435)
        grpSaran.Name = "grpSaran"
        grpSaran.Size = New Size(1023, 200)
        grpSaran.TabIndex = 7
        grpSaran.TabStop = False
        grpSaran.Text = "Saran Pembimbing Perusahaan/Industri"
        ' 
        ' txtSaran3
        ' 
        txtSaran3.Location = New Point(10, 128)
        txtSaran3.Name = "txtSaran3"
        txtSaran3.Size = New Size(982, 39)
        txtSaran3.TabIndex = 2
        txtSaran3.Text = "3"
        ' 
        ' txtSaran2
        ' 
        txtSaran2.Location = New Point(10, 83)
        txtSaran2.Name = "txtSaran2"
        txtSaran2.Size = New Size(982, 39)
        txtSaran2.TabIndex = 1
        txtSaran2.Text = "2"
        ' 
        ' txtSaran1
        ' 
        txtSaran1.Location = New Point(10, 38)
        txtSaran1.Name = "txtSaran1"
        txtSaran1.Size = New Size(982, 39)
        txtSaran1.TabIndex = 0
        txtSaran1.Text = "1"
        ' 
        ' lblTotalF5
        ' 
        lblTotalF5.AutoSize = True
        lblTotalF5.Location = New Point(16, 648)
        lblTotalF5.Name = "lblTotalF5"
        lblTotalF5.Size = New Size(197, 32)
        lblTotalF5.TabIndex = 8
        lblTotalF5.Text = "Total Nilai F5 : 50"
        ' 
        ' btnSimpan
        ' 
        btnSimpan.Location = New Point(817, 648)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(222, 61)
        btnSimpan.TabIndex = 9
        btnSimpan.Text = "Simpan Nilai F5"
        btnSimpan.UseVisualStyleBackColor = True
        ' 
        ' btnCekPlotting
        ' 
        btnCekPlotting.Location = New Point(654, 12)
        btnCekPlotting.Name = "btnCekPlotting"
        btnCekPlotting.Size = New Size(185, 46)
        btnCekPlotting.TabIndex = 10
        btnCekPlotting.Text = "Cek Plotting"
        btnCekPlotting.UseVisualStyleBackColor = True
        ' 
        ' FormF5
        ' 
        AutoScaleDimensions = New SizeF(13F, 32F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1067, 748)
        Controls.Add(btnCekPlotting)
        Controls.Add(btnSimpan)
        Controls.Add(lblTotalF5)
        Controls.Add(grpSaran)
        Controls.Add(grpHardskill)
        Controls.Add(grpSoftskill)
        Controls.Add(btnKembali)
        Controls.Add(lblJudulMhs)
        Controls.Add(lblInfoMhs)
        Controls.Add(cmbMahasiswa)
        Controls.Add(lblPilihMhs)
        Name = "FormF5"
        Text = "FormF5"
        grpSoftskill.ResumeLayout(False)
        grpSoftskill.PerformLayout()
        CType(numSS5, ComponentModel.ISupportInitialize).EndInit()
        CType(numSS4, ComponentModel.ISupportInitialize).EndInit()
        CType(numSS3, ComponentModel.ISupportInitialize).EndInit()
        CType(numSS2, ComponentModel.ISupportInitialize).EndInit()
        CType(numSS1, ComponentModel.ISupportInitialize).EndInit()
        grpHardskill.ResumeLayout(False)
        grpHardskill.PerformLayout()
        CType(numHS5, ComponentModel.ISupportInitialize).EndInit()
        CType(numHS4, ComponentModel.ISupportInitialize).EndInit()
        CType(numHS3, ComponentModel.ISupportInitialize).EndInit()
        CType(numHS2, ComponentModel.ISupportInitialize).EndInit()
        CType(numHS1, ComponentModel.ISupportInitialize).EndInit()
        grpSaran.ResumeLayout(False)
        grpSaran.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblPilihMhs As Label
    Friend WithEvents cmbMahasiswa As ComboBox
    Friend WithEvents lblInfoMhs As Label
    Friend WithEvents lblJudulMhs As Label
    Friend WithEvents btnKembali As Button
    Friend WithEvents grpSoftskill As GroupBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents numSS1 As NumericUpDown
    Friend WithEvents numSS2 As NumericUpDown
    Friend WithEvents numSS5 As NumericUpDown
    Friend WithEvents numSS4 As NumericUpDown
    Friend WithEvents numSS3 As NumericUpDown
    Friend WithEvents grpHardskill As GroupBox
    Friend WithEvents numHS5 As NumericUpDown
    Friend WithEvents numHS4 As NumericUpDown
    Friend WithEvents numHS3 As NumericUpDown
    Friend WithEvents numHS2 As NumericUpDown
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents numHS1 As NumericUpDown
    Friend WithEvents grpSaran As GroupBox
    Friend WithEvents txtSaran3 As TextBox
    Friend WithEvents txtSaran2 As TextBox
    Friend WithEvents txtSaran1 As TextBox
    Friend WithEvents lblTotalF5 As Label
    Friend WithEvents btnSimpan As Button
    Friend WithEvents btnCekPlotting As Button
End Class
