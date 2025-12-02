Imports Org.BouncyCastle.Crypto.Macs
Imports MySql.Data.MySqlClient

Public Class Form1
    Dim conn As MySqlConnection
    Dim Command As MySqlCommand
    Private Sub Palitandawname_Click(sender As Object, e As EventArgs) Handles Palitandawname.Click
        conn = New MySqlConnection
        conn.ConnectionString = "server=localhost;userid=root;password=root;database=crud_demo_db;"

        Try
            conn.Open()
            MessageBox.Show("Connected")
        Catch ex As Exception
            MessageBox.Show("Conection Failed;" & ex.Message)
            conn.Close()
        End Try


    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim query As String = "INSERT INTO `crud_demo_db`.`students_tbl` (`Name`,`Email`, `Age`) VALUES (@name, @email, @age);"
        Try
            Using Conn As MySqlConnection = New MySqlConnection("server=localhost;userid=root;password=root;database=crud_demo_db;")

                Conn.Open()
                Using cmd As New MySqlCommand(query, Conn)
                    cmd.Parameters.AddWithValue("@name", TextBoxName.Text)
                    cmd.Parameters.AddWithValue("@age", CInt(TextBoxAge.Text))
                    cmd.Parameters.AddWithValue("@email", TextBoxEmail.Text)
                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Record Inserted Successfully")
                    TextBoxName.Clear()
                    TextBoxAge.Clear()
                    TextBoxEmail.Clear()
                End Using
            End Using

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles ReadButton.Click
        Dim query As String = "SELECT * FROM crud_demo_db.students_tbl WHERE IS_DELETED =0;"
        Try
            Using Conn As MySqlConnection = New MySqlConnection("server=localhost;userid=root;password=root;database=crud_demo_db;")
                Dim adapter As New MySqlDataAdapter(query, Conn)
                Dim table As New DataTable()
                adapter.Fill(table)

                DataGridView1.DataSource = table
                DataGridView1.Columns("ID").Visible = False
                DataGridView1.Columns("IS_DELETED").Visible = False
            End Using


        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentDoubleClick
        If e.RowIndex >= 0 Then
            Dim Selecterow As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
            TextBoxName.Text = Selecterow.Cells("Name").Value.ToString()
            TextBoxEmail.Text = Selecterow.Cells("Email").Value.ToString()
            TextBoxAge.Text = Selecterow.Cells("Age").Value.ToString()
            TextBoxHiddenID.Text = Selecterow.Cells("ID").Value.ToString()
        End If
    End Sub

    Private Sub ButtonUpdate_Click(sender As Object, e As EventArgs) Handles ButtonUpdate.Click
        Dim query As String = "UPDATE `crud_demo_db`.`students_tbl` 
SET `Name`=@name,
`Email`=@email, 
`Age`=@age
WHERE (`ID`=@id);"
        Try
            Using Conn As MySqlConnection = New MySqlConnection("server=localhost;userid=root;password=root;database=crud_demo_db;")

                Conn.Open()
                Using cmd As New MySqlCommand(query, Conn)
                    cmd.Parameters.AddWithValue("@id", CInt(TextBoxHiddenID.Text))
                    cmd.Parameters.AddWithValue("@name", TextBoxName.Text)
                    cmd.Parameters.AddWithValue("@email", TextBoxEmail.Text)
                    cmd.Parameters.AddWithValue("@age", CInt(TextBoxAge.Text))
                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Record Updated Successfully")
                    TextBoxName.Clear()
                    TextBoxAge.Clear()
                    TextBoxEmail.Clear()
                    TextBoxHiddenID.Clear()
                End Using
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub DeleteButton_Click(sender As Object, e As EventArgs) Handles DeLeteButton.Click
        ' Dim query As String = " DELETE FROM `crud_demo_db`.`students_tbl` WHERE (`ID` = @id);"
        Dim query As String = " UPDATE `crud_demo_db`.`students_tbl`
          SET IS_DELETED = 1 
        WHERE (`ID` = @id);"
        Try
            Using Conn As MySqlConnection = New MySqlConnection("server=localhost;userid=root;password=root;database=crud_demo_db;")


                Conn.Open()
                Using cmd As New MySqlCommand(query, Conn)
                    cmd.Parameters.AddWithValue("@id", CInt(TextBoxHiddenID.Text))
                    cmd.Parameters.AddWithValue("@name", TextBoxName.Text)
                    cmd.Parameters.AddWithValue("@email", TextBoxEmail.Text)
                    cmd.Parameters.AddWithValue("@age", CInt(TextBoxAge.Text))
                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Record Deleted Successfully")
                    TextBoxName.Clear()
                    TextBoxAge.Clear()
                    TextBoxEmail.Clear()
                    TextBoxHiddenID.Clear()
                End Using
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class
