Imports System.Drawing
Imports System.Windows.Forms
Imports System.Runtime.InteropServices

Public Class UIHelper

    ' Windows API imports for dragging a borderless form
    <DllImport("user32.dll", CharSet:=CharSet.Auto)>
    Private Shared Sub ReleaseCapture()
    End Sub

    <DllImport("user32.dll", CharSet:=CharSet.Auto)>
    Private Shared Sub SendMessage(ByVal hWnd As IntPtr, ByVal Msg As Integer, ByVal wParam As Integer, ByVal lParam As Integer)
    End Sub

    ' Windows 11 API for Rounded Corners
    <DllImport("dwmapi.dll")>
    Private Shared Function DwmSetWindowAttribute(hwnd As IntPtr, attr As Integer, ByRef attrValue As Integer, attrSize As Integer) As Integer
    End Function

    Private Const WM_NCLBUTTONDOWN As Integer = &HA1
    Private Const HT_CAPTION As Integer = &H2

    ' Color Palette - "Peak Craziness" Cyberpunk / Dark Mode
    Public Shared ReadOnly ColorBackground As Color = Color.FromArgb(24, 24, 27)        ' Deep Zinc
    Public Shared ReadOnly ColorPanel As Color = Color.FromArgb(39, 39, 42)             ' Zinc 800
    Public Shared ReadOnly ColorAccent As Color = Color.FromArgb(99, 102, 241)          ' Indigo 500 (Neon-ish)
    Public Shared ReadOnly ColorAccentHover As Color = Color.FromArgb(129, 140, 248)    ' Indigo 400
    Public Shared ReadOnly ColorDanger As Color = Color.FromArgb(239, 68, 68)           ' Red 500
    Public Shared ReadOnly ColorText As Color = Color.FromArgb(244, 244, 245)           ' Zinc 100
    Public Shared ReadOnly ColorSubtext As Color = Color.FromArgb(161, 161, 170)        ' Zinc 400

    Public Shared Sub ApplyPeakUI(f As Form)
        ' 2. Form Geometry & Modern Borderless Base
        f.FormBorderStyle = FormBorderStyle.None
        f.BackColor = ColorBackground
        f.ForeColor = ColorText
        f.Font = New Font("Segoe UI", 10, FontStyle.Regular)

        Try
            f.Icon = New Icon(IO.Path.Combine(Application.StartupPath, "assets\app_icon.ico"))
        Catch
        End Try

        ' Inject Ultra Wide Dashboard Background 
        If f.Name <> "LoginForm" Then
            Try
                f.BackgroundImage = Image.FromFile(IO.Path.Combine(Application.StartupPath, "assets\dashboard_bg.png"))
                f.BackgroundImageLayout = ImageLayout.Stretch
            Catch
                ' Image fallback 
            End Try
        End If

        ' Apply Windows 11 Native Rounded Corners!
        Try
            Dim preference As Integer = 2 ' DWMWCP_ROUND
            DwmSetWindowAttribute(f.Handle, 33, preference, 4)
        Catch ex As Exception
            ' Feature gracefully degrades on Windows 10 / Older builds
        End Try

        ' Global Upscaling Engine
        If f.Name <> "LoginForm" AndAlso f.Name <> "RegisterForm" Then
            f.Scale(New SizeF(1.35F, 1.35F))
        End If

        ' 3. Inject Custom Native Title Bar
        Dim pnlTitle As New Panel() With {
            .Height = 40,
            .Dock = DockStyle.Top,
            .BackColor = ColorPanel
        }
        
        Dim lblTitle As New Label() With {
            .Text = f.Text,
            .ForeColor = ColorText,
            .Font = New Font("Segoe UI", 11, FontStyle.Bold),
            .AutoSize = True,
            .Location = New Point(15, 10)
        }
        pnlTitle.Controls.Add(lblTitle)

        Dim btnClose As New Button() With {
            .Text = "X",
            .Size = New Size(40, 40),
            .Location = New Point(f.Width - 40, 0),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
            .FlatStyle = FlatStyle.Flat,
            .BackColor = Color.Transparent,
            .ForeColor = ColorText,
            .Font = New Font("Segoe UI", 11, FontStyle.Bold),
            .Cursor = Cursors.Hand
        }
        btnClose.FlatAppearance.BorderSize = 0
        
        AddHandler btnClose.Click, Sub(sender, e) f.Close()
        AddHandler btnClose.MouseEnter, Sub(sender, e) 
                                            btnClose.BackColor = ColorDanger
                                            btnClose.ForeColor = Color.White
                                        End Sub
        AddHandler btnClose.MouseLeave, Sub(sender, e) 
                                            btnClose.BackColor = Color.Transparent
                                            btnClose.ForeColor = ColorText
                                        End Sub
        pnlTitle.Controls.Add(btnClose)

        ' Dragger Hook
        Dim dragHandler = Sub(sender As Object, e As MouseEventArgs)
                              If e.Button = MouseButtons.Left Then
                                  ReleaseCapture()
                                  SendMessage(f.Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0)
                              End If
                          End Sub
        AddHandler pnlTitle.MouseDown, dragHandler
        AddHandler lblTitle.MouseDown, dragHandler

        f.Controls.Add(pnlTitle)
        pnlTitle.BringToFront()

        ' Prevent overlap with title bar
        For Each c As Control In f.Controls
            If c IsNot pnlTitle AndAlso c.Dock = DockStyle.None AndAlso c.Top < 40 Then
                c.Top += 40
            End If
        Next

        ' Recursively Polish Everything
        StyleControls(f.Controls, f)
    End Sub

    Private Shared Sub StyleControls(controls As Control.ControlCollection, Optional hostForm As Form = Nothing)
        Dim tabControls As New List(Of TabControl)()

        For Each c As Control In controls
            If hostForm Is Nothing AndAlso c.FindForm() IsNot Nothing Then
                hostForm = c.FindForm()
            End If

            If TypeOf c Is Panel AndAlso c.Height = 40 AndAlso c.Dock = DockStyle.Top Then Continue For

            If TypeOf c Is Button Then
                Dim btn As Button = CType(c, Button)
                btn.FlatStyle = FlatStyle.Flat
                btn.FlatAppearance.BorderSize = 0
                
                If btn.Text.ToLower().Contains("logout") OrElse btn.Text.ToLower().Contains("delete") Then
                    btn.BackColor = ColorDanger
                Else
                    btn.BackColor = ColorAccent
                End If
                btn.ForeColor = Color.White
                btn.Font = New Font("Segoe UI", 10, FontStyle.Bold)
                btn.Cursor = Cursors.Hand

                AddHandler btn.MouseEnter, Sub(sender, e) 
                                               If btn.BackColor = ColorAccent Then btn.BackColor = ColorAccentHover
                                           End Sub
                AddHandler btn.MouseLeave, Sub(sender, e) 
                                               If btn.BackColor = ColorAccentHover Then btn.BackColor = ColorAccent
                                           End Sub

            ElseIf TypeOf c Is TextBox Then
                Dim txt As TextBox = CType(c, TextBox)
                txt.BorderStyle = BorderStyle.FixedSingle
                txt.BackColor = ColorPanel
                txt.ForeColor = ColorText
                txt.Padding = New Padding(5)

            ElseIf TypeOf c Is ComboBox Then
                Dim cmb As ComboBox = CType(c, ComboBox)
                cmb.FlatStyle = FlatStyle.Flat
                cmb.BackColor = ColorBackground ' Merges cleanly against the panel
                cmb.ForeColor = ColorText
                AddHandler cmb.KeyPress, Sub(sender, e) e.Handled = True

                ' Custom Draw for Headers
                cmb.DrawMode = DrawMode.OwnerDrawFixed
                AddHandler cmb.DrawItem, Sub(senderObj, e)
                    If e.Index < 0 Then Return
                    Dim cb As ComboBox = CType(senderObj, ComboBox)
                    Dim txt As String = cb.Items(e.Index).ToString()
                    e.DrawBackground()
                    If txt.StartsWith("---") Then
                        TextRenderer.DrawText(e.Graphics, txt, New Font(cb.Font.FontFamily, cb.Font.Size - 1, FontStyle.Bold), e.Bounds, ColorSubtext, TextFormatFlags.VerticalCenter Or TextFormatFlags.HorizontalCenter)
                    Else
                        TextRenderer.DrawText(e.Graphics, txt, cb.Font, e.Bounds, cb.ForeColor, TextFormatFlags.VerticalCenter)
                    End If
                    e.DrawFocusRectangle()
                End Sub

                ' Auto-skip headers
                AddHandler cmb.SelectedIndexChanged, Sub(senderObj, e)
                    Dim cb As ComboBox = CType(senderObj, ComboBox)
                    If cb.SelectedIndex >= 0 AndAlso cb.Items(cb.SelectedIndex).ToString().StartsWith("---") Then
                        If cb.SelectedIndex + 1 < cb.Items.Count Then
                            cb.SelectedIndex += 1 ' Auto skip below header
                        End If
                    End If
                End Sub

            ElseIf TypeOf c Is DataGridView Then
                Dim dgv As DataGridView = CType(c, DataGridView)
                dgv.BackgroundColor = ColorPanel
                dgv.BorderStyle = BorderStyle.None
                dgv.GridColor = ColorBackground
                dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
                dgv.DefaultCellStyle.BackColor = ColorPanel
                dgv.DefaultCellStyle.ForeColor = ColorText
                dgv.DefaultCellStyle.SelectionBackColor = ColorAccent
                dgv.DefaultCellStyle.SelectionForeColor = Color.White
                
                dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
                dgv.ColumnHeadersDefaultCellStyle.BackColor = ColorBackground
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = ColorAccentHover
                dgv.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
                dgv.EnableHeadersVisualStyles = False
                dgv.RowHeadersVisible = False
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                
                ' Stretch tables to fill the expanded dashboard horizontal void
                dgv.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right

            ElseIf TypeOf c Is GroupBox Then
                c.BackColor = ColorPanel
                c.ForeColor = ColorText
                StyleControls(c.Controls, hostForm) ' Recurse

            ElseIf TypeOf c Is Panel OrElse TypeOf c Is TabPage Then
                If TypeOf c Is TabPage Then 
                    Dim tp = CType(c, TabPage)
                    tp.UseVisualStyleBackColor = False
                    If hostForm IsNot Nothing AndAlso hostForm.BackgroundImage IsNot Nothing Then
                        tp.BackgroundImage = hostForm.BackgroundImage
                        tp.BackgroundImageLayout = ImageLayout.Stretch
                    End If
                    c.BackColor = ColorBackground ' WinForms TabPages turn bright grey if set to Transparent
                Else
                    c.BackColor = Color.Transparent
                End If
                c.ForeColor = ColorText
                
                StyleControls(c.Controls, hostForm) ' Recurse
                
            ElseIf TypeOf c Is TabControl Then
                tabControls.Add(CType(c, TabControl))
            ElseIf TypeOf c Is Label Then
                c.ForeColor = ColorText
                c.BackColor = Color.Transparent
            End If
        Next

        ' Completely eradicate traditional TabControl headers and native white gaps
        For Each tc In tabControls
            tc.Appearance = TabAppearance.FlatButtons
            tc.ItemSize = New Size(1, 1) ' Hides native headers safely
            tc.SizeMode = TabSizeMode.Fixed
            
            Dim pnlNav As New Panel() With {
                .Height = 45,
                .Dock = DockStyle.Top,
                .BackColor = ColorPanel
            }
            
            Dim xPos As Integer = 0
            Dim activeBtn As Button = Nothing

            For Each page As TabPage In tc.TabPages
                page.UseVisualStyleBackColor = False
                If page.BackgroundImage Is Nothing Then
                    page.BackColor = ColorBackground
                End If
                
                Dim btn As New Button() With {
                    .Text = page.Text,
                    .Size = New Size(180, 45),
                    .Location = New Point(xPos, 0),
                    .FlatStyle = FlatStyle.Flat,
                    .BackColor = ColorPanel,
                    .ForeColor = ColorSubtext,
                    .Font = New Font("Segoe UI", 11, FontStyle.Bold),
                    .Cursor = Cursors.Hand
                }
                btn.FlatAppearance.BorderSize = 0

                Dim targetPage As TabPage = page
                Dim targetBtn As Button = btn

                AddHandler btn.Click, Sub(sender, e)
                                          tc.SelectedTab = targetPage
                                          For Each b As Control In pnlNav.Controls
                                              If TypeOf b Is Button Then
                                                  b.BackColor = ColorPanel
                                                  b.ForeColor = ColorSubtext
                                              End If
                                          Next
                                          targetBtn.BackColor = ColorBackground
                                          targetBtn.ForeColor = ColorAccent
                                      End Sub
                
                pnlNav.Controls.Add(btn)
                If activeBtn Is Nothing Then activeBtn = btn
                xPos += 180
                
                ' Recurse into tab page correctly
                StyleControls(page.Controls)
            Next

            ' Insert our premium Nav header right above the TabControl inside UI tree
            tc.Parent.Controls.Add(pnlNav)
            pnlNav.BringToFront()
            tc.Dock = DockStyle.Fill
            tc.BringToFront()
            
            If activeBtn IsNot Nothing Then activeBtn.PerformClick()
        Next
    End Sub

End Class
