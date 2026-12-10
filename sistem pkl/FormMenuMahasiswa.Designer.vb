<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormMenuMahasiswa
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
        btnLogout = New Button()
        btnF6 = New Button()
        btnF5 = New Button()
        pnlRingkasan = New Panel()
        lblNilaiAkhir = New Label()
        lblStatusF6 = New Label()
        lblStatusF5 = New Label()
        Label1 = New Label()
        lblNamaNim = New Label()
        lblJudul = New Label()
        pnlRingkasan.SuspendLayout()
        SuspendLayout()
        ' 
        ' btnLogout
        ' 
        btnLogout.Location = New Point(939, 25)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(148, 63)
        btnLogout.TabIndex = 0
        btnLogout.Text = "Log Out"
        btnLogout.UseVisualStyleBackColor = True
        ' 
        ' btnF6
        ' 
        btnF6.Location = New Point(729, 236)
        btnF6.Name = "btnF6"
        btnF6.Size = New Size(270, 97)
        btnF6.TabIndex = 1
        btnF6.Text = "F6 Penilaian Dospem"
        btnF6.UseVisualStyleBackColor = True
        ' 
        ' btnF5
        ' 
        btnF5.Location = New Point(178, 236)
        btnF5.Name = "btnF5"
        btnF5.Size = New Size(270, 99)
        btnF5.TabIndex = 2
        btnF5.Text = "F5 Penilaian Industri"
        btnF5.UseVisualStyleBackColor = True
        ' 
        ' pnlRingkasan
        ' 
        pnlRingkasan.Controls.Add(lblNilaiAkhir)
        pnlRingkasan.Controls.Add(lblStatusF6)
        pnlRingkasan.Controls.Add(lblStatusF5)
        pnlRingkasan.Controls.Add(Label1)
        pnlRingkasan.Location = New Point(22, 401)
        pnlRingkasan.Name = "pnlRingkasan"
        pnlRingkasan.Size = New Size(852, 253)
        pnlRingkasan.TabIndex = 3
        ' 
        ' lblNilaiAkhir
        ' 
        lblNilaiAkhir.AutoSize = True
        lblNilaiAkhir.Font = New Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblNilaiAkhir.Location = New Point(17, 143)
        lblNilaiAkhir.Name = "lblNilaiAkhir"
        lblNilaiAkhir.Size = New Size(553, 37)
        lblNilaiAkhir.TabIndex = 3
        lblNilaiAkhir.Text = "Nilai Akhir : Menunggu Penilaian Lengkap"
        ' 
        ' lblStatusF6
        ' 
        lblStatusF6.AutoSize = True
        lblStatusF6.Location = New Point(17, 99)
        lblStatusF6.Name = "lblStatusF6"
        lblStatusF6.Size = New Size(380, 32)
        lblStatusF6.TabIndex = 2
        lblStatusF6.Text = "F6 (Dospem - 40%) : Belum Dinilai"
        ' 
        ' lblStatusF5
        ' 
        lblStatusF5.AutoSize = True
        lblStatusF5.Location = New Point(17, 56)
        lblStatusF5.Name = "lblStatusF5"
        lblStatusF5.Size = New Size(371, 32)
        lblStatusF5.TabIndex = 1
        lblStatusF5.Text = "F5 (Industri - 60%) : Belum Dinilai"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(17, 13)
        Label1.Name = "Label1"
        Label1.Size = New Size(293, 32)
        Label1.TabIndex = 0
        Label1.Text = "Ringkasan Status Nilai PKL"
        ' 
        ' lblNamaNim
        ' 
        lblNamaNim.AutoSize = True
        lblNamaNim.Location = New Point(26, 9)
        lblNamaNim.Name = "lblNamaNim"
        lblNamaNim.Size = New Size(266, 32)
        lblNamaNim.TabIndex = 4
        lblNamaNim.Text = "Nama Mahasiswa (NIM)"
        ' 
        ' lblJudul
        ' 
        lblJudul.AutoSize = True
        lblJudul.Location = New Point(24, 53)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(171, 32)
        lblJudul.TabIndex = 5
        lblJudul.Text = "Judul Magang:"
        ' 
        ' FormMenuMahasiswa
        ' 
        AutoScaleDimensions = New SizeF(13F, 32F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1198, 678)
        Controls.Add(lblJudul)
        Controls.Add(lblNamaNim)
        Controls.Add(pnlRingkasan)
        Controls.Add(btnF5)
        Controls.Add(btnF6)
        Controls.Add(btnLogout)
        Name = "FormMenuMahasiswa"
        Text = "FormMenuMahasiswa"
        pnlRingkasan.ResumeLayout(False)
        pnlRingkasan.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnLogout As Button
    Friend WithEvents btnF6 As Button
    Friend WithEvents btnF5 As Button
    Friend WithEvents pnlRingkasan As Panel
    Friend WithEvents lblNamaNim As Label
    Friend WithEvents lblJudul As Label
    Friend WithEvents lblStatusF6 As Label
    Friend WithEvents lblStatusF5 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents lblNilaiAkhir As Label
End Class
