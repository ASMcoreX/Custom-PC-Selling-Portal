<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class BuyerDashboardForm
    Inherits System.Windows.Forms.Form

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

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lblWelcome = New System.Windows.Forms.Label()
        Me.btnLogout = New System.Windows.Forms.Button()
        Me.lblFilter = New System.Windows.Forms.Label()
        Me.cmbPurposeFilter = New System.Windows.Forms.ComboBox()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.dgvBuilds = New System.Windows.Forms.DataGridView()
        Me.grpCheckout = New System.Windows.Forms.GroupBox()
        Me.lblSelectedBuild = New System.Windows.Forms.Label()
        Me.lblSelectedBuildName = New System.Windows.Forms.Label()
        Me.lblCost = New System.Windows.Forms.Label()
        Me.lblTotalCost = New System.Windows.Forms.Label()
        Me.lblPaymentMode = New System.Windows.Forms.Label()
        Me.radOnline = New System.Windows.Forms.RadioButton()
        Me.radOffline = New System.Windows.Forms.RadioButton()
        Me.btnCheckout = New System.Windows.Forms.Button()
        CType(Me.dgvBuilds, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpCheckout.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblWelcome
        '
        Me.lblWelcome.AutoSize = True
        Me.lblWelcome.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblWelcome.Location = New System.Drawing.Point(20, 20)
        Me.lblWelcome.Name = "lblWelcome"
        Me.lblWelcome.Size = New System.Drawing.Size(130, 21)
        Me.lblWelcome.TabIndex = 0
        Me.lblWelcome.Text = "Welcome, Buyer"
        '
        'btnLogout
        '
        Me.btnLogout.Location = New System.Drawing.Point(580, 20)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Size = New System.Drawing.Size(80, 28)
        Me.btnLogout.TabIndex = 1
        Me.btnLogout.Text = "Logout"
        Me.btnLogout.UseVisualStyleBackColor = True
        '
        'lblFilter
        '
        Me.lblFilter.AutoSize = True
        Me.lblFilter.Location = New System.Drawing.Point(20, 70)
        Me.lblFilter.Name = "lblFilter"
        Me.lblFilter.Size = New System.Drawing.Size(102, 15)
        Me.lblFilter.TabIndex = 2
        Me.lblFilter.Text = "Filter by Purpose:"
        '
        'cmbPurposeFilter
        '
        Me.cmbPurposeFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbPurposeFilter.FormattingEnabled = True
        Me.cmbPurposeFilter.Items.AddRange(New Object() {"All", "Office Work", "Gaming"})
        Me.cmbPurposeFilter.Location = New System.Drawing.Point(130, 67)
        Me.cmbPurposeFilter.Name = "cmbPurposeFilter"
        Me.cmbPurposeFilter.Size = New System.Drawing.Size(150, 23)
        Me.cmbPurposeFilter.TabIndex = 3
        '
        'btnSearch
        '
        Me.btnSearch.Location = New System.Drawing.Point(290, 66)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(75, 25)
        Me.btnSearch.TabIndex = 4
        Me.btnSearch.Text = "Search"
        Me.btnSearch.UseVisualStyleBackColor = True
        '
        'dgvBuilds
        '
        Me.dgvBuilds.AllowUserToAddRows = False
        Me.dgvBuilds.AllowUserToDeleteRows = False
        Me.dgvBuilds.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvBuilds.Location = New System.Drawing.Point(20, 110)
        Me.dgvBuilds.MultiSelect = False
        Me.dgvBuilds.Name = "dgvBuilds"
        Me.dgvBuilds.ReadOnly = True
        Me.dgvBuilds.RowTemplate.Height = 25
        Me.dgvBuilds.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvBuilds.Size = New System.Drawing.Size(640, 200)
        Me.dgvBuilds.TabIndex = 5
        '
        'grpCheckout
        '
        Me.grpCheckout.Controls.Add(Me.btnCheckout)
        Me.grpCheckout.Controls.Add(Me.radOffline)
        Me.grpCheckout.Controls.Add(Me.radOnline)
        Me.grpCheckout.Controls.Add(Me.lblPaymentMode)
        Me.grpCheckout.Controls.Add(Me.lblTotalCost)
        Me.grpCheckout.Controls.Add(Me.lblCost)
        Me.grpCheckout.Controls.Add(Me.lblSelectedBuildName)
        Me.grpCheckout.Controls.Add(Me.lblSelectedBuild)
        Me.grpCheckout.Location = New System.Drawing.Point(20, 330)
        Me.grpCheckout.Name = "grpCheckout"
        Me.grpCheckout.Size = New System.Drawing.Size(640, 150)
        Me.grpCheckout.TabIndex = 6
        Me.grpCheckout.TabStop = False
        Me.grpCheckout.Text = "Checkout"
        '
        'lblSelectedBuild
        '
        Me.lblSelectedBuild.AutoSize = True
        Me.lblSelectedBuild.Location = New System.Drawing.Point(20, 30)
        Me.lblSelectedBuild.Name = "lblSelectedBuild"
        Me.lblSelectedBuild.Size = New System.Drawing.Size(84, 15)
        Me.lblSelectedBuild.TabIndex = 0
        Me.lblSelectedBuild.Text = "Selected Build:"
        '
        'lblSelectedBuildName
        '
        Me.lblSelectedBuildName.AutoSize = True
        Me.lblSelectedBuildName.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblSelectedBuildName.Location = New System.Drawing.Point(120, 30)
        Me.lblSelectedBuildName.Name = "lblSelectedBuildName"
        Me.lblSelectedBuildName.Size = New System.Drawing.Size(37, 15)
        Me.lblSelectedBuildName.TabIndex = 1
        Me.lblSelectedBuildName.Text = "None"
        '
        'lblCost
        '
        Me.lblCost.AutoSize = True
        Me.lblCost.Location = New System.Drawing.Point(20, 60)
        Me.lblCost.Name = "lblCost"
        Me.lblCost.Size = New System.Drawing.Size(62, 15)
        Me.lblCost.TabIndex = 2
        Me.lblCost.Text = "Total Cost:"
        '
        'lblTotalCost
        '
        Me.lblTotalCost.AutoSize = True
        Me.lblTotalCost.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblTotalCost.Location = New System.Drawing.Point(120, 60)
        Me.lblTotalCost.Name = "lblTotalCost"
        Me.lblTotalCost.Size = New System.Drawing.Size(38, 15)
        Me.lblTotalCost.TabIndex = 3
        Me.lblTotalCost.Text = "$0.00"
        '
        'lblPaymentMode
        '
        Me.lblPaymentMode.AutoSize = True
        Me.lblPaymentMode.Location = New System.Drawing.Point(20, 90)
        Me.lblPaymentMode.Name = "lblPaymentMode"
        Me.lblPaymentMode.Size = New System.Drawing.Size(90, 15)
        Me.lblPaymentMode.TabIndex = 4
        Me.lblPaymentMode.Text = "Payment Mode:"
        '
        'radOnline
        '
        Me.radOnline.AutoSize = True
        Me.radOnline.Checked = True
        Me.radOnline.Location = New System.Drawing.Point(120, 88)
        Me.radOnline.Name = "radOnline"
        Me.radOnline.Size = New System.Drawing.Size(60, 19)
        Me.radOnline.TabIndex = 5
        Me.radOnline.TabStop = True
        Me.radOnline.Text = "Online"
        Me.radOnline.UseVisualStyleBackColor = True
        '
        'radOffline
        '
        Me.radOffline.AutoSize = True
        Me.radOffline.Location = New System.Drawing.Point(190, 88)
        Me.radOffline.Name = "radOffline"
        Me.radOffline.Size = New System.Drawing.Size(61, 19)
        Me.radOffline.TabIndex = 6
        Me.radOffline.Text = "Offline"
        Me.radOffline.UseVisualStyleBackColor = True
        '
        'btnCheckout
        '
        Me.btnCheckout.Location = New System.Drawing.Point(520, 100)
        Me.btnCheckout.Name = "btnCheckout"
        Me.btnCheckout.Size = New System.Drawing.Size(100, 30)
        Me.btnCheckout.TabIndex = 7
        Me.btnCheckout.Text = "Buy PC"
        Me.btnCheckout.UseVisualStyleBackColor = True
        '
        'BuyerDashboardForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(684, 501)
        Me.Controls.Add(Me.grpCheckout)
        Me.Controls.Add(Me.dgvBuilds)
        Me.Controls.Add(Me.btnSearch)
        Me.Controls.Add(Me.cmbPurposeFilter)
        Me.Controls.Add(Me.lblFilter)
        Me.Controls.Add(Me.btnLogout)
        Me.Controls.Add(Me.lblWelcome)
        Me.Name = "BuyerDashboardForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Buyer Dashboard"
        CType(Me.dgvBuilds, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpCheckout.ResumeLayout(False)
        Me.grpCheckout.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblWelcome As Label
    Friend WithEvents btnLogout As Button
    Friend WithEvents lblFilter As Label
    Friend WithEvents cmbPurposeFilter As ComboBox
    Friend WithEvents btnSearch As Button
    Friend WithEvents dgvBuilds As DataGridView
    Friend WithEvents grpCheckout As GroupBox
    Friend WithEvents lblSelectedBuild As Label
    Friend WithEvents lblSelectedBuildName As Label
    Friend WithEvents lblCost As Label
    Friend WithEvents lblTotalCost As Label
    Friend WithEvents lblPaymentMode As Label
    Friend WithEvents radOnline As RadioButton
    Friend WithEvents radOffline As RadioButton
    Friend WithEvents btnCheckout As Button
End Class
