Imports System.IO
Imports System.Windows.Forms
Imports MySql.Data.MySqlClient   ' Required for MySQL connection

Public Class Form1

    ' ✅ MySQL connection string for XAMPP
    Private connectionString As String = "server=localhost;userid=root;password=;database=userdb"

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Optional: Set PictureBox default style
        PictureBox1.BorderStyle = BorderStyle.FixedSingle
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage

        ' ✅ Test database connection when form loads
        TestConnection()

        ' ✅ Load users from database into DataGridView
        LoadUsers()
    End Sub

    ' ✅ Test database connection
    Private Sub TestConnection()
        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()
                MessageBox.Show("✅ Connected to XAMPP MySQL successfully!", "Connection Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End Using
        Catch ex As Exception
            MessageBox.Show("❌ Database connection failed: " & ex.Message, "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ✅ Load data from MySQL into DataGridView
    Private Sub LoadUsers()
        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()
                Dim query As String = "SELECT username, password FROM users"
                Dim adapter As New MySqlDataAdapter(query, connection)
                Dim table As New DataTable()
                adapter.Fill(table)
                DataGridView1.DataSource = table
            End Using
        Catch ex As Exception
            MessageBox.Show("Failed to load users: " & ex.Message, "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ✅ Save new user to database
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' Validate input
        If String.IsNullOrWhiteSpace(TextBox1.Text) OrElse String.IsNullOrWhiteSpace(TextBox2.Text) Then
            MessageBox.Show("Please enter Username and Password.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()
                Dim query As String = "INSERT INTO users (username, password) VALUES (@username, @password)"
                Using cmd As New MySqlCommand(query, connection)
                    cmd.Parameters.AddWithValue("@username", TextBox1.Text)
                    cmd.Parameters.AddWithValue("@password", TextBox2.Text)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("✅ User saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Reload updated data into DataGridView
            LoadUsers()

            ' Clear textboxes
            TextBox1.Clear()
            TextBox2.Clear()

        Catch ex As Exception
            MessageBox.Show("Error saving user: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ✅ Choose image button
    Private Sub btnPicture_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Using ofd As New OpenFileDialog()
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp"
            If ofd.ShowDialog() = DialogResult.OK Then
                PictureBox1.Image = Image.FromFile(ofd.FileName)
            End If
        End Using
    End Sub

End Class
