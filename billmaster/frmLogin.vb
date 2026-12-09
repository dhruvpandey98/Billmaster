Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.IO
Imports System.Linq
Imports System.Runtime.InteropServices
Imports System.Windows.Forms

Public Class frmLogin

    ' ---------------------------------------------------------------- THEME
    Private Shared ReadOnly Ink As Color = Color.FromArgb(15, 23, 42)
    Private Shared ReadOnly Muted As Color = Color.FromArgb(100, 116, 139)
    Private Shared ReadOnly LineC As Color = Color.FromArgb(203, 213, 225)
    Private Shared ReadOnly Gold As Color = Color.FromArgb(201, 162, 93)
    Private Shared ReadOnly Accent As Color = Color.FromArgb(59, 130, 246)
    Private Shared ReadOnly ErrorRed As Color = Color.FromArgb(185, 28, 28)

    ' ---------------------------------------------------------------- WINDOW DRAG
    <DllImport("user32.dll")> Private Shared Function ReleaseCapture() As Boolean
    End Function
    <DllImport("user32.dll")> Private Shared Function SendMessage(hWnd As IntPtr, msg As Integer, wParam As Integer, lParam As Integer) As IntPtr
    End Function
    Private Const WM_NCLBUTTONDOWN As Integer = &HA1
    Private Const HTCAPTION As Integer = 2

    ' ---------------------------------------------------------------- CONTROLS
    Private pnlLeft, pnlRight As Panel
    Private hostUser, hostPass As Panel
    Private txtUser, txtPass As TextBox
    Private lblShow As Label
    Private chkRemember As CheckBox
    Private lblMessage As Label
    Private btnSignIn As Button
    Private ReadOnly lockTimer As New Timer() With {.Interval = 1000}

    Private Shared ReadOnly RememberFile As String = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "BillMaster", "login.txt")

    Public Sub New()
        InitializeComponent()
        BuildUI()
        AddHandler lockTimer.Tick, AddressOf LockTimer_Tick
        LoadRememberedUser()
    End Sub

    Private Sub frmLogin_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        If txtUser.Text.Length > 0 Then txtPass.Focus() Else txtUser.Focus()
    End Sub

    ' ---------------------------------------------------------------- UI
    Private Sub BuildUI()
        BuildLeftPanel()
        BuildRightPanel()
        Controls.Add(pnlRight)
        Controls.Add(pnlLeft)
        AcceptButton = btnSignIn
    End Sub

    Private Sub BuildLeftPanel()
        pnlLeft = New Panel With {.Dock = DockStyle.Left, .Width = 380, .BackColor = Ink}
        AddHandler pnlLeft.Paint, AddressOf Left_Paint
        AddHandler pnlLeft.MouseDown, AddressOf DragWindow

        Dim logo As New PictureBox With {
            .Image = CreateLogoMark(112), .SizeMode = PictureBoxSizeMode.Zoom,
            .Size = New Size(56, 56), .Location = New Point(48, 56), .BackColor = Color.Transparent
        }
        pnlLeft.Controls.Add(logo)
        pnlLeft.Controls.Add(MakeLabel("BillMaster", New Font("Segoe UI Semibold", 20.0!), Color.White, 48, 124, 280, 36))
        pnlLeft.Controls.Add(MakeLabel("Billing suite", New Font("Segoe UI", 10.0!), Gold, 50, 160, 200, 22))

        pnlLeft.Controls.Add(MakeLabel("Invoicing,", New Font("Segoe UI Semibold", 24.0!), Color.White, 48, 238, 300, 44))
        pnlLeft.Controls.Add(MakeLabel("simplified.", New Font("Segoe UI Semibold", 24.0!), Gold, 48, 280, 300, 44))
        pnlLeft.Controls.Add(MakeLabel("Create invoices, track payments and see how your business is doing, all in one place.",
                                       New Font("Segoe UI", 10.0!), Color.FromArgb(148, 163, 184), 50, 338, 290, 66))

        Dim y = 426
        For Each f In {"Fast invoice creation", "Customer and product records", "Clear monthly reports"}
            pnlLeft.Controls.Add(MakeLabel(ChrW(&H2713) & "   " & f, New Font("Segoe UI", 9.5!),
                                           Color.FromArgb(203, 213, 225), 50, y, 300, 22))
            y += 26
        Next

        pnlLeft.Controls.Add(MakeLabel("BillMaster 1.0", New Font("Segoe UI", 8.5!),
                                       Color.FromArgb(100, 116, 139), 50, 520, 200, 20))
    End Sub

    Private Sub Left_Paint(sender As Object, e As PaintEventArgs)
        Using br As New LinearGradientBrush(pnlLeft.ClientRectangle,
                                            Color.FromArgb(15, 23, 42), Color.FromArgb(30, 41, 86), 60.0F)
            e.Graphics.FillRectangle(br, pnlLeft.ClientRectangle)
        End Using
    End Sub

    Private Sub BuildRightPanel()
        pnlRight = New Panel With {.Dock = DockStyle.Fill, .BackColor = Color.White}

        ' Close button (the window has no title bar)
        Dim lblClose As New Label With {
            .Text = ChrW(&H2715), .Font = New Font("Segoe UI", 11.0!), .ForeColor = Muted,
            .Size = New Size(40, 36), .TextAlign = ContentAlignment.MiddleCenter,
            .Cursor = Cursors.Hand, .Anchor = AnchorStyles.Top Or AnchorStyles.Right
        }
        AddHandler lblClose.Click, Sub() Cancel_Click()
        AddHandler lblClose.MouseEnter, Sub() lblClose.ForeColor = ErrorRed
        AddHandler lblClose.MouseLeave, Sub() lblClose.ForeColor = Muted
        AddHandler pnlRight.Resize, Sub() lblClose.Location = New Point(pnlRight.Width - lblClose.Width - 8, 6)
        pnlRight.Controls.Add(lblClose)
        lblClose.Location = New Point(470, 6)

        Const X As Integer = 70
        Const W As Integer = 380

        pnlRight.Controls.Add(MakeLabel("Welcome back", New Font("Segoe UI Semibold", 22.0!), Ink, X - 2, 84, W, 42))
        pnlRight.Controls.Add(MakeLabel("Sign in to your BillMaster workspace", New Font("Segoe UI", 10.0!), Muted, X, 128, W, 22))

        ' Username
        pnlRight.Controls.Add(MakeLabel("Username", New Font("Segoe UI Semibold", 9.0!), Color.FromArgb(51, 65, 85), X, 178, W, 20))
        hostUser = MakeInputHost(X, 202, W)
        txtUser = MakeTextBox(hostUser, 0)
        pnlRight.Controls.Add(hostUser)

        ' Password
        pnlRight.Controls.Add(MakeLabel("Password", New Font("Segoe UI Semibold", 9.0!), Color.FromArgb(51, 65, 85), X, 262, W, 20))
        hostPass = MakeInputHost(X, 286, W)
        txtPass = MakeTextBox(hostPass, 56)
        txtPass.UseSystemPasswordChar = True
        AddHandler txtPass.KeyUp, AddressOf Pass_KeyUp

        lblShow = New Label With {
            .Text = "Show", .Font = New Font("Segoe UI Semibold", 9.0!), .ForeColor = Muted,
            .Size = New Size(48, 44), .Location = New Point(W - 52, 0),
            .TextAlign = ContentAlignment.MiddleCenter, .Cursor = Cursors.Hand
        }
        AddHandler lblShow.Click, AddressOf ToggleShowPassword
        hostPass.Controls.Add(lblShow)
        pnlRight.Controls.Add(hostPass)

        ' Remember / forgot
        chkRemember = New CheckBox With {
            .Text = "Remember username", .Font = New Font("Segoe UI", 9.0!), .ForeColor = Color.FromArgb(51, 65, 85),
            .AutoSize = True, .Location = New Point(X, 346), .Cursor = Cursors.Hand
        }
        pnlRight.Controls.Add(chkRemember)

        Dim lblForgot As New Label With {
            .Text = "Forgot password?", .Font = New Font("Segoe UI", 9.0!), .ForeColor = Accent,
            .Size = New Size(110, 22), .Location = New Point(X + W - 110, 347),
            .TextAlign = ContentAlignment.MiddleRight, .Cursor = Cursors.Hand
        }
        AddHandler lblForgot.Click, Sub()
                                        MessageBox.Show(Me, "Please contact your administrator to reset your password.",
                                                        "Forgot password", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                    End Sub
        pnlRight.Controls.Add(lblForgot)

        ' Message line
        lblMessage = New Label With {
            .Text = "", .Font = New Font("Segoe UI", 9.0!), .ForeColor = ErrorRed,
            .Location = New Point(X, 382), .Size = New Size(W, 40), .TextAlign = ContentAlignment.MiddleLeft
        }
        pnlRight.Controls.Add(lblMessage)

        ' Sign in
        btnSignIn = New Button With {
            .Text = "Sign in", .Size = New Size(W, 46), .Location = New Point(X, 432),
            .BackColor = Gold, .ForeColor = Ink, .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI Semibold", 10.5!), .Cursor = Cursors.Hand
        }
        btnSignIn.FlatAppearance.BorderSize = 0
        btnSignIn.FlatAppearance.MouseOverBackColor = Color.FromArgb(214, 178, 112)
        btnSignIn.FlatAppearance.MouseDownBackColor = Color.FromArgb(186, 148, 80)
        AddHandler btnSignIn.Click, AddressOf SignIn_Click
        pnlRight.Controls.Add(btnSignIn)
    End Sub

    Private Shared Function MakeLabel(text As String, f As Font, c As Color,
                                      x As Integer, y As Integer, w As Integer, h As Integer) As Label
        Return New Label With {
            .Text = text, .Font = f, .ForeColor = c, .BackColor = Color.Transparent,
            .Location = New Point(x, y), .Size = New Size(w, h), .AutoSize = False
        }
    End Function

    ' Rounded-look input: a panel with a drawn border that turns blue on focus
    Private Function MakeInputHost(x As Integer, y As Integer, w As Integer) As Panel
        Dim host As New Panel With {
            .Location = New Point(x, y), .Size = New Size(w, 44), .BackColor = Color.FromArgb(248, 250, 252)
        }
        AddHandler host.Paint, Sub(s, e)
                                   Dim focused = TypeOf host.Tag Is Boolean AndAlso CBool(host.Tag)
                                   Using p As New Pen(If(focused, Accent, LineC), If(focused, 2.0F, 1.0F))
                                       e.Graphics.DrawRectangle(p, 0, 0, host.Width - 1, host.Height - 1)
                                   End Using
                               End Sub
        AddHandler host.Click, Sub() host.Controls.OfType(Of TextBox)().First().Focus()
        Return host
    End Function

    Private Function MakeTextBox(host As Panel, rightReserve As Integer) As TextBox
        Dim tb As New TextBox With {
            .BorderStyle = BorderStyle.None, .Font = New Font("Segoe UI", 11.0!),
            .BackColor = host.BackColor, .ForeColor = Ink,
            .Location = New Point(14, 11), .Width = host.Width - 28 - rightReserve
        }
        AddHandler tb.GotFocus, Sub()
                                    host.Tag = True
                                    host.Invalidate()
                                End Sub
        AddHandler tb.LostFocus, Sub()
                                     host.Tag = False
                                     host.Invalidate()
                                 End Sub
        host.Controls.Add(tb)
        Return tb
    End Function

    ' ---------------------------------------------------------------- ACTIONS
    Private Sub DragWindow(sender As Object, e As MouseEventArgs)
        If e.Button <> MouseButtons.Left Then Return
        ReleaseCapture()
        SendMessage(Me.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0)
    End Sub

    Private Sub ToggleShowPassword(sender As Object, e As EventArgs)
        txtPass.UseSystemPasswordChar = Not txtPass.UseSystemPasswordChar
        lblShow.Text = If(txtPass.UseSystemPasswordChar, "Show", "Hide")
        txtPass.Focus()
        txtPass.SelectionStart = txtPass.TextLength
    End Sub

    Private Sub Pass_KeyUp(sender As Object, e As KeyEventArgs)
        If lockTimer.Enabled Then Return
        If Control.IsKeyLocked(Keys.CapsLock) Then
            ShowMessage("Caps Lock is on.", Color.FromArgb(180, 83, 9))
        ElseIf lblMessage.Text = "Caps Lock is on." Then
            lblMessage.Text = ""
        End If
    End Sub

    Private Sub ShowMessage(text As String, c As Color)
        lblMessage.ForeColor = c
        lblMessage.Text = text
    End Sub

    Private Sub SignIn_Click(sender As Object, e As EventArgs)
        If lockTimer.Enabled Then Return

        Dim user = txtUser.Text.Trim()
        If user.Length = 0 Then
            ShowMessage("Please enter your username.", ErrorRed)
            txtUser.Focus()
            Return
        End If
        If txtPass.Text.Length = 0 Then
            ShowMessage("Please enter your password.", ErrorRed)
            txtPass.Focus()
            Return
        End If

        Dim msg As String = ""
        If Auth.TryLogin(user, txtPass.Text, msg) Then
            SaveRememberedUser()
            Me.DialogResult = DialogResult.OK      ' closes the dialog
        Else
            ShowMessage(msg, ErrorRed)
            txtPass.SelectAll()
            txtPass.Focus()
            If Auth.IsLocked Then StartLock()
        End If
    End Sub

    Private Sub StartLock()
        btnSignIn.Enabled = False
        btnSignIn.BackColor = Color.FromArgb(226, 232, 240)
        lockTimer.Start()
    End Sub

    Private Sub LockTimer_Tick(sender As Object, e As EventArgs)
        Dim s = Auth.LockSecondsRemaining
        If s <= 0 Then
            lockTimer.Stop()
            btnSignIn.Enabled = True
            btnSignIn.BackColor = Gold
            lblMessage.Text = ""
        Else
            ShowMessage($"Too many attempts. Try again in {s} seconds.", ErrorRed)
        End If
    End Sub

    Private Sub Cancel_Click()
        Me.DialogResult = DialogResult.Cancel
    End Sub

    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        If keyData = Keys.Escape Then
            Cancel_Click()
            Return True
        End If
        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

    ' ---------------------------------------------------------------- REMEMBER USERNAME (never the password)
    Private Sub LoadRememberedUser()
        Try
            If File.Exists(RememberFile) Then
                Dim name = File.ReadAllText(RememberFile).Trim()
                If name.Length > 0 Then
                    txtUser.Text = name
                    chkRemember.Checked = True
                End If
            End If
        Catch
            ' ignore unreadable file
        End Try
    End Sub

    Private Sub SaveRememberedUser()
        Try
            If chkRemember.Checked Then
                Directory.CreateDirectory(Path.GetDirectoryName(RememberFile))
                File.WriteAllText(RememberFile, txtUser.Text.Trim())
            ElseIf File.Exists(RememberFile) Then
                File.Delete(RememberFile)
            End If
        Catch
            ' not critical
        End Try
    End Sub

End Class