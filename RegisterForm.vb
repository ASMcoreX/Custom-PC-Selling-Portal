Imports MySql.Data.MySqlClient

Public Class RegisterForm
    Public RegisteredEmail As String = ""

    Private Sub RegisterForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        UIHelper.ApplyPeakUI(Me)
        cmbRole.SelectedIndex = 0

        ' High Fidelity Layout Upgrades
        Me.Width = 1100
        Me.Height = 700
        Me.CenterToScreen()

        Me.BackgroundImage = Image.FromFile(IO.Path.Combine(Application.StartupPath, "assets\login_branding_city.png"))
        Me.BackgroundImageLayout = ImageLayout.Stretch

        Dim pnlBox As New Panel()
        pnlBox.Size = New Size(450, 560)
        pnlBox.Location = New Point((Me.Width - pnlBox.Width) \ 2, (Me.Height - pnlBox.Height) \ 2)
        pnlBox.BackColor = Color.FromArgb(24, 24, 27)

        ' Migrate Controls
        Me.Controls.Remove(lblTitle)
        Me.Controls.Remove(lblName)
        Me.Controls.Remove(txtName)
        Me.Controls.Remove(lblEmail)
        Me.Controls.Remove(txtEmail)
        Me.Controls.Remove(lblPhone)
        Me.Controls.Remove(txtPhone)
        Me.Controls.Remove(lblRole)
        Me.Controls.Remove(cmbRole)
        Me.Controls.Remove(lblPassword)
        Me.Controls.Remove(txtPassword)
        Me.Controls.Remove(btnRegister)
        Me.Controls.Remove(btnCancel)

        pnlBox.Controls.Add(lblTitle)
        pnlBox.Controls.Add(lblName)
        pnlBox.Controls.Add(txtName)
        pnlBox.Controls.Add(lblEmail)
        pnlBox.Controls.Add(txtEmail)
        pnlBox.Controls.Add(lblPhone)
        pnlBox.Controls.Add(txtPhone)
        pnlBox.Controls.Add(lblRole)
        pnlBox.Controls.Add(cmbRole)
        pnlBox.Controls.Add(lblPassword)
        pnlBox.Controls.Add(txtPassword)
        pnlBox.Controls.Add(btnRegister)
        pnlBox.Controls.Add(btnCancel)

        ' Align inside panel dynamically
        lblTitle.Location = New Point(45, 30)
        lblTitle.Font = New Font("Segoe UI", 22, FontStyle.Bold)

        Dim startY As Integer = 90
        Dim spacing As Integer = 70

        lblName.Location = New Point(70, startY)
        txtName.Location = New Point(70, startY + 30)
        txtName.Width = 320

        lblEmail.Location = New Point(70, startY + spacing)
        txtEmail.Location = New Point(70, startY + spacing + 30)
        txtEmail.Width = 320

        lblPhone.Location = New Point(70, startY + (spacing * 2))
        txtPhone.Location = New Point(70, startY + (spacing * 2) + 30)
        txtPhone.Width = 320

        lblRole.Location = New Point(70, startY + (spacing * 3))
        cmbRole.Location = New Point(70, startY + (spacing * 3) + 30)
        cmbRole.Width = 320

        lblPassword.Location = New Point(70, startY + (spacing * 4))
        txtPassword.Location = New Point(70, startY + (spacing * 4) + 30)
        txtPassword.Width = 320

        btnRegister.Location = New Point(70, startY + (spacing * 5) + 30)
        btnRegister.Width = 150
        btnCancel.Location = New Point(240, startY + (spacing * 5) + 30)
        btnCancel.Width = 150

        Me.Controls.Add(pnlBox)
        pnlBox.BringToFront()
    End Sub

    Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
        ' Grab all the text the user entered and remove any leading/trailing spaces
        Dim name As String = txtName.Text.Trim()
        Dim email As String = txtEmail.Text.Trim()
        Dim phone As String = txtPhone.Text.Trim()
        Dim role As String = cmbRole.SelectedItem.ToString() ' Dropdown for Buyer / Seller
        Dim password As String = txtPassword.Text.Trim()

        ' Ensure they didn't leave the important stuff blank
        If String.IsNullOrEmpty(name) OrElse String.IsNullOrEmpty(email) OrElse String.IsNullOrEmpty(password) Then
            MessageBox.Show("Name, Email, and Password are required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Only accept @gmail.com email addresses
        If Not email.EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase) Then
            MessageBox.Show("Please enter a valid @gmail.com email address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            ' Time to connect to the database
            Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                conn.Open()

                ' Step 1: Check if someone is already using this email
                Dim checkQuery As String = "SELECT COUNT(*) FROM Users WHERE Email = @Email"
                Using checkCmd As New MySqlCommand(checkQuery, conn)
                    checkCmd.Parameters.AddWithValue("@Email", email)
                    ' ExecuteScalar returns one single value (the count)
                    Dim count As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())
                    
                    If count > 0 Then
                        ' Oh no, someone already registered with this!
                        MessageBox.Show("Email is already registered.", "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                End Using

                ' Step 2: Insert the new user into our Users table
                Dim insertQuery As String = "INSERT INTO Users (Name, Email, Phone, Role, Password) VALUES (@Name, @Email, @Phone, @Role, @Password)"
                Using cmd As New MySqlCommand(insertQuery, conn)
                    cmd.Parameters.AddWithValue("@Name", name)
                    cmd.Parameters.AddWithValue("@Email", email)
                    ' If phone is empty, send a null value to the database; otherwise, send the phone number
                    cmd.Parameters.AddWithValue("@Phone", If(String.IsNullOrEmpty(phone), DBNull.Value, phone))
                    cmd.Parameters.AddWithValue("@Role", role)
                    cmd.Parameters.AddWithValue("@Password", password)

                    ' ExecuteNonQuery is for INSERT, UPDATE, and DELETE (because we aren't "reading" anything back)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            ' If we got here, it means the database insert worked perfectly!
            MessageBox.Show("Registration successful! You can now login.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            RegisteredEmail = email
            
            ' Tell the LoginForm that they succeeded
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As Exception
            MessageBox.Show("Error connecting to database: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        ' If they cancel, just close the screen
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub
End Class
