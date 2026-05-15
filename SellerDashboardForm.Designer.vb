<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SellerDashboardForm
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
        Me.tabSeller = New System.Windows.Forms.TabControl()
        Me.tabAddBuild = New System.Windows.Forms.TabPage()
        Me.lblWelcome = New System.Windows.Forms.Label()
        Me.lblBuildName = New System.Windows.Forms.Label()
        Me.txtBuildName = New System.Windows.Forms.TextBox()
        Me.lblCPU = New System.Windows.Forms.Label()
        Me.cmbCPU = New System.Windows.Forms.ComboBox()
        Me.lblGPU = New System.Windows.Forms.Label()
        Me.cmbGPU = New System.Windows.Forms.ComboBox()
        Me.lblRAM = New System.Windows.Forms.Label()
        Me.cmbRAM = New System.Windows.Forms.ComboBox()
        Me.lblStorage = New System.Windows.Forms.Label()
        Me.cmbStorage = New System.Windows.Forms.ComboBox()
        Me.lblPurpose = New System.Windows.Forms.Label()
        Me.cmbPurpose = New System.Windows.Forms.ComboBox()
        Me.lblPrice = New System.Windows.Forms.Label()
        Me.txtPrice = New System.Windows.Forms.TextBox()
        Me.btnAddBuild = New System.Windows.Forms.Button()
        Me.btnLogout = New System.Windows.Forms.Button()
        Me.tabAnalytics = New System.Windows.Forms.TabPage()
        Me.dgvAnalytics = New System.Windows.Forms.DataGridView()
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.tabSeller.SuspendLayout()
        Me.tabAddBuild.SuspendLayout()
        Me.tabAnalytics.SuspendLayout()
        CType(Me.dgvAnalytics, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'tabSeller
        '
        Me.tabSeller.Controls.Add(Me.tabAddBuild)
        Me.tabSeller.Controls.Add(Me.tabAnalytics)
        Me.tabSeller.Location = New System.Drawing.Point(12, 12)
        Me.tabSeller.Name = "tabSeller"
        Me.tabSeller.SelectedIndex = 0
        Me.tabSeller.Size = New System.Drawing.Size(560, 430)
        Me.tabSeller.TabIndex = 0
        '
        'tabAddBuild
        '
        Me.tabAddBuild.Controls.Add(Me.btnLogout)
        Me.tabAddBuild.Controls.Add(Me.btnAddBuild)
        Me.tabAddBuild.Controls.Add(Me.txtPrice)
        Me.tabAddBuild.Controls.Add(Me.lblPrice)
        Me.tabAddBuild.Controls.Add(Me.cmbPurpose)
        Me.tabAddBuild.Controls.Add(Me.lblPurpose)
        Me.tabAddBuild.Controls.Add(Me.cmbStorage)
        Me.tabAddBuild.Controls.Add(Me.lblStorage)
        Me.tabAddBuild.Controls.Add(Me.cmbRAM)
        Me.tabAddBuild.Controls.Add(Me.lblRAM)
        Me.tabAddBuild.Controls.Add(Me.cmbGPU)
        Me.tabAddBuild.Controls.Add(Me.lblGPU)
        Me.tabAddBuild.Controls.Add(Me.cmbCPU)
        Me.tabAddBuild.Controls.Add(Me.lblCPU)
        Me.tabAddBuild.Controls.Add(Me.txtBuildName)
        Me.tabAddBuild.Controls.Add(Me.lblBuildName)
        Me.tabAddBuild.Controls.Add(Me.lblWelcome)
        Me.tabAddBuild.Location = New System.Drawing.Point(4, 24)
        Me.tabAddBuild.Name = "tabAddBuild"
        Me.tabAddBuild.Padding = New System.Windows.Forms.Padding(3)
        Me.tabAddBuild.Size = New System.Drawing.Size(552, 402)
        Me.tabAddBuild.TabIndex = 0
        Me.tabAddBuild.Text = "Add New Build"
        Me.tabAddBuild.UseVisualStyleBackColor = True
        '
        'lblWelcome
        '
        Me.lblWelcome.AutoSize = True
        Me.lblWelcome.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblWelcome.Location = New System.Drawing.Point(20, 20)
        Me.lblWelcome.Name = "lblWelcome"
        Me.lblWelcome.Size = New System.Drawing.Size(129, 21)
        Me.lblWelcome.TabIndex = 0
        Me.lblWelcome.Text = "Welcome, Seller"
        '
        'lblBuildName
        '
        Me.lblBuildName.AutoSize = True
        Me.lblBuildName.Location = New System.Drawing.Point(20, 70)
        Me.lblBuildName.Name = "lblBuildName"
        Me.lblBuildName.Size = New System.Drawing.Size(71, 15)
        Me.lblBuildName.TabIndex = 1
        Me.lblBuildName.Text = "Build Name:"
        '
        'txtBuildName
        '
        Me.txtBuildName.Location = New System.Drawing.Point(120, 67)
        Me.txtBuildName.Name = "txtBuildName"
        Me.txtBuildName.Size = New System.Drawing.Size(200, 23)
        Me.txtBuildName.TabIndex = 2
        '
        'lblCPU
        '
        Me.lblCPU.AutoSize = True
        Me.lblCPU.Location = New System.Drawing.Point(20, 110)
        Me.lblCPU.Name = "lblCPU"
        Me.lblCPU.Size = New System.Drawing.Size(33, 15)
        Me.lblCPU.TabIndex = 3
        Me.lblCPU.Text = "CPU:"
        '
        'cmbCPU
        '
        Me.cmbCPU.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbCPU.FormattingEnabled = True
        Me.cmbCPU.Items.AddRange(New Object() {"--- INTEL PROCESSORS ---", "  Intel Core i3 - ₹9000", "  Intel Core i5 - ₹16000", "  Intel Core i7 - ₹32000", "  Intel Core i9 - ₹50000", "  Intel Core Ultra Series - ₹45000", "--- AMD PROCESSORS ---", "  AMD Ryzen 3 - ₹8500", "  AMD Ryzen 5 - ₹15000", "  AMD Ryzen 7 - ₹30000", "  AMD Ryzen 9 - ₹48000"})
        Me.cmbCPU.Location = New System.Drawing.Point(120, 107)
        Me.cmbCPU.Name = "cmbCPU"
        Me.cmbCPU.Size = New System.Drawing.Size(200, 23)
        Me.cmbCPU.TabIndex = 4
        '
        'lblGPU
        '
        Me.lblGPU.AutoSize = True
        Me.lblGPU.Location = New System.Drawing.Point(20, 150)
        Me.lblGPU.Name = "lblGPU"
        Me.lblGPU.Size = New System.Drawing.Size(33, 15)
        Me.lblGPU.TabIndex = 5
        Me.lblGPU.Text = "GPU:"
        '
        'cmbGPU
        '
        Me.cmbGPU.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbGPU.FormattingEnabled = True
        Me.cmbGPU.Items.AddRange(New Object() {"--- NVIDIA GRAPHICS ---", "  NVIDIA GTX 1650 - ₹12000", "  NVIDIA RTX 3060 - ₹26000", "  NVIDIA RTX 4070 - ₹55000", "  NVIDIA RTX 4080 - ₹105000", "  NVIDIA RTX 4090 - ₹165000", "--- AMD GRAPHICS ---", "  AMD Radeon RX 6600 - ₹21000", "  AMD Radeon RX 7800 XT - ₹48000", "--- INTEGRATED ---", "  Integrated Graphics - ₹0"})
        Me.cmbGPU.Location = New System.Drawing.Point(120, 147)
        Me.cmbGPU.Name = "cmbGPU"
        Me.cmbGPU.Size = New System.Drawing.Size(200, 23)
        Me.cmbGPU.TabIndex = 6
        '
        'lblRAM
        '
        Me.lblRAM.AutoSize = True
        Me.lblRAM.Location = New System.Drawing.Point(20, 190)
        Me.lblRAM.Name = "lblRAM"
        Me.lblRAM.Size = New System.Drawing.Size(36, 15)
        Me.lblRAM.TabIndex = 7
        Me.lblRAM.Text = "RAM:"
        '
        'cmbRAM
        '
        Me.cmbRAM.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbRAM.FormattingEnabled = True
        Me.cmbRAM.Items.AddRange(New Object() {"8 GB - ₹1800", "16 GB - ₹3500", "32 GB - ₹7000", "64 GB - ₹14000"})
        Me.cmbRAM.Location = New System.Drawing.Point(120, 187)
        Me.cmbRAM.Name = "cmbRAM"
        Me.cmbRAM.Size = New System.Drawing.Size(200, 23)
        Me.cmbRAM.TabIndex = 8
        '
        'lblStorage
        '
        Me.lblStorage.AutoSize = True
        Me.lblStorage.Location = New System.Drawing.Point(20, 230)
        Me.lblStorage.Name = "lblStorage"
        Me.lblStorage.Size = New System.Drawing.Size(50, 15)
        Me.lblStorage.TabIndex = 9
        Me.lblStorage.Text = "Storage:"
        '
        'cmbStorage
        '
        Me.cmbStorage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbStorage.FormattingEnabled = True
        Me.cmbStorage.Items.AddRange(New Object() {"256 GB SSD - ₹1500", "512 GB SSD - ₹2800", "1 TB NVMe SSD - ₹5500", "2 TB NVMe SSD - ₹11000", "1 TB HDD - ₹3000", "2 TB HDD - ₹5000"})
        Me.cmbStorage.Location = New System.Drawing.Point(120, 227)
        Me.cmbStorage.Name = "cmbStorage"
        Me.cmbStorage.Size = New System.Drawing.Size(200, 23)
        Me.cmbStorage.TabIndex = 10
        '
        'lblPurpose
        '
        Me.lblPurpose.AutoSize = True
        Me.lblPurpose.Location = New System.Drawing.Point(20, 270)
        Me.lblPurpose.Name = "lblPurpose"
        Me.lblPurpose.Size = New System.Drawing.Size(53, 15)
        Me.lblPurpose.TabIndex = 11
        Me.lblPurpose.Text = "Purpose:"
        '
        'cmbPurpose
        '
        Me.cmbPurpose.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbPurpose.FormattingEnabled = True
        Me.cmbPurpose.Items.AddRange(New Object() {"Office Work", "Gaming"})
        Me.cmbPurpose.Location = New System.Drawing.Point(120, 267)
        Me.cmbPurpose.Name = "cmbPurpose"
        Me.cmbPurpose.Size = New System.Drawing.Size(200, 23)
        Me.cmbPurpose.TabIndex = 12
        '
        'lblPrice
        '
        Me.lblPrice.AutoSize = True
        Me.lblPrice.Location = New System.Drawing.Point(20, 310)
        Me.lblPrice.Name = "lblPrice"
        Me.lblPrice.Size = New System.Drawing.Size(36, 15)
        Me.lblPrice.TabIndex = 13
        Me.lblPrice.Text = "Price:"
        '
        'txtPrice
        '
        Me.txtPrice.Location = New System.Drawing.Point(120, 307)
        Me.txtPrice.Name = "txtPrice"
        Me.txtPrice.Size = New System.Drawing.Size(200, 23)
        Me.txtPrice.TabIndex = 14
        '
        'btnAddBuild
        '
        Me.btnAddBuild.Location = New System.Drawing.Point(120, 350)
        Me.btnAddBuild.Name = "btnAddBuild"
        Me.btnAddBuild.Size = New System.Drawing.Size(120, 30)
        Me.btnAddBuild.TabIndex = 15
        Me.btnAddBuild.Text = "List PC Build"
        Me.btnAddBuild.UseVisualStyleBackColor = True
        '
        'btnLogout
        '
        Me.btnLogout.Location = New System.Drawing.Point(440, 20)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Size = New System.Drawing.Size(80, 28)
        Me.btnLogout.TabIndex = 16
        Me.btnLogout.Text = "Logout"
        Me.btnLogout.UseVisualStyleBackColor = True
        '
        'tabAnalytics
        '
        Me.tabAnalytics.Controls.Add(Me.btnRefresh)
        Me.tabAnalytics.Controls.Add(Me.dgvAnalytics)
        Me.tabAnalytics.Location = New System.Drawing.Point(4, 24)
        Me.tabAnalytics.Name = "tabAnalytics"
        Me.tabAnalytics.Padding = New System.Windows.Forms.Padding(3)
        Me.tabAnalytics.Size = New System.Drawing.Size(552, 402)
        Me.tabAnalytics.TabIndex = 1
        Me.tabAnalytics.Text = "Sales Analytics"
        Me.tabAnalytics.UseVisualStyleBackColor = True
        '
        'dgvAnalytics
        '
        Me.dgvAnalytics.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvAnalytics.Location = New System.Drawing.Point(20, 60)
        Me.dgvAnalytics.Name = "dgvAnalytics"
        Me.dgvAnalytics.ReadOnly = True
        Me.dgvAnalytics.RowTemplate.Height = 25
        Me.dgvAnalytics.Size = New System.Drawing.Size(500, 310)
        Me.dgvAnalytics.TabIndex = 0
        '
        'btnRefresh
        '
        Me.btnRefresh.Location = New System.Drawing.Point(20, 20)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(90, 25)
        Me.btnRefresh.TabIndex = 1
        Me.btnRefresh.Text = "Refresh Data"
        Me.btnRefresh.UseVisualStyleBackColor = True
        '
        'SellerDashboardForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(584, 461)
        Me.Controls.Add(Me.tabSeller)
        Me.Name = "SellerDashboardForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Seller Dashboard"
        Me.tabSeller.ResumeLayout(False)
        Me.tabAddBuild.ResumeLayout(False)
        Me.tabAddBuild.PerformLayout()
        Me.tabAnalytics.ResumeLayout(False)
        CType(Me.dgvAnalytics, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents tabSeller As TabControl
    Friend WithEvents tabAddBuild As TabPage
    Friend WithEvents tabAnalytics As TabPage
    Friend WithEvents lblWelcome As Label
    Friend WithEvents lblBuildName As Label
    Friend WithEvents txtBuildName As TextBox
    Friend WithEvents lblCPU As Label
    Friend WithEvents cmbCPU As ComboBox
    Friend WithEvents lblGPU As Label
    Friend WithEvents cmbGPU As ComboBox
    Friend WithEvents lblRAM As Label
    Friend WithEvents cmbRAM As ComboBox
    Friend WithEvents lblStorage As Label
    Friend WithEvents cmbStorage As ComboBox
    Friend WithEvents lblPurpose As Label
    Friend WithEvents cmbPurpose As ComboBox
    Friend WithEvents lblPrice As Label
    Friend WithEvents txtPrice As TextBox
    Friend WithEvents btnAddBuild As Button
    Friend WithEvents btnLogout As Button
    Friend WithEvents dgvAnalytics As DataGridView
    Friend WithEvents btnRefresh As Button
End Class
