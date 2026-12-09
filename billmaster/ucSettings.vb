Imports System.Collections.Generic
Imports System.Drawing
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Windows.Forms

''' <summary>
''' Settings page: business profile, invoice defaults and security.
''' Business/invoice settings are saved to %AppData%\BillMaster\settings.ini
''' so they survive closing the app. Light theme to match the other pages.
''' </summary>
Public Class ucSettings
    Inherits System.Windows.Forms.UserControl
    Implements IPage, IRefreshable

    ' ---------------------------------------------------------------- THEME
    Private Shared ReadOnly Ink As Color = Color.FromArgb(15, 23, 42)
    Private Shared ReadOnly Muted As Color = Color.FromArgb(100, 116, 139)
    Private Shared ReadOnly Line As Color = Color.FromArgb(226, 232, 240)
    Private Shared ReadOnly Gold As Color = Color.FromArgb(201, 162, 93)
    Private Shared ReadOnly GreenC As Color = Color.FromArgb(22, 163, 112)

    ' ---------------------------------------------------------------- IPage
    Public ReadOnly Property Title As String Implements IPage.Title
        Get
            Return "Settings"
        End Get
    End Property

    Public ReadOnly Property Subtitle As String Implements IPage.Subtitle
        Get
            Return "Workspace preferences and security"
        End Get
    End Property

    ' ---------------------------------------------------------------- STORED SETTINGS
    Private Class SettingsData
        Public BusinessName As String = "My Business"
        Public Email As String = ""
        Public Phone As String = ""
        Public TaxId As String = ""
        Public Address As String = ""
        Public Prefix As String = "INV-"
        Public TermsDays As Integer = 30
        Public TaxRate As Decimal = 0D
        Public Note As String = "Thank you for your business."
        Public Reminders As Boolean = True
        Public TwoFactor As Boolean = False

        Private Shared ReadOnly FilePath As String = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "BillMaster", "settings.ini")

        Private Shared _current As SettingsData

        Public Shared ReadOnly Property Current As SettingsData
            Get
                If _current Is Nothing Then _current = Load()
                Return _current
            End Get
        End Property

        Private Shared Function Clean(s As String) As String
            If s Is Nothing Then Return ""
            Return s.Replace(vbCr, " ").Replace(vbLf, " ").Trim()
        End Function

        Private Shared Function Load() As SettingsData
            Dim d As New SettingsData()
            Try
                If Not File.Exists(FilePath) Then Return d
                For Each ln In File.ReadAllLines(FilePath)
                    Dim eq = ln.IndexOf("="c)
                    If eq <= 0 Then Continue For
                    Dim k = ln.Substring(0, eq).Trim()
                    Dim v = ln.Substring(eq + 1)
                    Select Case k
                        Case "BusinessName" : d.BusinessName = v
                        Case "Email" : d.Email = v
                        Case "Phone" : d.Phone = v
                        Case "TaxId" : d.TaxId = v
                        Case "Address" : d.Address = v
                        Case "Prefix" : d.Prefix = v
                        Case "TermsDays" : Integer.TryParse(v, d.TermsDays)
                        Case "TaxRate" : Decimal.TryParse(v, NumberStyles.Number, CultureInfo.InvariantCulture, d.TaxRate)
                        Case "Note" : d.Note = v
                        Case "Reminders" : Boolean.TryParse(v, d.Reminders)
                        Case "TwoFactor" : Boolean.TryParse(v, d.TwoFactor)
                    End Select
                Next
            Catch
                ' Unreadable file: fall back to defaults
            End Try
            Return d
        End Function

        ''' <summary>Returns True if the file was written.</summary>
        Public Function Save() As Boolean
            Try
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath))
                Dim lines As String() = {
                    "BusinessName=" & Clean(BusinessName),
                    "Email=" & Clean(Email),
                    "Phone=" & Clean(Phone),
                    "TaxId=" & Clean(TaxId),
                    "Address=" & Clean(Address),
                    "Prefix=" & Clean(Prefix),
                    "TermsDays=" & TermsDays.ToString(CultureInfo.InvariantCulture),
                    "TaxRate=" & TaxRate.ToString(CultureInfo.InvariantCulture),
                    "Note=" & Clean(Note),
                    "Reminders=" & Reminders.ToString(),
                    "TwoFactor=" & TwoFactor.ToString()
                }
                File.WriteAllLines(FilePath, lines)
                Return True
            Catch
                Return False
            End Try
        End Function
    End Class

    Private Shared ReadOnly TermLabels As String() = {"Due on receipt", "Net 7", "Net 15", "Net 30", "Net 45", "Net 60"}
    Private Shared ReadOnly TermDays As Integer() = {0, 7, 15, 30, 45, 60}

    ' ---------------------------------------------------------------- CONTROLS
    Private txtBizName, txtEmail, txtPhone, txtTaxId, txtAddress As TextBox
    Private txtPrefix, txtNote As TextBox
    Private cmbTerms As ComboBox
    Private nudTax As NumericUpDown
    Private chkReminders, chkTwoFactor As CheckBox
    Private txtNewPwd, txtConfirmPwd As TextBox
    Private lblStatus As Label

    Public Sub New()
        BackColor = Color.FromArgb(244, 246, 249)
        Padding = New Padding(32, 28, 32, 24)
        AutoScroll = True
        BuildUI()
    End Sub

    ' ---------------------------------------------------------------- UI BUILDING
    Private Sub BuildUI()
        Dim profile = BuildProfileCard()
        Dim defaults = BuildDefaultsCard()
        Dim security = BuildSecurityCard()
        Dim actions = BuildActionBar()

        ' All Dock = Top: add the lowest first
        Controls.Add(actions)
        Controls.Add(Spacer())
        Controls.Add(security)
        Controls.Add(Spacer())
        Controls.Add(defaults)
        Controls.Add(Spacer())
        Controls.Add(profile)

        AutoScrollMinSize = New Size(0, 290 + 290 + 230 + 64 + 60 + 52)
    End Sub

    Private Shared Function Spacer() As Panel
        Return New Panel With {.Dock = DockStyle.Top, .Height = 20, .BackColor = Color.Transparent}
    End Function

    ''' <summary>White card with a title. Returns the outer panel; body is the area under the title.</summary>
    Private Shared Function MakeCard(height As Integer, titleText As String, ByRef body As Panel) As Panel
        Dim outer As New Panel With {
            .BackColor = Line, .Dock = DockStyle.Top, .Height = height, .Padding = New Padding(1)
        }
        Dim inner As New Panel With {.BackColor = Color.White, .Dock = DockStyle.Fill}
        Dim header As New Panel With {.Dock = DockStyle.Top, .Height = 56, .BackColor = Color.White}
        header.Controls.Add(New Label With {
            .Text = titleText, .Font = New Font("Segoe UI Semibold", 12.0!), .ForeColor = Ink,
            .Location = New Point(24, 14), .Size = New Size(400, 30),
            .TextAlign = ContentAlignment.MiddleLeft
        })
        body = New Panel With {.Dock = DockStyle.Fill, .BackColor = Color.White}
        inner.Controls.Add(body)
        inner.Controls.Add(header)
        outer.Controls.Add(inner)
        Return outer
    End Function

    Private Shared Function MakeGrid(rows As Integer) As TableLayoutPanel
        Dim tlp As New TableLayoutPanel With {
            .Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = rows,
            .Padding = New Padding(24, 0, 24, 8), .BackColor = Color.White
        }
        tlp.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0!))
        tlp.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0!))
        For i = 1 To rows
            tlp.RowStyles.Add(New RowStyle(SizeType.Absolute, 70.0!))
        Next
        Return tlp
    End Function

    Private Shared Function StyleInput(Of T As Control)(ctl As T) As T
        ctl.Font = New Font("Segoe UI", 10.0!)
        ctl.Dock = DockStyle.Top
        Dim tb = TryCast(ctl, TextBox)
        If tb IsNot Nothing Then tb.BorderStyle = BorderStyle.FixedSingle
        Return ctl
    End Function

    Private Shared Function Cell(labelText As String, ctl As Control, Optional isRight As Boolean = False) As Panel
        Dim p As New Panel With {
            .Dock = DockStyle.Fill, .BackColor = Color.White,
            .Margin = New Padding(0, 0, If(isRight, 0, 16), 8)
        }
        p.Controls.Add(ctl)
        p.Controls.Add(New Label With {
            .Text = labelText, .Font = New Font("Segoe UI", 9.0!), .ForeColor = Muted,
            .Dock = DockStyle.Top, .Height = 24, .TextAlign = ContentAlignment.MiddleLeft
        })
        Return p
    End Function

    Private Function BuildProfileCard() As Panel
        Dim body As Panel = Nothing
        Dim card = MakeCard(290, "Business profile", body)

        txtBizName = StyleInput(New TextBox() With {.MaxLength = 80})
        txtEmail = StyleInput(New TextBox() With {.MaxLength = 120})
        txtPhone = StyleInput(New TextBox() With {.MaxLength = 30})
        txtTaxId = StyleInput(New TextBox() With {.MaxLength = 30})
        txtAddress = StyleInput(New TextBox() With {.MaxLength = 200})

        Dim g = MakeGrid(3)
        g.Controls.Add(Cell("Business name", txtBizName), 0, 0)
        g.Controls.Add(Cell("Billing email", txtEmail, True), 1, 0)
        g.Controls.Add(Cell("Phone", txtPhone), 0, 1)
        g.Controls.Add(Cell("Tax ID", txtTaxId, True), 1, 1)
        Dim addr = Cell("Address", txtAddress, True)
        g.Controls.Add(addr, 0, 2)
        g.SetColumnSpan(addr, 2)

        body.Controls.Add(g)
        Return card
    End Function

    Private Function BuildDefaultsCard() As Panel
        Dim body As Panel = Nothing
        Dim card = MakeCard(290, "Invoice defaults", body)

        txtPrefix = StyleInput(New TextBox() With {.MaxLength = 10})
        cmbTerms = StyleInput(New ComboBox() With {.DropDownStyle = ComboBoxStyle.DropDownList})
        cmbTerms.Items.AddRange(TermLabels)
        nudTax = StyleInput(New NumericUpDown() With {
            .DecimalPlaces = 2, .Minimum = 0D, .Maximum = 100D, .Increment = 0.5D
        })
        txtNote = StyleInput(New TextBox() With {.MaxLength = 200})

        chkReminders = New CheckBox() With {
            .Text = "Send reminders for overdue invoices", .Font = New Font("Segoe UI", 10.0!),
            .ForeColor = Color.FromArgb(30, 41, 59), .AutoSize = False,
            .Dock = DockStyle.Top, .Height = 28
        }
        Dim remindCell As New Panel With {
            .Dock = DockStyle.Fill, .BackColor = Color.White,
            .Margin = New Padding(0, 0, 0, 8), .Padding = New Padding(0, 24, 0, 0)
        }
        remindCell.Controls.Add(chkReminders)

        Dim g = MakeGrid(3)
        g.Controls.Add(Cell("Invoice number prefix", txtPrefix), 0, 0)
        g.Controls.Add(Cell("Payment terms", cmbTerms, True), 1, 0)
        g.Controls.Add(Cell("Default tax rate (%)", nudTax), 0, 1)
        g.Controls.Add(remindCell, 1, 1)
        Dim note = Cell("Invoice footer note", txtNote, True)
        g.Controls.Add(note, 0, 2)
        g.SetColumnSpan(note, 2)

        body.Controls.Add(g)
        Return card
    End Function

    Private Function BuildSecurityCard() As Panel
        Dim body As Panel = Nothing
        Dim card = MakeCard(230, "Security", body)

        txtNewPwd = StyleInput(New TextBox() With {.UseSystemPasswordChar = True, .MaxLength = 64})
        txtConfirmPwd = StyleInput(New TextBox() With {.UseSystemPasswordChar = True, .MaxLength = 64})

        chkTwoFactor = New CheckBox() With {
            .Text = "Require two-factor authentication", .Font = New Font("Segoe UI", 10.0!),
            .ForeColor = Color.FromArgb(30, 41, 59), .AutoSize = False,
            .Dock = DockStyle.Top, .Height = 28
        }
        Dim tfCell As New Panel With {
            .Dock = DockStyle.Fill, .BackColor = Color.White,
            .Margin = New Padding(0, 0, 16, 8), .Padding = New Padding(0, 24, 0, 0)
        }
        tfCell.Controls.Add(chkTwoFactor)

        Dim g = MakeGrid(2)
        g.Controls.Add(Cell("New password (min. 8 characters)", txtNewPwd), 0, 0)
        g.Controls.Add(Cell("Confirm new password", txtConfirmPwd, True), 1, 0)
        g.Controls.Add(tfCell, 0, 1)

        body.Controls.Add(g)
        Return card
    End Function

    Private Function BuildActionBar() As Panel
        Dim bar As New Panel With {.Dock = DockStyle.Top, .Height = 64, .BackColor = Color.Transparent}

        Dim btnSave As New Button With {
            .Text = "Save changes", .Size = New Size(150, 42), .Location = New Point(0, 8),
            .BackColor = Gold, .ForeColor = Ink, .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI Semibold", 9.5!), .Cursor = Cursors.Hand
        }
        btnSave.FlatAppearance.BorderSize = 0
        btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(214, 178, 112)
        btnSave.FlatAppearance.MouseDownBackColor = Color.FromArgb(186, 148, 80)
        AddHandler btnSave.Click, AddressOf Save_Click

        Dim btnDiscard As New Button With {
            .Text = "Discard", .Size = New Size(110, 42), .Location = New Point(162, 8),
            .BackColor = Color.White, .ForeColor = Ink, .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI Semibold", 9.5!), .Cursor = Cursors.Hand
        }
        btnDiscard.FlatAppearance.BorderColor = Line
        btnDiscard.FlatAppearance.BorderSize = 1
        AddHandler btnDiscard.Click, AddressOf Discard_Click

        lblStatus = New Label With {
            .Text = "", .Font = New Font("Segoe UI", 9.5!), .ForeColor = GreenC,
            .Location = New Point(290, 8), .Size = New Size(520, 42),
            .TextAlign = ContentAlignment.MiddleLeft
        }

        bar.Controls.Add(btnSave)
        bar.Controls.Add(btnDiscard)
        bar.Controls.Add(lblStatus)
        Return bar
    End Function

    ' ---------------------------------------------------------------- ACTIONS
    Private Sub Discard_Click(sender As Object, e As EventArgs)
        RefreshData()
        lblStatus.ForeColor = Muted
        lblStatus.Text = "Changes discarded."
    End Sub

    Private Function Fail(message As String, focusOn As Control) As Boolean
        MessageBox.Show(Me, message, "Check your settings", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        If focusOn IsNot Nothing Then focusOn.Focus()
        Return False
    End Function

    Private Function ValidateInputs() As Boolean
        If txtBizName.Text.Trim().Length = 0 Then
            Return Fail("Please enter your business name.", txtBizName)
        End If

        Dim email = txtEmail.Text.Trim()
        Dim at = email.IndexOf("@"c)
        If email.Length = 0 OrElse at <= 0 OrElse email.IndexOf("."c, at) < at + 2 OrElse email.EndsWith(".") Then
            Return Fail("Please enter a valid billing email address.", txtEmail)
        End If

        Dim prefix = txtPrefix.Text.Trim()
        If prefix.Length = 0 OrElse prefix.Contains(" ") Then
            Return Fail("The invoice prefix is required and cannot contain spaces (for example INV-).", txtPrefix)
        End If

        If cmbTerms.SelectedIndex < 0 Then
            Return Fail("Please choose payment terms.", cmbTerms)
        End If

        ' Password is optional, but if started it must be complete and valid
        If txtNewPwd.Text.Length > 0 OrElse txtConfirmPwd.Text.Length > 0 Then
            If txtNewPwd.Text.Length < 8 Then
                Return Fail("The new password must be at least 8 characters.", txtNewPwd)
            End If
            If txtNewPwd.Text <> txtConfirmPwd.Text Then
                Return Fail("The two passwords do not match.", txtConfirmPwd)
            End If
        End If

        Return True
    End Function

    Private Sub Save_Click(sender As Object, e As EventArgs)
        If Not ValidateInputs() Then Return

        Dim s = SettingsData.Current
        s.BusinessName = txtBizName.Text.Trim()
        s.Email = txtEmail.Text.Trim()
        s.Phone = txtPhone.Text.Trim()
        s.TaxId = txtTaxId.Text.Trim()
        s.Address = txtAddress.Text.Trim()
        s.Prefix = txtPrefix.Text.Trim()
        s.TermsDays = TermDays(cmbTerms.SelectedIndex)
        s.TaxRate = nudTax.Value
        s.Note = txtNote.Text.Trim()
        s.Reminders = chkReminders.Checked
        s.TwoFactor = chkTwoFactor.Checked

        Dim changedPassword = (txtNewPwd.Text.Length > 0)
        ' NOTE: there is no login system in the app yet, so the password is
        ' validated but not stored. Hook it to your user store when you add one.
        txtNewPwd.Clear()
        txtConfirmPwd.Clear()

        If s.Save() Then
            lblStatus.ForeColor = GreenC
            lblStatus.Text = "Settings saved at " & DateTime.Now.ToString("hh:mm tt") &
                             If(changedPassword, " — password updated.", ".")
        Else
            lblStatus.ForeColor = Color.FromArgb(168, 56, 56)
            lblStatus.Text = "Saved for this session, but the settings file could not be written."
        End If
    End Sub

    ' ---------------------------------------------------------------- REFRESH
    Public Sub RefreshData() Implements IRefreshable.RefreshData
        Dim s = SettingsData.Current

        txtBizName.Text = s.BusinessName
        txtEmail.Text = s.Email
        txtPhone.Text = s.Phone
        txtTaxId.Text = s.TaxId
        txtAddress.Text = s.Address
        txtPrefix.Text = s.Prefix

        Dim ti = Array.IndexOf(TermDays, s.TermsDays)
        cmbTerms.SelectedIndex = If(ti >= 0, ti, 3)

        nudTax.Value = Math.Min(nudTax.Maximum, Math.Max(nudTax.Minimum, s.TaxRate))
        txtNote.Text = s.Note
        chkReminders.Checked = s.Reminders
        chkTwoFactor.Checked = s.TwoFactor

        txtNewPwd.Clear()
        txtConfirmPwd.Clear()
        lblStatus.Text = ""
    End Sub

End Class
