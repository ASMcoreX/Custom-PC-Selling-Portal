Imports MySql.Data.MySqlClient

Public Class SellerDashboardForm
    Private lblTotalRevenueVal As Label
    Private lblTotalUnitsVal As Label
    Private lblBestSellerVal As Label

    Private dgvLeaderboard As DataGridView
    Private btnRefreshLeaderboard As Button

    Private Sub SellerDashboardForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        BuildKPIPanels()
        BuildLeaderboardTab()
        UIHelper.ApplyPeakUI(Me)
        lblWelcome.Text = "Welcome, " & SessionManager.CurrentUserName
        cmbCPU.SelectedIndex = 1
        cmbGPU.SelectedIndex = 1
        cmbRAM.SelectedIndex = 0
        cmbStorage.SelectedIndex = 0
        cmbPurpose.SelectedIndex = 0

        CalculateTotalCost()

        ' Load up visual dashboards
        LoadAnalytics()
        LoadLeaderboard()
    End Sub

    Private Sub BuildLeaderboardTab()
        Dim tabLeaderboard As New TabPage() With {
            .Name = "tabLeaderboard",
            .Text = "All Sellers Ranking",
            .BackColor = UIHelper.ColorBackground
        }

        btnRefreshLeaderboard = New Button() With {
            .Text = "Refresh Ranks",
            .Size = New Size(110, 25),
            .Location = New Point(20, 20)
        }
        AddHandler btnRefreshLeaderboard.Click, AddressOf LoadLeaderboard

        dgvLeaderboard = New DataGridView() With {
            .Location = New Point(20, 60),
            .Size = New Size(500, 310),
            .ReadOnly = True,
            .AllowUserToAddRows = False
        }

        tabLeaderboard.Controls.Add(btnRefreshLeaderboard)
        tabLeaderboard.Controls.Add(dgvLeaderboard)
        tabSeller.TabPages.Add(tabLeaderboard)
    End Sub

    Private Sub LoadLeaderboard(Optional sender As Object = Nothing, Optional e As EventArgs = Nothing)
        Try
            Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                conn.Open()
                Dim query As String = "SELECT u.Name as SellerName, u.Email as SellerEmail, COUNT(DISTINCT b.BuildID) as TotalBuildsListed, COALESCE(SUM(t.TotalAmount), 0) as TotalRevenue " &
                                     "FROM Users u " &
                                     "INNER JOIN PC_Build b ON u.UserID = b.SellerID " &
                                     "LEFT JOIN Transaction_Log t ON b.BuildID = t.BuildID " &
                                     "WHERE u.Role = 'Seller' " &
                                     "GROUP BY u.UserID, u.Name, u.Email " &
                                     "ORDER BY TotalRevenue DESC"
                Using cmd As New MySqlCommand(query, conn)
                    Dim dt As New DataTable()
                    Using adapter As New MySqlDataAdapter(cmd)
                        adapter.Fill(dt)
                    End Using
                    dgvLeaderboard.DataSource = dt
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Failed to load leaderboard: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Dropdown_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbCPU.SelectedIndexChanged, cmbGPU.SelectedIndexChanged, cmbRAM.SelectedIndexChanged, cmbStorage.SelectedIndexChanged
        CalculateTotalCost()
    End Sub

    Private Sub CalculateTotalCost()
        Dim total As Decimal = 0
        total += GetCostFromDropdown(cmbCPU)
        total += GetCostFromDropdown(cmbGPU)
        total += GetCostFromDropdown(cmbRAM)
        total += GetCostFromDropdown(cmbStorage)
        txtPrice.Text = total.ToString()
    End Sub

    Private Function GetCostFromDropdown(cmb As ComboBox) As Decimal
        If cmb.SelectedIndex < 0 Then Return 0
        Dim txt As String = cmb.SelectedItem.ToString()
        If txt.StartsWith("---") Then Return 0
        
        Dim parts = txt.Split("-"c)
        If parts.Length > 1 Then
            Dim priceText As String = parts.Last().Replace("₹", "").Trim()
            Dim price As Decimal = 0
            If Decimal.TryParse(priceText, price) Then
                Return price
            End If
        End If
        Return 0
    End Function

    Private Function GetNameFromDropdown(cmb As ComboBox) As String
        If cmb.SelectedIndex < 0 Then Return ""
        Dim txt As String = cmb.SelectedItem.ToString()
        If txt.StartsWith("---") Then Return ""
        
        Dim parts = txt.Split("-"c)
        If parts.Length > 1 Then
            Return String.Join("-", parts.Take(parts.Length - 1)).Trim()
        End If
        Return txt.Trim()
    End Function

    Private Sub BuildKPIPanels()
        ' Reposition default constraints cleanly to fit dashboards, anchoring dynamically
        btnRefresh.Location = New Point(20, 120)
        dgvAnalytics.Location = New Point(20, 160)
        dgvAnalytics.Height -= 100

        ' KPI 1: Revenue
        Dim gb1 As New GroupBox() With { .Size = New Size(160, 80), .Location = New Point(20, 20), .Text = "Total Revenue" }
        lblTotalRevenueVal = New Label() With { .Text = "₹0.00", .Location = New Point(15, 35), .Font = New Font("Segoe UI", 12, FontStyle.Bold), .AutoSize = True }
        gb1.Controls.Add(lblTotalRevenueVal)

        ' KPI 2: Units
        Dim gb2 As New GroupBox() With { .Size = New Size(120, 80), .Location = New Point(190, 20), .Text = "Units Sold" }
        lblTotalUnitsVal = New Label() With { .Text = "0", .Location = New Point(15, 35), .Font = New Font("Segoe UI", 12, FontStyle.Bold), .AutoSize = True }
        gb2.Controls.Add(lblTotalUnitsVal)

        ' KPI 3: Best Seller
        Dim gb3 As New GroupBox() With { .Size = New Size(220, 80), .Location = New Point(320, 20), .Text = "Most Popular Build" }
        lblBestSellerVal = New Label() With { .Text = "N/A", .Location = New Point(15, 35), .Font = New Font("Segoe UI", 12, FontStyle.Bold), .AutoSize = True }
        gb3.Controls.Add(lblBestSellerVal)

        tabAnalytics.Controls.Add(gb1)
        tabAnalytics.Controls.Add(gb2)
        tabAnalytics.Controls.Add(gb3)
    End Sub

    Private Sub btnAddBuild_Click(sender As Object, e As EventArgs) Handles btnAddBuild.Click
        ' Grab the text from the inputs
        Dim buildName As String = txtBuildName.Text.Trim()
        Dim priceText As String = txtPrice.Text.Trim()
        Dim price As Decimal

        ' Check if they left anything blank
        If String.IsNullOrEmpty(buildName) OrElse String.IsNullOrEmpty(priceText) Then
            MessageBox.Show("Please enter Build Name and Price.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Try to convert the price into a Decimal (number with decimals). If it fails, show an error.
        If Not Decimal.TryParse(priceText, price) Then
            MessageBox.Show("Please enter a valid numeric Price.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            ' Save the new computer build into the database
            Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                conn.Open()
                Dim query As String = "INSERT INTO PC_Build (SellerID, BuildName, CPU, GPU, RAM, Storage, Purpose, Price) " &
                                     "VALUES (@SellerID, @BuildName, @CPU, @GPU, @RAM, @Storage, @Purpose, @Price)"
                Using cmd As New MySqlCommand(query, conn)
                    ' Fill in the details from the dropdown menus (SelectedItem) and text boxes
                    cmd.Parameters.AddWithValue("@SellerID", SessionManager.CurrentUserID)
                    cmd.Parameters.AddWithValue("@BuildName", buildName)
                    cmd.Parameters.AddWithValue("@CPU", GetNameFromDropdown(cmbCPU))
                    cmd.Parameters.AddWithValue("@GPU", GetNameFromDropdown(cmbGPU))
                    cmd.Parameters.AddWithValue("@RAM", GetNameFromDropdown(cmbRAM))
                    cmd.Parameters.AddWithValue("@Storage", GetNameFromDropdown(cmbStorage))
                    cmd.Parameters.AddWithValue("@Purpose", cmbPurpose.SelectedItem.ToString())
                    cmd.Parameters.AddWithValue("@Price", price)
                    
                    ' Execute the query to save it
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            ' Show success and clear the text boxes
            MessageBox.Show("PC Build listed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtBuildName.Clear()
            txtPrice.Clear()
        Catch ex As Exception
            MessageBox.Show("Database Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LoadAnalytics()
        Try
            ' This connects to the database to figure out how many computers were sold by this seller
            Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                conn.Open()
                ' Find how many times components were sold and calculate total revenue
                Dim query As String = "SELECT b.BuildName, b.Purpose, COUNT(t.TransactionID) as UnitsSold, SUM(t.TotalAmount) as TotalRevenue " &
                                     "FROM PC_Build b " &
                                     "LEFT JOIN Transaction_Log t ON b.BuildID = t.BuildID " &
                                     "WHERE b.SellerID = @SellerID " &
                                     "GROUP BY b.BuildName, b.Purpose " &
                                     "ORDER BY UnitsSold DESC"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@SellerID", SessionManager.CurrentUserID)
                    Dim dt As New DataTable()
                    
                    ' Fill the virtual table (DataTable) with the analytics results
                    Using adapter As New MySqlDataAdapter(cmd)
                        adapter.Fill(dt)
                    End Using
                    
                    ' Update mathematical UI logic
                    If dt.Rows.Count > 0 Then
                        Dim totalRev As Decimal = 0
                        Dim totalUnits As Integer = 0
                        Dim bestSeller As String = dt.Rows(0)("BuildName").ToString()

                        For Each row As DataRow In dt.Rows
                            If Not IsDBNull(row("TotalRevenue")) Then totalRev += Convert.ToDecimal(row("TotalRevenue"))
                            If Not IsDBNull(row("UnitsSold")) Then totalUnits += Convert.ToInt32(row("UnitsSold"))
                        Next
                        
                        lblTotalRevenueVal.Text = "₹" & totalRev.ToString("N2")
                        lblTotalUnitsVal.Text = totalUnits.ToString()
                        lblBestSellerVal.Text = bestSeller
                    Else
                        lblTotalRevenueVal.Text = "₹0.00"
                        lblTotalUnitsVal.Text = "0"
                        lblBestSellerVal.Text = "N/A"
                    End If

                    ' Connect the virtual table to the screen (Data Grid View)
                    dgvAnalytics.DataSource = dt
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Failed to load analytics: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadAnalytics()
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        SessionManager.CurrentUserID = 0
        SessionManager.CurrentUserName = ""
        SessionManager.CurrentUserRole = ""
        Me.Close()
    End Sub

    Private blurOverlay As PictureBox

    Private Sub ComboBox_DropDown(sender As Object, e As EventArgs) Handles cmbCPU.DropDown, cmbGPU.DropDown, cmbRAM.DropDown, cmbStorage.DropDown, cmbPurpose.DropDown
        Dim activeCmb As ComboBox = CType(sender, ComboBox)
        Dim container As Control = tabAddBuild
        
        RemoveBlurEffect(container)
        
        Dim bmp As New Bitmap(container.Width, container.Height)
        container.DrawToBitmap(bmp, container.ClientRectangle)
        
        Using g As Graphics = Graphics.FromImage(bmp)
            Using b As New SolidBrush(Color.FromArgb(180, 0, 0, 0))
                g.FillRectangle(b, container.ClientRectangle)
            End Using
        End Using

        blurOverlay = New PictureBox() With {
            .Size = container.Size,
            .Location = New Point(0, 0),
            .Image = bmp,
            .BackColor = Color.Transparent
        }
        
        container.Controls.Add(blurOverlay)
        blurOverlay.BringToFront()
        activeCmb.BringToFront()
        
        Dim labelName As String = "lbl" & activeCmb.Name.Substring(3)
        Dim activeLbl As Control = container.Controls(labelName)
        If activeLbl IsNot Nothing Then activeLbl.BringToFront()
    End Sub

    Private Sub ComboBox_DropDownClosed(sender As Object, e As EventArgs) Handles cmbCPU.DropDownClosed, cmbGPU.DropDownClosed, cmbRAM.DropDownClosed, cmbStorage.DropDownClosed, cmbPurpose.DropDownClosed
        RemoveBlurEffect(tabAddBuild)
    End Sub

    Private Sub RemoveBlurEffect(container As Control)
        If blurOverlay IsNot Nothing Then
            container.Controls.Remove(blurOverlay)
            If blurOverlay.Image IsNot Nothing Then blurOverlay.Image.Dispose()
            blurOverlay.Dispose()
            blurOverlay = Nothing
        End If
    End Sub
End Class
