Imports System.Collections.Generic
Imports System.Drawing
Imports System.Linq
Imports System.Windows.Forms

Public Class frmDashboard

    Private Const SIDEBAR_EXPANDED_WIDTH As Integer = 260
    Private Const SIDEBAR_COLLAPSED_WIDTH As Integer = 76
    Private Const ANIMATION_MS As Integer = 220

    Private ReadOnly animTimer As New Timer() With {.Interval = 15}
    Private ReadOnly animClock As New Stopwatch()
    Private ReadOnly tip As New ToolTip() With {.InitialDelay = 300}
    Private animFrom, animTo As Integer
    Private isAnimating As Boolean
    Private isCollapsed As Boolean
    Private visualCollapsed As Boolean
    Private currentActiveButton As SidebarButton
    Private navButtons As SidebarButton()
    Private allButtons As SidebarButton()
    Private ReadOnly pages As New Dictionary(Of String, UserControl)

    Public Sub New()
        InitializeComponent()
        SetupSidebar()
        SetupHeader()
        ApplyCurrentUser()
        AddHandler pnlSidebar.Resize, AddressOf LayoutSidebarBottom
        LayoutSidebarBottom(Nothing, EventArgs.Empty)
        ShowPage(btnDashboard)
    End Sub

    ' ------------------------------------------------------------------ SIDEBAR
    Private Sub SetupSidebar()
        navButtons = {btnDashboard, btnInvoices, btnCustomers, btnProducts, btnReports, btnSubscription, btnSettings}
        allButtons = {btnDashboard, btnInvoices, btnCustomers, btnProducts, btnReports, btnSubscription,
                      btnSettings, btnLogout, btnToggleSidebar}

        btnDashboard.IconGlyph = ChrW(&HE80F)
        btnInvoices.IconGlyph = ChrW(&HE7C3)
        btnCustomers.IconGlyph = ChrW(&HE716)
        btnProducts.IconGlyph = ChrW(&HE7B8)
        btnReports.IconGlyph = ChrW(&HE9D2)
        btnSubscription.IconGlyph = ChrW(&HE8C7)
        btnSettings.IconGlyph = ChrW(&HE713)
        btnLogout.IconGlyph = ChrW(&HE7E8)
        btnToggleSidebar.IconGlyph = ChrW(&HE76B)

        picLogo.Image = CreateLogoMark(72)

        For Each btn In navButtons
            AddHandler btn.Click, AddressOf NavButton_Click
        Next
        AddHandler animTimer.Tick, AddressOf AnimationTimer_Tick
        SetActiveButton(btnDashboard)
    End Sub

    Private Sub ToggleSidebar()
        If isAnimating Then Return
        animFrom = pnlSidebar.Width
        animTo = If(isCollapsed, SIDEBAR_EXPANDED_WIDTH, SIDEBAR_COLLAPSED_WIDTH)
        isCollapsed = Not isCollapsed
        isAnimating = True
        animClock.Restart()
        animTimer.Start()
    End Sub

    Private Sub AnimationTimer_Tick(sender As Object, e As EventArgs)
        Dim t = Math.Min(1.0, animClock.ElapsedMilliseconds / ANIMATION_MS)
        Dim eased = 1.0 - Math.Pow(1.0 - t, 3)
        pnlSidebar.Width = CInt(animFrom + (animTo - animFrom) * eased)
        ApplyVisualState(pnlSidebar.Width < 170)
        If t >= 1.0 Then
            animTimer.Stop()
            isAnimating = False
            pnlSidebar.Width = animTo
            ApplyVisualState(isCollapsed)
        End If
    End Sub
    Private Sub ApplyPermissions()
        btnReports.Visible = Permissions.CanViewReports()
        btnSubscription.Visible = Permissions.CanOpenSubscription()
        btnSettings.Visible = Permissions.CanOpenSettings()
    End Sub

    Private Sub ApplyVisualState(collapsed As Boolean)
        If collapsed = visualCollapsed Then Return
        visualCollapsed = collapsed

        lblBrandName.Visible = Not collapsed
        lblBrandTag.Visible = Not collapsed
        lblSectionMain.Visible = Not collapsed
        lblSectionAccount.Visible = Not collapsed
        pnlDivider1.Visible = Not collapsed
        pnlDivider2.Visible = Not collapsed

        btnToggleSidebar.IconGlyph = If(collapsed, ChrW(&HE76C), ChrW(&HE76B))
        For Each btn In allButtons
            btn.IsCollapsed = collapsed
            tip.SetToolTip(btn, If(collapsed, btn.Text, ""))
        Next
        If collapsed Then tip.SetToolTip(btnToggleSidebar, "Expand sidebar (Ctrl+B)")
    End Sub

    ' ------------------------------------------------------------------ HEADER
    Private Sub SetupHeader()
        AddHandler txtSearch.TextChanged, AddressOf Search_TextChanged
        AddHandler btnNotification.Click, AddressOf Notification_Click
        AddHandler Me.Resize, AddressOf LayoutSearch
        LayoutSearch(Me, EventArgs.Empty)
    End Sub

    Private Sub LayoutSearch(sender As Object, e As EventArgs)
        Dim right = btnNotification.Left - 16
        Dim w = right - pnlSearch.Left
        If w > 120 Then pnlSearch.Width = w
    End Sub

    Private Sub Search_TextChanged(sender As Object, e As EventArgs)
        Dim page = TryCast(pnlPageHost.Controls.OfType(Of UserControl)().FirstOrDefault(), ISearchable)
        If page IsNot Nothing Then page.ApplySearch(txtSearch.Text)
    End Sub

    Private Sub Notification_Click(sender As Object, e As EventArgs)
        ' Plain loop (no LINQ needed)
        Dim overdue As Integer = 0
        For Each inv In AppData.Invoices
            If inv.Status = InvoiceStatus.Overdue Then overdue += 1
        Next

        MessageBox.Show(Me,
            If(overdue = 0, "You're all caught up.", $"{overdue} invoice(s) are overdue."),
            "Notifications", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ' ------------------------------------------------------------------ PAGES
    Private Sub NavButton_Click(sender As Object, e As EventArgs)
        Dim b = DirectCast(sender, SidebarButton)
        SetActiveButton(b)
        ShowPage(b)
    End Sub

    Private Sub SetActiveButton(btn As SidebarButton)
        currentActiveButton = btn
        For Each b In navButtons
            b.IsActive = (b Is btn)
        Next
    End Sub

    Private Sub ShowPage(btn As SidebarButton)
        AppData.Reload()
        Dim key As String = btn.Name
        Dim page As UserControl = Nothing

        If Not pages.TryGetValue(key, page) Then
            page = CreatePage(btn)
            page.Dock = DockStyle.Fill
            pages(key) = page
        End If

        If pnlPageHost.Controls.Count = 0 OrElse pnlPageHost.Controls(0) IsNot page Then
            pnlPageHost.SuspendLayout()
            pnlPageHost.Controls.Clear()
            pnlPageHost.Controls.Add(page)
            pnlPageHost.ResumeLayout()
        End If

        Dim p = TryCast(page, IPage)
        If p IsNot Nothing Then
            lblPageTitle.Text = p.Title
            lblPageSubtitle.Text = p.Subtitle
        End If

        Dim r = TryCast(page, IRefreshable)
        If r IsNot Nothing Then r.RefreshData()

        If txtSearch.TextLength > 0 Then txtSearch.Clear()
    End Sub

    ' Keeps Settings / Log out / Collapse pinned to the bottom of the sidebar
    Private Sub LayoutSidebarBottom(sender As Object, e As EventArgs)
        ' Buttons must follow the sidebar width, otherwise their icons end up
        ' outside the visible area when the sidebar is collapsed
        If allButtons IsNot Nothing Then
            For Each b In allButtons
                b.Width = pnlSidebar.ClientSize.Width
            Next
        End If

        Dim h = btnToggleSidebar.Height
        Dim gap = h \ 3

        btnToggleSidebar.Top = pnlSidebar.Height - h - gap
        btnLogout.Top = btnToggleSidebar.Top - h - gap
        btnSettings.Top = btnLogout.Top - h - 4
        lblSectionAccount.Top = btnSettings.Top - lblSectionAccount.Height - 6
        pnlDivider2.Top = lblSectionAccount.Top - 10
    End Sub

    Private Function CreatePage(btn As SidebarButton) As UserControl
        If btn Is btnDashboard Then Return New ucDashboard()
        If btn Is btnInvoices Then Return New ucInvoices()
        If btn Is btnCustomers Then Return New ucCustomers()
        If btn Is btnProducts Then Return New ucProducts()
        If btn Is btnReports Then Return New ucReports()
        If btn Is btnSubscription Then Return New ucSubscription()
        If btn Is btnSettings Then Return New ucSettings()
        Return New ucPlaceholder("Page", "", "ℹ")
    End Function

    ' Shows the signed-in user's name and role in the header
    Private Sub ApplyCurrentUser()
        If Auth.CurrentUser Is Nothing Then Return
        lblUserName.Text = Auth.CurrentUser.FullName
        lblUserRole.Text = Auth.CurrentUser.RoleLabel
    End Sub

    ' ------------------------------------------------------------------ FOOTER
    Private Sub btnToggleSidebar_Click(sender As Object, e As EventArgs) Handles btnToggleSidebar.Click
        ToggleSidebar()
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        If MessageBox.Show("Are you sure you want to log out?", "Confirm Logout",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return

        Auth.SignOut()
        Me.Hide()

        Using dlg As New frmLogin()
            If dlg.ShowDialog() = DialogResult.OK Then
                ApplyCurrentUser()
                SetActiveButton(btnDashboard)
                ShowPage(btnDashboard)
                Me.Show()
            Else
                Application.Exit()
            End If
        End Using
    End Sub

    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        If keyData = (Keys.Control Or Keys.B) Then
            ToggleSidebar()
            Return True
        End If
        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function
End Class

Public Interface IPage
    ReadOnly Property Title As String
    ReadOnly Property Subtitle As String
End Interface

Public Interface IRefreshable
    Sub RefreshData()
End Interface

Public Interface ISearchable
    Sub ApplySearch(term As String)
End Interface