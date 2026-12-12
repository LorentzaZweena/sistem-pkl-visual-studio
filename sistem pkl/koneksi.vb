Imports MySql.Data.MySqlClient

Public Class koneksi
    Private conn As MySqlConnection

    ' Tambahkan 3 baris ini untuk menyimpan sesi login antar-form
    Public Shared CurrentUsername As String
    Public Shared CurrentNama As String
    Public Shared CurrentRole As String

    Public Function GetConn() As MySqlConnection
        Dim connString As String = "Server=localhost;Database=pbl_semester3;Uid=root;Pwd=;"
        conn = New MySqlConnection(connString)
        Return conn
    End Function

    Public Sub CekKoneksi()
        Dim db As MySqlConnection = GetConn()
        Try
            db.Open()
            MessageBox.Show("Koneksi ke Database MySQL (pbl_semester3) Berhasil!", "Status Koneksi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            db.Close()
        Catch ex As Exception
            MessageBox.Show("Koneksi Gagal! Pesan Error: " & ex.Message, "Error Koneksi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class