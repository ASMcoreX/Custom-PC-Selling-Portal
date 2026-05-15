Imports MySql.Data.MySqlClient

Public Class BuyerDashboardForm
    Private SelectedBuildID As Integer = 0
    Private SelectedPrice As Decimal = 0

    Private Sub BuyerDashboardForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        UIHelper.ApplyPeakUI(Me)
        lblWelcome.Text = "Welcome, " & SessionManager.CurrentUserName
        cmbPurposeFilter.SelectedIndex = 0
        LoadBuilds()
    End Sub

    Private Sub LoadBuilds()
        ' Try connecting to the database and showing the computers
        Try
            Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                conn.Open()
                ' We get the basic computer information and also join with the Users table to find out who the seller is
                Dim query As String = "SELECT b.BuildID, b.BuildName, b.CPU, b.GPU, b.RAM, b.Storage, b.Purpose, b.Price, u.Name as SellerName " &
                                     "FROM PC_Build b JOIN Users u ON b.SellerID = u.UserID"

                ' If the user selected a specific purpose (like "Gaming"), we add a WHERE clause to filter the results limit
                If cmbPurposeFilter.SelectedIndex > 0 Then
                    query &= " WHERE b.Purpose = @Purpose"
                End If

                Using cmd As New MySqlCommand(query, conn)
                    ' Safely insert the filter value into the query if they selected one
                    If cmbPurposeFilter.SelectedIndex > 0 Then
                        cmd.Parameters.AddWithValue("@Purpose", cmbPurposeFilter.SelectedItem.ToString())
                    End If

                    ' Load the data into a DataTable (which acts like a virtual spreadsheet)
                    Dim dt As New DataTable()
                    Using adapter As New MySqlDataAdapter(cmd)
                        adapter.Fill(dt)
                    End Using
                    
                    ' Show that data in our DataGridView (the visual table on our screen)
                    dgvBuilds.DataSource = dt
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Failed to load generic builds: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        LoadBuilds()
    End Sub

    Private Sub dgvBuilds_SelectionChanged(sender As Object, e As EventArgs) Handles dgvBuilds.SelectionChanged
        If dgvBuilds.SelectedRows.Count > 0 Then
            Dim row As DataGridViewRow = dgvBuilds.SelectedRows(0)
            SelectedBuildID = Convert.ToInt32(row.Cells("BuildID").Value)
            lblSelectedBuildName.Text = row.Cells("BuildName").Value.ToString()
            SelectedPrice = Convert.ToDecimal(row.Cells("Price").Value)
            lblTotalCost.Text = SelectedPrice.ToString("C2")
        Else
            SelectedBuildID = 0
            lblSelectedBuildName.Text = "None"
            SelectedPrice = 0
            lblTotalCost.Text = "$0.00"
        End If
    End Sub

    Private Sub btnCheckout_Click(sender As Object, e As EventArgs) Handles btnCheckout.Click
        ' Make sure they actually clicked on a computer first
        If SelectedBuildID = 0 Then
            MessageBox.Show("Please select a PC build to purchase.", "Checkout Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Check which radio button is selected to figure out how they want to pay
        Dim paymentMode As String = If(radOnline.Checked, "Online", "Offline")

        Try
            Using conn As MySqlConnection = DatabaseHelper.GetConnection()
                conn.Open()
                ' Log this purchase into our Transaction_Log table so we can track sales
                Dim query As String = "INSERT INTO Transaction_Log (BuyerID, BuildID, PurchaseMode, TotalAmount) " &
                                     "VALUES (@BuyerID, @BuildID, @PurchaseMode, @TotalAmount)"
                Using cmd As New MySqlCommand(query, conn)
                    ' Insert all purchase details securely
                    cmd.Parameters.AddWithValue("@BuyerID", SessionManager.CurrentUserID)
                    cmd.Parameters.AddWithValue("@BuildID", SelectedBuildID)
                    cmd.Parameters.AddWithValue("@PurchaseMode", paymentMode)
                    cmd.Parameters.AddWithValue("@TotalAmount", SelectedPrice)

                    ' Run the command (ExecuteNonQuery is used when we don't expect data back)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Purchase successful! Thank you for buying.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Transaction Failed: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        SessionManager.CurrentUserID = 0
        SessionManager.CurrentUserName = ""
        SessionManager.CurrentUserRole = ""
        Me.Close()
    End Sub
End Class
