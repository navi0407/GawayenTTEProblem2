Imports Google.Protobuf.WellKnownTypes
Imports MySql.Data.MySqlClient
Imports System.Data
Imports System.Data.SqlClient
Imports System.Windows.Forms
Public Class Form1
    Dim conn As MySqlConnection
    Dim COMMAND As MySqlCommand
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbGenre.Items.Add("Pop")
        cmbGenre.Items.Add("Rock")
        cmbGenre.Items.Add("Jazz")
        cmbGenre.Items.Add("Hip-Hop")
        cmbGenre.Items.Add("Classical")
    End Sub

    Private Sub btnAddTrack_Click(sender As Object, e As EventArgs) Handles btnAddTrack.Click
        Dim query As String = "INSERT INTO tracks_db (title, artist, genre, duration) VALUES (@title, @artist, @genre, @duration)"
        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=musicstudio_db;")
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@title", txtTrackTitle.Text)
                    cmd.Parameters.AddWithValue("@artist", txtArtist.Text)
                    cmd.Parameters.AddWithValue("@genre", cmbGenre.Text)
                    cmd.Parameters.AddWithValue("@duration", CInt(txtDuration.Text))
                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Track insert succeessfully!")
                End Using
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnUpdateTrack_Click(sender As Object, e As EventArgs) Handles btnUpdateTrack.Click
        If String.IsNullOrWhiteSpace(txtTrackTitle.Text) Then
            MessageBox.Show("Please enter a Track Title.")
            Return
        End If
        If String.IsNullOrWhiteSpace(txtArtist.Text) Then
            MessageBox.Show("Please enter an Artist.")
            Return
        End If
        If String.IsNullOrWhiteSpace(cmbGenre.Text) Then
            MessageBox.Show("Please pick a genre.")
            Return
        End If
        If String.IsNullOrWhiteSpace(txtDuration.Text) Then
            MessageBox.Show("Please enter a duration time.")
            Return
        End If

        Dim DurationValue As Integer
        If Not Integer.TryParse(txtDuration.Text, DurationValue) Then
            MessageBox.Show("Please enter a valid numeric value for salary.")
            Return
        End If
        Dim query As String = "UPDATE `musicstudio_db`.`tracks_db` " & "SET `title` = @title, `artist` = @artist, `genre` = @genre, `duration` = @duration " &
                      "WHERE `id` = @id;"
        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=musicstudio_db;")
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", CInt(txtHiddenID.Text))
                    cmd.Parameters.AddWithValue("@title", txtTrackTitle.Text)
                    cmd.Parameters.AddWithValue("@artist", txtArtist.Text)
                    cmd.Parameters.AddWithValue("@genre", cmbGenre.Text)
                    cmd.Parameters.AddWithValue("@duration", CInt(txtDuration.Text))
                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Record updated successfully!")
                End Using
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        'Dim query As String = "UPDATE `musicstudio_db`.`tracks_tbl` SET `title` = @title,  `artist` = @artist, `genre` = @genre, `duration` = @duration   WHERE (`id` = @id)"
        'Try
        '    Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=musicstudio_db;")
        '        conn.Open()
        '        Using cmd As New MySqlCommand(query, conn)
        '            cmd.Parameters.AddWithValue("@id", CInt(txtHiddenID.Text))
        '            cmd.Parameters.AddWithValue("@title", txtTrackTitle.Text)
        '            cmd.Parameters.AddWithValue("@artist", txtArtist.Text)
        '            cmd.Parameters.AddWithValue("@genre", cmbGenre.Text)
        '            cmd.Parameters.AddWithValue("@duration", CInt(txtDuration.Text))
        '            cmd.ExecuteNonQuery()
        '            MessageBox.Show("Record updated successfully!")
        '        End Using
        '    End Using
        'Catch ex As Exception
        '    MsgBox(ex.Message)
        'End Try
    End Sub

    Private Sub btnDeleteTrack_Click(sender As Object, e As EventArgs) Handles btnDeleteTrack.Click
        Dim query As String = "UPDATE `musicstudio_db`.`tracks_db` SET `is_deleted` = 1 WHERE `id` = @id;"
        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=musicstudio_db;")
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", CInt(txtHiddenID.Text))
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Record deleted successfully!")

            txtTrackTitle.Clear()
            txtArtist.Clear()
            cmbGenre.SelectedIndex = -1
            txtDuration.Clear()
            txtHiddenID.Clear()

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnLoadTrack_Click(sender As Object, e As EventArgs) Handles btnLoadTrack.Click
        Dim query As String = "SELECT * FROM musicstudio_db.tracks_db WHERE is_deleted=0;"
        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=musicstudio_db;")
                Dim adapter As New MySqlDataAdapter(query, conn)
                Dim table As New DataTable()
                adapter.Fill(table)
                DataGridView1.DataSource = table
                DataGridView1.Columns("id").Visible = False
                DataGridView1.Columns("is_deleted").Visible = False
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentDoubleClick
        If e.RowIndex >= 0 Then
            Dim selectedRow As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
            txtTrackTitle.Text = selectedRow.Cells("title").Value.ToString()
            txtArtist.Text = selectedRow.Cells("artist").Value.ToString()
            cmbGenre.Text = selectedRow.Cells("genre").Value.ToString()
            txtDuration.Text = selectedRow.Cells("duration").Value.ToString()
            txtHiddenID.Text = selectedRow.Cells("id").Value.ToString()
        End If
    End Sub
End Class
