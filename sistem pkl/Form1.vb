Imports MySql.Data.MySqlClient

Public Class Form1

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim inputUser As String = txtUsername.Text.Trim()
        Dim inputPass As String = txtPassword.Text.Trim()

        If inputUser = "" OrElse inputPass = "" Then
            MessageBox.Show("Username/NIM/NIP dan Password wajib diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim db As New koneksi()
        Try
            Using conn As MySqlConnection = db.GetConn()
                conn.Open()

                Dim query As String =
                    "SELECT u.id, TRIM(u.email) AS email, u.password, u.role, " &
                    "m.nim, m.nama_lengkap AS nama_mhs, " &
                    "d.nip, d.nama_lengkap AS nama_dosen, " &
                    "pi.id AS id_industri, pi.nama_lengkap AS nama_industri " &
                    "FROM users u " &
                    "LEFT JOIN mahasiswa m ON m.user_id = u.id " &
                    "LEFT JOIN dosen d ON d.user_id = u.id " &
                    "LEFT JOIN pembimbing_industri pi ON pi.user_id = u.id " &
                    "WHERE LOWER(TRIM(u.email)) = LOWER(@user) OR TRIM(m.nim) = @user OR TRIM(d.nip) = @user LIMIT 1"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@user", inputUser)

                    Using rd As MySqlDataReader = cmd.ExecuteReader()
                        If rd.Read() Then
                            Dim dbHash As String = rd("password").ToString()
                            Dim passwordCocok As Boolean = False

                            If dbHash.StartsWith("$2") Then
                                passwordCocok = BCrypt.Net.BCrypt.Verify(inputPass, dbHash)
                            Else
                                passwordCocok = (inputPass = dbHash)
                            End If

                            If passwordCocok Then
                                Dim roleDb As String = rd("role").ToString().Trim()

                                Select Case roleDb
                                    Case "mahasiswa"
                                        koneksi.CurrentUsername = rd("nim").ToString()
                                        koneksi.CurrentNama = rd("nama_mhs").ToString()
                                        koneksi.CurrentRole = "mahasiswa"
                                        Me.Hide()
                                        FormMenuMahasiswa.Show()

                                    Case "dosen"
                                        koneksi.CurrentUsername = rd("nip").ToString()
                                        koneksi.CurrentNama = rd("nama_dosen").ToString()
                                        koneksi.CurrentRole = "dospem"
                                        Me.Hide()
                                        FormF6.Show()

                                    Case "pembimbing_industri"
                                        koneksi.CurrentUsername = rd("email").ToString()
                                        koneksi.CurrentNama = If(IsDBNull(rd("nama_industri")), rd("email").ToString(), rd("nama_industri").ToString())
                                        koneksi.CurrentRole = "industri"
                                        Me.Hide()
                                        FormF5.Show()

                                    Case "super_admin", "admin_prodi", "kps"
                                        koneksi.CurrentUsername = rd("email").ToString()
                                        koneksi.CurrentNama = rd("email").ToString()
                                        koneksi.CurrentRole = "admin"
                                        Me.Hide()
                                        FormAdmin.Show()
                                End Select

                                txtPassword.Clear()
                            Else
                                MessageBox.Show("Password salah!", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            End If
                        Else
                            MessageBox.Show("Akun (NIM / NIP / Email) tidak ditemukan!", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Koneksi database gagal: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub txtPassword_TextChanged(sender As Object, e As EventArgs) Handles txtPassword.TextChanged

    End Sub
End Class