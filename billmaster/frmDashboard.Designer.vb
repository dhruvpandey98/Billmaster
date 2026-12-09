Imports System.Drawing
Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmDashboard
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.pnlSidebar = New Panel()
        Me.picLogo = New PictureBox()
        Me.lblBrandName = New Label()
        Me.lblBrandTag = New Label()
        Me.pnlDivider1 = New Panel()
        Me.lblSectionMain = New Label()
        Me.btnDashboard = New SidebarButton()
        Me.btnInvoices = New SidebarButton()
        Me.btnCustomers = New SidebarButton()
        Me.btnProducts = New SidebarButton()
        Me.btnReports = New SidebarButton()
        Me.btnSubscription = New SidebarButton()
        Me.pnlDivider2 = New Panel()
        Me.lblSectionAccount = New Label()
        Me.btnSettings = New SidebarButton()
        Me.btnLogout = New SidebarButton()
        Me.btnToggleSidebar = New SidebarButton()
        Me.pnlContent = New Panel()
        Me.pnlPageHost = New Panel()
        Me.pnlHeader = New Panel()
        Me.pnlHeaderLine = New Panel()
        Me.lblPageTitle = New Label()
        Me.lblPageSubtitle = New Label()
        Me.pnlSearch = New Panel()
        Me.lblSearchIcon = New Label()
        Me.txtSearch = New TextBox()
        Me.btnNotification = New Button()
        Me.picUser = New PictureBox()
        Me.lblUserName = New Label()
        Me.lblUserRole = New Label()
        Me.btnMinimize = New Button()
        Me.btnClose = New Button()
        Me.pnlStatusbar = New Panel()
        Me.pnlStatusLine = New Panel()
        Me.lblStatusDot = New Label()
        Me.lblStatus = New Label()
        Me.lblVersion = New Label()

        Me.pnlSidebar.SuspendLayout()
        CType(Me.picLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlContent.SuspendLayout()
        Me.pnlHeader.SuspendLayout()
        Me.pnlSearch.SuspendLayout()
        CType(Me.picUser, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlStatusbar.SuspendLayout()
        Me.SuspendLayout()

        ' pnlSidebar
        Me.pnlSidebar.BackColor = Color.FromArgb(15, 23, 42)
        Me.pnlSidebar.Controls.Add(Me.picLogo)
        Me.pnlSidebar.Controls.Add(Me.lblBrandName)
        Me.pnlSidebar.Controls.Add(Me.lblBrandTag)
        Me.pnlSidebar.Controls.Add(Me.pnlDivider1)
        Me.pnlSidebar.Controls.Add(Me.lblSectionMain)
        Me.pnlSidebar.Controls.Add(Me.btnDashboard)
        Me.pnlSidebar.Controls.Add(Me.btnInvoices)
        Me.pnlSidebar.Controls.Add(Me.btnCustomers)
        Me.pnlSidebar.Controls.Add(Me.btnProducts)
        Me.pnlSidebar.Controls.Add(Me.btnReports)
        Me.pnlSidebar.Controls.Add(Me.btnSubscription)
        Me.pnlSidebar.Controls.Add(Me.pnlDivider2)
        Me.pnlSidebar.Controls.Add(Me.lblSectionAccount)
        Me.pnlSidebar.Controls.Add(Me.btnSettings)
        Me.pnlSidebar.Controls.Add(Me.btnLogout)
        Me.pnlSidebar.Controls.Add(Me.btnToggleSidebar)
        Me.pnlSidebar.Dock = DockStyle.Left
        Me.pnlSidebar.Location = New Point(0, 0)
        Me.pnlSidebar.Name = "pnlSidebar"
        Me.pnlSidebar.Size = New Size(260, 900)
        Me.pnlSidebar.TabIndex = 0

        ' picLogo / lblBrandName / lblBrandTag
        Me.picLogo.BackColor = Color.Transparent
        Me.picLogo.Location = New Point(24, 22)
        Me.picLogo.Name = "picLogo"
        Me.picLogo.Size = New Size(36, 36)
        Me.picLogo.SizeMode = PictureBoxSizeMode.Zoom
        Me.picLogo.TabStop = False

        Me.lblBrandName.Font = New Font("Segoe UI Semibold", 13.0!, FontStyle.Regular, GraphicsUnit.Point)
        Me.lblBrandName.ForeColor = Color.White
        Me.lblBrandName.Location = New Point(70, 20)
        Me.lblBrandName.Name = "lblBrandName"
        Me.lblBrandName.Size = New Size(170, 24)
        Me.lblBrandName.Text = "BillMaster"
        Me.lblBrandName.TextAlign = ContentAlignment.MiddleLeft

        Me.lblBrandTag.Font = New Font("Segoe UI", 8.5!, FontStyle.Regular, GraphicsUnit.Point)
        Me.lblBrandTag.ForeColor = Color.FromArgb(201, 162, 93)
        Me.lblBrandTag.Location = New Point(71, 43)
        Me.lblBrandTag.Name = "lblBrandTag"
        Me.lblBrandTag.Size = New Size(170, 16)
        Me.lblBrandTag.Text = "Billing suite"
        Me.lblBrandTag.TextAlign = ContentAlignment.MiddleLeft

        ' Dividers & Sections
        Me.pnlDivider1.BackColor = Color.FromArgb(32, 42, 62)
        Me.pnlDivider1.Location = New Point(24, 80)
        Me.pnlDivider1.Name = "pnlDivider1"
        Me.pnlDivider1.Size = New Size(212, 1)

        Me.lblSectionMain.Font = New Font("Segoe UI Semibold", 8.5!, FontStyle.Regular, GraphicsUnit.Point)
        Me.lblSectionMain.ForeColor = Color.FromArgb(116, 128, 148)
        Me.lblSectionMain.Location = New Point(28, 94)
        Me.lblSectionMain.Name = "lblSectionMain"
        Me.lblSectionMain.Size = New Size(200, 18)
        Me.lblSectionMain.Text = "Workspace"
        Me.lblSectionMain.TextAlign = ContentAlignment.MiddleLeft

        ' nav buttons (CRITICAL: These Names map to the pages)
        Me.btnDashboard.Location = New Point(0, 120)
        Me.btnDashboard.Name = "btnDashboard"
        Me.btnDashboard.Text = "Dashboard"
        Me.btnDashboard.Size = New Size(260, 44)

        Me.btnInvoices.Location = New Point(0, 168)
        Me.btnInvoices.Name = "btnInvoices"
        Me.btnInvoices.Text = "Invoices"
        Me.btnInvoices.Size = New Size(260, 44)

        Me.btnCustomers.Location = New Point(0, 216)
        Me.btnCustomers.Name = "btnCustomers"
        Me.btnCustomers.Text = "Customers"
        Me.btnCustomers.Size = New Size(260, 44)

        Me.btnProducts.Location = New Point(0, 264)
        Me.btnProducts.Name = "btnProducts"
        Me.btnProducts.Text = "Products"
        Me.btnProducts.Size = New Size(260, 44)

        Me.btnReports.Location = New Point(0, 312)
        Me.btnReports.Name = "btnReports"
        Me.btnReports.Text = "Reports"
        Me.btnReports.Size = New Size(260, 44)

        Me.btnSubscription.Location = New Point(0, 360)
        Me.btnSubscription.Name = "btnSubscription"
        Me.btnSubscription.Text = "Subscription"
        Me.btnSubscription.Size = New Size(260, 44)

        Me.pnlDivider2.BackColor = Color.FromArgb(32, 42, 62)
        Me.pnlDivider2.Location = New Point(24, 704)
        Me.pnlDivider2.Name = "pnlDivider2"
        Me.pnlDivider2.Size = New Size(212, 1)

        Me.lblSectionAccount.Font = New Font("Segoe UI Semibold", 8.5!, FontStyle.Regular, GraphicsUnit.Point)
        Me.lblSectionAccount.ForeColor = Color.FromArgb(116, 128, 148)
        Me.lblSectionAccount.Location = New Point(28, 714)
        Me.lblSectionAccount.Name = "lblSectionAccount"
        Me.lblSectionAccount.Size = New Size(200, 18)
        Me.lblSectionAccount.Text = "Account"
        Me.lblSectionAccount.TextAlign = ContentAlignment.MiddleLeft

        Me.btnSettings.Location = New Point(0, 738)
        Me.btnSettings.Name = "btnSettings"
        Me.btnSettings.Text = "Settings"
        Me.btnSettings.Size = New Size(260, 44)

        Me.btnLogout.Location = New Point(0, 786)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Text = "Log out"
        Me.btnLogout.Size = New Size(260, 44)
        Me.btnLogout.IsDanger = True

        Me.btnToggleSidebar.Location = New Point(0, 844)
        Me.btnToggleSidebar.Name = "btnToggleSidebar"
        Me.btnToggleSidebar.Text = "Collapse"
        Me.btnToggleSidebar.Size = New Size(260, 44)

        ' pnlContent
        Me.pnlContent.BackColor = Color.FromArgb(244, 246, 249)
        Me.pnlContent.Controls.Add(Me.pnlPageHost)
        Me.pnlContent.Controls.Add(Me.pnlHeader)
        Me.pnlContent.Controls.Add(Me.pnlStatusbar)
        Me.pnlContent.Dock = DockStyle.Fill
        Me.pnlContent.Location = New Point(260, 0)
        Me.pnlContent.Name = "pnlContent"
        Me.pnlContent.Size = New Size(1340, 900)
        Me.pnlContent.TabIndex = 1

        Me.pnlPageHost.BackColor = Color.FromArgb(244, 246, 249)
        Me.pnlPageHost.Dock = DockStyle.Fill
        Me.pnlPageHost.Name = "pnlPageHost"
        Me.pnlPageHost.TabIndex = 2

        ' pnlHeader
        Me.pnlHeader.BackColor = Color.White
        Me.pnlHeader.Controls.Add(Me.pnlHeaderLine)
        Me.pnlHeader.Controls.Add(Me.lblPageTitle)
        Me.pnlHeader.Controls.Add(Me.lblPageSubtitle)
        Me.pnlHeader.Controls.Add(Me.pnlSearch)
        Me.pnlHeader.Controls.Add(Me.btnNotification)
        Me.pnlHeader.Controls.Add(Me.picUser)
        Me.pnlHeader.Controls.Add(Me.lblUserName)
        Me.pnlHeader.Controls.Add(Me.lblUserRole)
        Me.pnlHeader.Controls.Add(Me.btnMinimize)
        Me.pnlHeader.Controls.Add(Me.btnClose)
        Me.pnlHeader.Dock = DockStyle.Top
        Me.pnlHeader.Location = New Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New Size(1340, 76)
        Me.pnlHeader.TabIndex = 0

        Me.pnlHeaderLine.BackColor = Color.FromArgb(226, 232, 240)
        Me.pnlHeaderLine.Dock = DockStyle.Bottom
        Me.pnlHeaderLine.Name = "pnlHeaderLine"
        Me.pnlHeaderLine.Size = New Size(1340, 1)

        Me.lblPageTitle.Name = "lblPageTitle"
        Me.lblPageTitle.Text = "Dashboard"
        Me.lblPageTitle.Font = New Font("Segoe UI Semibold", 15.0!)
        Me.lblPageTitle.ForeColor = Color.FromArgb(15, 23, 42)
        Me.lblPageTitle.Location = New Point(32, 14)
        Me.lblPageTitle.Size = New Size(280, 30)
        Me.lblPageTitle.TextAlign = ContentAlignment.MiddleLeft

        Me.lblPageSubtitle.Name = "lblPageSubtitle"
        Me.lblPageSubtitle.Text = "Your billing activity at a glance"
        Me.lblPageSubtitle.Font = New Font("Segoe UI", 9.0!)
        Me.lblPageSubtitle.ForeColor = Color.FromArgb(100, 116, 139)
        Me.lblPageSubtitle.Location = New Point(33, 44)
        Me.lblPageSubtitle.Size = New Size(280, 18)
        Me.lblPageSubtitle.TextAlign = ContentAlignment.MiddleLeft

        ' Search
        Me.pnlSearch.BackColor = Color.FromArgb(241, 245, 249)
        Me.pnlSearch.Controls.Add(Me.lblSearchIcon)
        Me.pnlSearch.Controls.Add(Me.txtSearch)
        Me.pnlSearch.Location = New Point(320, 18)
        Me.pnlSearch.Name = "pnlSearch"
        Me.pnlSearch.Size = New Size(560, 40)
        Me.pnlSearch.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        Me.pnlSearch.TabIndex = 2

        Me.lblSearchIcon.Name = "lblSearchIcon"
        Me.lblSearchIcon.Text = "🔍"
        Me.lblSearchIcon.Font = New Font("Segoe UI Emoji", 10.0!)
        Me.lblSearchIcon.ForeColor = Color.FromArgb(100, 116, 139)
        Me.lblSearchIcon.Location = New Point(12, 8)
        Me.lblSearchIcon.Size = New Size(28, 24)
        Me.lblSearchIcon.TextAlign = ContentAlignment.MiddleCenter

        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.PlaceholderText = "Search…"
        Me.txtSearch.Location = New Point(46, 10)
        Me.txtSearch.Size = New Size(500, 20)
        Me.txtSearch.BackColor = Color.FromArgb(241, 245, 249)
        Me.txtSearch.ForeColor = Color.FromArgb(30, 41, 59)
        Me.txtSearch.BorderStyle = BorderStyle.None
        Me.txtSearch.Font = New Font("Segoe UI", 10.0!)

        Me.btnNotification.Name = "btnNotification"
        Me.btnNotification.Text = "🔔"
        Me.btnNotification.Font = New Font("Segoe UI Emoji", 12.0!)
        Me.btnNotification.Size = New Size(40, 40)
        Me.btnNotification.Location = New Point(1000, 18)
        Me.btnNotification.FlatStyle = FlatStyle.Flat
        Me.btnNotification.FlatAppearance.BorderSize = 0
        Me.btnNotification.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249)
        Me.btnNotification.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240)
        Me.btnNotification.BackColor = Color.White
        Me.btnNotification.ForeColor = Color.FromArgb(71, 85, 105)
        Me.btnNotification.Cursor = Cursors.Hand
        Me.btnNotification.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Me.btnNotification.TabStop = False

        Me.picUser.Name = "picUser"
        Me.picUser.Size = New Size(40, 40)
        Me.picUser.Location = New Point(1062, 18)
        Me.picUser.SizeMode = PictureBoxSizeMode.Zoom
        Me.picUser.BackColor = Color.FromArgb(226, 232, 240)
        Me.picUser.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Me.picUser.TabStop = False

        Me.lblUserName.Name = "lblUserName"
        Me.lblUserName.Text = "Administrator"
        Me.lblUserName.Font = New Font("Segoe UI Semibold", 9.5!)
        Me.lblUserName.Location = New Point(1110, 19)
        Me.lblUserName.Size = New Size(130, 20)
        Me.lblUserName.ForeColor = Color.FromArgb(15, 23, 42)
        Me.lblUserName.Anchor = AnchorStyles.Top Or AnchorStyles.Right

        Me.lblUserRole.Name = "lblUserRole"
        Me.lblUserRole.Text = "Account owner"
        Me.lblUserRole.Font = New Font("Segoe UI", 8.5!)
        Me.lblUserRole.Location = New Point(1110, 39)
        Me.lblUserRole.Size = New Size(130, 18)
        Me.lblUserRole.ForeColor = Color.FromArgb(100, 116, 139)
        Me.lblUserRole.Anchor = AnchorStyles.Top Or AnchorStyles.Right

        Me.btnMinimize.Name = "btnMinimize"
        Me.btnMinimize.Text = "–"
        Me.btnMinimize.Font = New Font("Segoe UI", 11.0!)
        Me.btnMinimize.Size = New Size(46, 30)
        Me.btnMinimize.Location = New Point(1248, 0)
        Me.btnMinimize.FlatStyle = FlatStyle.Flat
        Me.btnMinimize.FlatAppearance.BorderSize = 0
        Me.btnMinimize.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249)
        Me.btnMinimize.BackColor = Color.White
        Me.btnMinimize.ForeColor = Color.FromArgb(71, 85, 105)
        Me.btnMinimize.Cursor = Cursors.Hand
        Me.btnMinimize.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Me.btnMinimize.TabStop = False
        Me.btnMinimize.UseVisualStyleBackColor = False

        Me.btnClose.Name = "btnClose"
        Me.btnClose.Text = "✕"
        Me.btnClose.Font = New Font("Segoe UI Symbol", 9.0!)
        Me.btnClose.Size = New Size(46, 30)
        Me.btnClose.Location = New Point(1294, 0)
        Me.btnClose.FlatStyle = FlatStyle.Flat
        Me.btnClose.FlatAppearance.BorderSize = 0
        Me.btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 226, 226)
        Me.btnClose.BackColor = Color.White
        Me.btnClose.ForeColor = Color.FromArgb(71, 85, 105)
        Me.btnClose.Cursor = Cursors.Hand
        Me.btnClose.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Me.btnClose.TabStop = False
        Me.btnClose.UseVisualStyleBackColor = False

        ' pnlStatusbar
        Me.pnlStatusbar.BackColor = Color.White
        Me.pnlStatusbar.Controls.Add(Me.pnlStatusLine)
        Me.pnlStatusbar.Controls.Add(Me.lblStatusDot)
        Me.pnlStatusbar.Controls.Add(Me.lblStatus)
        Me.pnlStatusbar.Controls.Add(Me.lblVersion)
        Me.pnlStatusbar.Dock = DockStyle.Bottom
        Me.pnlStatusbar.Location = New Point(0, 868)
        Me.pnlStatusbar.Name = "pnlStatusbar"
        Me.pnlStatusbar.Size = New Size(1340, 32)

        Me.pnlStatusLine.BackColor = Color.FromArgb(226, 232, 240)
        Me.pnlStatusLine.Dock = DockStyle.Top
        Me.pnlStatusLine.Name = "pnlStatusLine"
        Me.pnlStatusLine.Size = New Size(1340, 1)

        Me.lblStatusDot.AutoSize = False
        Me.lblStatusDot.Font = New Font("Segoe UI", 8.0!)
        Me.lblStatusDot.ForeColor = Color.FromArgb(34, 139, 94)
        Me.lblStatusDot.Location = New Point(28, 6)
        Me.lblStatusDot.Name = "lblStatusDot"
        Me.lblStatusDot.Size = New Size(16, 22)
        Me.lblStatusDot.Text = "●"
        Me.lblStatusDot.TextAlign = ContentAlignment.MiddleCenter

        Me.lblStatus.AutoSize = False
        Me.lblStatus.Font = New Font("Segoe UI", 8.5!)
        Me.lblStatus.ForeColor = Color.FromArgb(100, 116, 139)
        Me.lblStatus.Location = New Point(46, 6)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New Size(500, 22)
        Me.lblStatus.Text = "Connected. All changes saved."
        Me.lblStatus.TextAlign = ContentAlignment.MiddleLeft

        Me.lblVersion.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Me.lblVersion.AutoSize = False
        Me.lblVersion.Font = New Font("Segoe UI", 8.5!)
        Me.lblVersion.ForeColor = Color.FromArgb(148, 163, 184)
        Me.lblVersion.Location = New Point(1160, 6)
        Me.lblVersion.Name = "lblVersion"
        Me.lblVersion.Size = New Size(152, 22)
        Me.lblVersion.Text = "BillMaster 1.0"
        Me.lblVersion.TextAlign = ContentAlignment.MiddleRight

        ' Form
        Me.AutoScaleDimensions = New SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = AutoScaleMode.Dpi
        Me.BackColor = Color.FromArgb(244, 246, 249)
        Me.ClientSize = New Size(1600, 900)
        Me.Controls.Add(Me.pnlContent)
        Me.Controls.Add(Me.pnlSidebar)
        Me.DoubleBuffered = True
        Me.Font = New Font("Segoe UI", 9.0!)
        Me.FormBorderStyle = FormBorderStyle.None
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.MinimumSize = New Size(1280, 720)
        Me.Name = "frmDashboard"
        Me.ShowIcon = False
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Text = "BillMaster - Professional Billing Software"

        Me.pnlSidebar.ResumeLayout(False)
        CType(Me.picLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlContent.ResumeLayout(False)
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlSearch.ResumeLayout(False)
        Me.pnlSearch.PerformLayout()
        CType(Me.picUser, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlStatusbar.ResumeLayout(False)
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents pnlSidebar As Panel
    Friend WithEvents picLogo As PictureBox
    Friend WithEvents lblBrandName As Label
    Friend WithEvents lblBrandTag As Label
    Friend WithEvents pnlDivider1 As Panel
    Friend WithEvents lblSectionMain As Label
    Friend WithEvents btnDashboard As SidebarButton
    Friend WithEvents btnInvoices As SidebarButton
    Friend WithEvents btnCustomers As SidebarButton
    Friend WithEvents btnProducts As SidebarButton
    Friend WithEvents btnReports As SidebarButton
    Friend WithEvents btnSubscription As SidebarButton
    Friend WithEvents pnlDivider2 As Panel
    Friend WithEvents lblSectionAccount As Label
    Friend WithEvents btnSettings As SidebarButton
    Friend WithEvents btnLogout As SidebarButton
    Friend WithEvents btnToggleSidebar As SidebarButton
    Friend WithEvents pnlContent As Panel
    Friend WithEvents pnlPageHost As Panel
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents pnlHeaderLine As Panel
    Friend WithEvents lblPageTitle As Label
    Friend WithEvents lblPageSubtitle As Label
    Friend WithEvents pnlSearch As Panel
    Friend WithEvents lblSearchIcon As Label
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents btnNotification As Button
    Friend WithEvents picUser As PictureBox
    Friend WithEvents lblUserName As Label
    Friend WithEvents lblUserRole As Label
    Friend WithEvents btnMinimize As Button
    Friend WithEvents btnClose As Button
    Friend WithEvents pnlStatusbar As Panel
    Friend WithEvents pnlStatusLine As Panel
    Friend WithEvents lblStatusDot As Label
    Friend WithEvents lblStatus As Label
    Friend WithEvents lblVersion As Label
End Class