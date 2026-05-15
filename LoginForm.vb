Imports MySql.Data.MySqlClient

Public Class LoginForm
    Private Sub LoginForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' 1. Apply UI Theme Base
        UIHelper.ApplyPeakUI(Me)

        ' 2. Math Geometry Expansion for Full Seamless Background
        Me.Width = 1100
        Me.Height = 700
        Me.CenterToScreen()

        ' 3. Mount Image Background
        Me.BackgroundImage = Image.FromFile(IO.Path.Combine(Application.StartupPath, "assets\login_branding_city.png"))
        Me.BackgroundImageLayout = ImageLayout.Stretch

        ' 4. Create floating dark container
        Dim pnlBox As New Panel()
        pnlBox.Size = New Size(540, 420)
        pnlBox.Location = New Point((Me.Width - pnlBox.Width) \ 2, (Me.Height - pnlBox.Height) \ 2)
        pnlBox.BackColor = Color.FromArgb(24, 24, 27)
        
        ' 5. Migrate controls into panel naturally
        Me.Controls.Remove(lblTitle)
        Me.Controls.Remove(lblEmail)
        Me.Controls.Remove(txtEmail)
        Me.Controls.Remove(lblPassword)
        Me.Controls.Remove(txtPassword)
        Me.Controls.Remove(btnLogin)
        Me.Controls.Remove(btnRegister)

        pnlBox.Controls.Add(lblTitle)
        pnlBox.Controls.Add(lblEmail)
        pnlBox.Controls.Add(txtEmail)
        pnlBox.Controls.Add(lblPassword)
        pnlBox.Controls.Add(txtPassword)
        pnlBox.Controls.Add(btnLogin)
        pnlBox.Controls.Add(btnRegister)
        
        ' 6. Align relative to new floating parent
        lblTitle.Location = New Point(55, 45)
        lblTitle.Font = New Font("Segoe UI", 20, FontStyle.Bold)
        
        lblEmail.Location = New Point(110, 130)
        txtEmail.Location = New Point(110, 160)
        txtEmail.Width = 320
        
        lblPassword.Location = New Point(110, 220)
        txtPassword.Location = New Point(110, 250)
        txtPassword.Width = 320
        
        btnLogin.Location = New Point(110, 340)
        btnLogin.Width = 150
        btnRegister.Location = New Point(280, 340)
        btnRegister.Width = 150

        Me.Controls.Add(pnlBox)
        pnlBox.BringToFront()
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        ' Step 1: Get the email and password from the text boxes and remove any extra spaces
        Dim email As String = txtEmail.Text.Trim()
        Dim password As String = txtPassword.Text.Trim()

        ' Step 2: Check if the user left any fields empty
        If String.IsNullOrEmpty(email) OrElse String.IsNullOrEmpty(password) Then
            MessageBox.Show("Please enter email and password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' Step 3: Make sure the email ends with @gmail.com
        If Not email.EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase) Then
            MessageBox.Show("Please enter a valid @gmail.com email address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Step 4: Try to connect to the database and find the user
        Try
            Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                ' Open the connection so we can talk to the database
                conn.Open()
                
                ' Create our SQL query to find the user with this email and password
                Dim query As String = "SELECT UserID, Name, Role FROM Users WHERE Email = @Email AND Password = @Password"
                
                Using cmd As New MySqlCommand(query, conn)
                    ' Safely add the email and password to prevent hackers from tampering with our query
                    cmd.Parameters.AddWithValue("@Email", email)
                    cmd.Parameters.AddWithValue("@Password", password)

                    ' Run the query and get back a reader that looks at the results
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        ' If reader.Read() is true, it means we found a matching user!
                        If reader.Read() Then
                            ' Save the user's details to our global SessionManager
                            SessionManager.CurrentUserID = Convert.ToInt32(reader("UserID"))
                            SessionManager.CurrentUserName = reader("Name").ToString()
                            SessionManager.CurrentUserRole = reader("Role").ToString()

                            ' Hide the login screen
                            Me.Hide()
                            
                            ' Open the correct dashboard based on whether they are a seller or a buyer
                            If SessionManager.CurrentUserRole = "Seller" Then
                                Dim sellerDashboard As New SellerDashboardForm()
                                sellerDashboard.ShowDialog()
                            Else
                                Dim buyerDashboard As New BuyerDashboardForm()
                                buyerDashboard.ShowDialog()
                            End If
                            
                            ' Clear the text boxes so it's empty when they log out and return here
                            txtEmail.Clear()
                            txtPassword.Clear()
                            
                            ' Show the login screen again after they close their dashboard
                            Me.Show()
                        Else
                            ' If reader.Read() is false, no user was found with that email and password combination
                            MessageBox.Show("Invalid email or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            ' If something goes wrong (like the database is turned off), show an error message
            MessageBox.Show("Database Connection Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
        ' Open the registration screen so a new user can sign up
        Dim registerForm As New RegisterForm()
        
        ' If they registered successfully (DialogResult.OK), fill in their new email automatically in the login box
        If registerForm.ShowDialog() = DialogResult.OK Then
            txtEmail.Text = registerForm.RegisteredEmail
            txtPassword.Focus()
        End If
    End Sub
End Class
