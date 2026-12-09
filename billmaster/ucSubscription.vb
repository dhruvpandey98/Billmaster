Imports System.Collections.Generic
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Linq
Imports System.Windows.Forms

''' <summary>
''' Subscription page: current plan, usage meters and plan picker.
''' Light theme to match ucDashboard / ucReports. Plan choice is kept in memory.
''' </summary>
Public Class ucSubscription
    Inherits System.Windows.Forms.UserControl
    Implements IPage, IRefreshable

    ' ---------------------------------------------------------------- THEME
    Private Shared ReadOnly Ink As Color = Color.FromArgb(15, 23, 42)
    Private Shared ReadOnly Muted As Color = Color.FromArgb(100, 116, 139)
    Private Shared ReadOnly Line As Color = Color.FromArgb(226, 232, 240)
    Private Shared ReadOnly Gold As Color = Color.FromArgb(201, 162, 93)
    Private Shared ReadOnly GreenC As Color = Color.FromArgb(22, 163, 112)
    Private Shared ReadOnly RedC As Color = Color.FromArgb(168, 56, 56)

    ' ---------------------------------------------------------------- IPage
    Public ReadOnly Property Title As String Implements IPage.Title
        Get
            Return "Subscription"
        End Get
    End Property

    Public ReadOnly Property Subtitle As String Implements IPage.Subtitle
        Get
            Return "Manage your BillMaster plan"
        End Get
    End Property

    ' ---------------------------------------------------------------- PLANS
    Private Class PlanInfo
        Public Name As String
        Public Price As Decimal
        Public Tagline As String
        Public InvoiceLimit As Integer
        Public CustomerLimit As Integer
        Public ProductLimit As Integer
        Public Features As String()
    End Class

    Private Const UNLIMITED As Integer = Integer.MaxValue

    Private Shared ReadOnly Plans As PlanInfo() = {
        New PlanInfo With {
            .Name = "Starter", .Price = 0D, .Tagline = "For getting started",
            .InvoiceLimit = 20, .CustomerLimit = 10, .ProductLimit = 25,
            .Features = {"20 invoices / month", "10 customers", "25 products", "Email support"}},
        New PlanInfo With {
            .Name = "Professional", .Price = 19D, .Tagline = "For growing businesses",
            .InvoiceLimit = 200, .CustomerLimit = 100, .ProductLimit = 500,
            .Features = {"200 invoices / month", "100 customers", "500 products", "Reports & analytics"}},
        New PlanInfo With {
            .Name = "Business", .Price = 49D, .Tagline = "For teams at scale",
            .InvoiceLimit = UNLIMITED, .CustomerLimit = UNLIMITED, .ProductLimit = UNLIMITED,
            .Features = {"Unlimited invoices", "Unlimited customers", "Unlimited products", "Priority support"}}
    }

    ' Kept shared so the choice survives while the app is open
    Private Shared currentPlan As Integer = 1

    ' ---------------------------------------------------------------- CONTROLS
    Private lblPlanName, lblPlanPrice, lblRenewal, lblStatus As Label
    Private lblInvUse, lblCustUse, lblProdUse As Label
    Private barInv, barCust, barProd As UsageBar
    Private plansTable As TableLayoutPanel

    ''' <summary>Rounded progress bar that turns gold / red as the limit gets close.</summary>
    Private Class UsageBar
        Inherits Control

        Private _value As Integer
        Private _max As Integer

        Public Sub New()
            SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.UserPaint Or
                     ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
            Height = 10
            BackColor = Color.White
        End Sub

        Public Sub SetUsage(value As Integer, max As Integer)
            _value = value
            _max = max
            Invalidate()
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            Dim g = e.Graphics
            g.Clear(BackColor)
            g.SmoothingMode = SmoothingMode.AntiAlias

            Dim r As New Rectangle(0, 0, Width - 1, Height - 1)
            If r.Width < 4 OrElse r.Height < 4 Then Return

            Using track = RoundedRect(r, r.Height \ 2)
                Using b As New SolidBrush(Color.FromArgb(226, 232, 240))
                    g.FillPath(b, track)
                End Using

                Dim ratio As Double = 0
                If _max > 0 AndAlso _max <> UNLIMITED Then ratio = Math.Min(1.0, _value / _max)

                If ratio > 0 Then
                    Dim fillW = Math.Max(r.Height, CInt(r.Width * ratio))
                    Dim c As Color = If(ratio >= 1.0, Color.FromArgb(168, 56, 56),
                                     If(ratio >= 0.8, Color.FromArgb(201, 162, 93),
                                        Color.FromArgb(22, 163, 112)))
                    g.SetClip(track)
                    Using b As New SolidBrush(c)
                        g.FillRectangle(b, 0, 0, fillW, Height)
                    End Using
                    g.ResetClip()
                End If
            End Using
        End Sub

        Private Shared Function RoundedRect(r As Rectangle, radius As Integer) As GraphicsPath
            Dim d = radius * 2
            Dim p As New GraphicsPath()
            p.AddArc(r.X, r.Y, d, d, 180, 90)
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90)
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90)
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90)
            p.CloseFigure()
            Return p
        End Function
    End Class

    Public Sub New()
        BackColor = Color.FromArgb(244, 246, 249)
        Padding = New Padding(32, 28, 32, 24)
        AutoScroll = True
        BuildUI()
    End Sub

    ' ---------------------------------------------------------------- UI
    Private Sub BuildUI()
        Dim planCard = BuildPlansCard()
        Dim usageCard = BuildUsageCard()
        Dim currentCard = BuildCurrentPlanCard()

        ' All Dock = Top: add the lowest one first
        Controls.Add(planCard)
        Controls.Add(New Panel With {.Dock = DockStyle.Top, .Height = 20, .BackColor = Color.Transparent})
        Controls.Add(usageCard)
        Controls.Add(New Panel With {.Dock = DockStyle.Top, .Height = 20, .BackColor = Color.Transparent})
        Controls.Add(currentCard)

        ' Scroll if the window is short
        AutoScrollMinSize = New Size(0, 140 + 20 + 170 + 20 + 400 + 24)
    End Sub

    Private Shared Function MakeShell(height As Integer, ByRef inner As Panel) As Panel
        Dim outer As New Panel With {
            .BackColor = Line, .Dock = DockStyle.Top, .Height = height, .Padding = New Padding(1)
        }
        inner = New Panel With {.BackColor = Color.White, .Dock = DockStyle.Fill}
        outer.Controls.Add(inner)
        Return outer
    End Function

    Private Function BuildCurrentPlanCard() As Panel
        Dim inner As Panel = Nothing
        Dim outer = MakeShell(140, inner)

        inner.Controls.Add(New Label With {
            .Text = "Current plan", .Font = New Font("Segoe UI", 9.0!), .ForeColor = Muted,
            .Location = New Point(24, 18), .Size = New Size(240, 20)
        })

        lblPlanName = New Label With {
            .Text = "", .Font = New Font("Segoe UI Semibold", 20.0!), .ForeColor = Ink,
            .Location = New Point(22, 42), .Size = New Size(320, 40),
            .TextAlign = ContentAlignment.MiddleLeft
        }
        inner.Controls.Add(lblPlanName)

        lblPlanPrice = New Label With {
            .Text = "", .Font = New Font("Segoe UI Semibold", 11.0!), .ForeColor = Ink,
            .Location = New Point(24, 86), .Size = New Size(320, 24)
        }
        inner.Controls.Add(lblPlanPrice)

        lblRenewal = New Label With {
            .Text = "", .Font = New Font("Segoe UI", 9.5!), .ForeColor = Muted,
            .Location = New Point(24, 110), .Size = New Size(420, 20)
        }
        inner.Controls.Add(lblRenewal)

        lblStatus = New Label With {
            .Text = "ACTIVE", .Font = New Font("Segoe UI Semibold", 8.5!),
            .ForeColor = GreenC, .BackColor = Color.FromArgb(220, 252, 231),
            .TextAlign = ContentAlignment.MiddleCenter, .Size = New Size(72, 24),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Right
        }
        inner.Controls.Add(lblStatus)
        AddHandler inner.Resize, Sub() lblStatus.Location = New Point(inner.Width - lblStatus.Width - 24, 20)
        lblStatus.Location = New Point(900, 20)

        Return outer
    End Function

    Private Function BuildUsageCard() As Panel
        Dim inner As Panel = Nothing
        Dim outer = MakeShell(170, inner)

        Dim header As New Panel With {.Dock = DockStyle.Top, .Height = 56, .BackColor = Color.White}
        header.Controls.Add(New Label With {
            .Text = "Usage this month", .Font = New Font("Segoe UI Semibold", 12.0!), .ForeColor = Ink,
            .Location = New Point(24, 14), .Size = New Size(300, 30),
            .TextAlign = ContentAlignment.MiddleLeft
        })

        Dim tlp As New TableLayoutPanel With {
            .Dock = DockStyle.Fill, .ColumnCount = 3, .RowCount = 1,
            .Padding = New Padding(24, 0, 24, 0), .BackColor = Color.White
        }
        For i = 1 To 3
            tlp.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33!))
        Next

        barInv = New UsageBar()
        barCust = New UsageBar()
        barProd = New UsageBar()
        lblInvUse = New Label()
        lblCustUse = New Label()
        lblProdUse = New Label()

        tlp.Controls.Add(BuildUsageColumn("Invoices", lblInvUse, barInv, False), 0, 0)
        tlp.Controls.Add(BuildUsageColumn("Customers", lblCustUse, barCust, False), 1, 0)
        tlp.Controls.Add(BuildUsageColumn("Products", lblProdUse, barProd, True), 2, 0)

        inner.Controls.Add(tlp)
        inner.Controls.Add(header)
        Return outer
    End Function

    Private Shared Function BuildUsageColumn(title As String, valueLabel As Label, bar As UsageBar,
                                             isLast As Boolean) As Panel
        Dim p As New Panel With {
            .Dock = DockStyle.Fill, .BackColor = Color.White,
            .Margin = New Padding(0, 0, If(isLast, 0, 24), 0)
        }
        p.Controls.Add(New Label With {
            .Text = title, .Font = New Font("Segoe UI", 9.0!), .ForeColor = Muted,
            .Location = New Point(0, 6), .Size = New Size(200, 20)
        })
        valueLabel.Font = New Font("Segoe UI Semibold", 11.0!)
        valueLabel.ForeColor = Ink
        valueLabel.Location = New Point(0, 28)
        valueLabel.Size = New Size(260, 24)
        p.Controls.Add(valueLabel)

        bar.Location = New Point(0, 62)
        bar.Width = 200
        bar.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        p.Controls.Add(bar)
        AddHandler p.Resize, Sub() bar.Width = Math.Max(40, p.Width)
        Return p
    End Function

    Private Function BuildPlansCard() As Panel
        Dim inner As Panel = Nothing
        Dim outer = MakeShell(400, inner)

        Dim header As New Panel With {.Dock = DockStyle.Top, .Height = 64, .BackColor = Color.White}
        header.Controls.Add(New Label With {
            .Text = "Choose your plan", .Font = New Font("Segoe UI Semibold", 12.0!), .ForeColor = Ink,
            .Location = New Point(24, 16), .Size = New Size(300, 32),
            .TextAlign = ContentAlignment.MiddleLeft
        })

        plansTable = New TableLayoutPanel With {
            .Dock = DockStyle.Fill, .ColumnCount = Plans.Length, .RowCount = 1,
            .Padding = New Padding(24, 0, 24, 20), .BackColor = Color.White
        }
        For i = 1 To Plans.Length
            plansTable.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0! / Plans.Length))
        Next
        plansTable.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0!))

        inner.Controls.Add(plansTable)
        inner.Controls.Add(header)
        Return outer
    End Function

    Private Sub RebuildPlanCards()
        plansTable.SuspendLayout()
        For Each c As Control In plansTable.Controls.Cast(Of Control).ToList()
            plansTable.Controls.Remove(c)
            c.Dispose()
        Next

        For i = 0 To Plans.Length - 1
            Dim card = BuildPlanCard(i)
            card.Margin = New Padding(0, 0, If(i = Plans.Length - 1, 0, 16), 0)
            plansTable.Controls.Add(card, i, 0)
        Next
        plansTable.ResumeLayout()
    End Sub

    Private Function BuildPlanCard(index As Integer) As Panel
        Dim plan = Plans(index)
        Dim isCurrent = (index = currentPlan)

        Dim outer As New Panel With {
            .Dock = DockStyle.Fill, .Padding = New Padding(If(isCurrent, 2, 1)),
            .BackColor = If(isCurrent, Gold, Line)
        }
        Dim inner As New Panel With {.Dock = DockStyle.Fill, .BackColor = Color.White}

        inner.Controls.Add(New Label With {
            .Text = plan.Name, .Font = New Font("Segoe UI Semibold", 13.0!), .ForeColor = Ink,
            .Location = New Point(20, 18), .Size = New Size(220, 28)
        })
        inner.Controls.Add(New Label With {
            .Text = plan.Tagline, .Font = New Font("Segoe UI", 9.0!), .ForeColor = Muted,
            .Location = New Point(20, 46), .Size = New Size(240, 20)
        })

        Dim priceText = If(plan.Price = 0D, "Free", plan.Price.ToString("C0"))
        inner.Controls.Add(New Label With {
            .Text = priceText, .Font = New Font("Segoe UI Semibold", 22.0!), .ForeColor = Ink,
            .Location = New Point(18, 72), .Size = New Size(170, 40),
            .TextAlign = ContentAlignment.MiddleLeft
        })
        If plan.Price > 0D Then
            inner.Controls.Add(New Label With {
                .Text = "/ month", .Font = New Font("Segoe UI", 9.0!), .ForeColor = Muted,
                .Location = New Point(130, 86), .Size = New Size(80, 20)
            })
        End If

        Dim y = 126
        For Each f In plan.Features
            inner.Controls.Add(New Label With {
                .Text = ChrW(&H2713) & "   " & f, .Font = New Font("Segoe UI", 9.5!),
                .ForeColor = Color.FromArgb(30, 41, 59),
                .Location = New Point(20, y), .Size = New Size(260, 22)
            })
            y += 26
        Next

        Dim btn As New Button With {
            .Height = 40, .Left = 20, .Top = 244, .Tag = index,
            .FlatStyle = FlatStyle.Flat, .Font = New Font("Segoe UI Semibold", 9.5!),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        }
        If isCurrent Then
            btn.Text = "Current plan"
            btn.BackColor = Color.FromArgb(241, 245, 249)
            btn.ForeColor = Muted
            btn.Enabled = False
            btn.FlatAppearance.BorderSize = 0
        ElseIf index > currentPlan Then
            btn.Text = "Upgrade to " & plan.Name
            btn.BackColor = Gold
            btn.ForeColor = Ink
            btn.Cursor = Cursors.Hand
            btn.FlatAppearance.BorderSize = 0
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(214, 178, 112)
        Else
            btn.Text = "Downgrade to " & plan.Name
            btn.BackColor = Color.White
            btn.ForeColor = Ink
            btn.Cursor = Cursors.Hand
            btn.FlatAppearance.BorderSize = 1
            btn.FlatAppearance.BorderColor = Line
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(248, 250, 252)
        End If
        AddHandler btn.Click, AddressOf PlanButton_Click
        inner.Controls.Add(btn)
        AddHandler inner.Resize, Sub() btn.Width = Math.Max(60, inner.Width - 40)
        btn.Width = 200

        If isCurrent Then
            inner.Controls.Add(New Label With {
                .Text = "CURRENT", .Font = New Font("Segoe UI Semibold", 8.0!),
                .ForeColor = Color.FromArgb(161, 98, 7), .BackColor = Color.FromArgb(254, 243, 199),
                .TextAlign = ContentAlignment.MiddleCenter, .Size = New Size(64, 22),
                .Location = New Point(200, 20)
            })
        End If

        outer.Controls.Add(inner)
        Return outer
    End Function

    ' ---------------------------------------------------------------- ACTIONS
    Private Sub PlanButton_Click(sender As Object, e As EventArgs)
        Dim btn = DirectCast(sender, Button)
        Dim idx = CInt(btn.Tag)
        Dim plan = Plans(idx)

        ' Block a downgrade if current usage would exceed the new limits
        Dim problems As New List(Of String)
        Dim inv = AppData.InvoicesIssuedThisMonth()
        Dim cust = AppData.Customers.Count
        Dim prod = AppData.Products.Count
        If inv > plan.InvoiceLimit Then problems.Add($"Invoices this month: {inv} (limit {plan.InvoiceLimit})")
        If cust > plan.CustomerLimit Then problems.Add($"Customers: {cust} (limit {plan.CustomerLimit})")
        If prod > plan.ProductLimit Then problems.Add($"Products: {prod} (limit {plan.ProductLimit})")
        If problems.Count > 0 Then
            MessageBox.Show(Me,
                $"You can't switch to {plan.Name} yet because your usage is above its limits:" &
                vbCrLf & vbCrLf & String.Join(vbCrLf, problems),
                "Plan change blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim priceText = If(plan.Price = 0D, "free", plan.Price.ToString("C0") & " per month")
        If MessageBox.Show(Me, $"Switch to the {plan.Name} plan ({priceText})?",
                           "Change plan", MessageBoxButtons.YesNo,
                           MessageBoxIcon.Question) = DialogResult.Yes Then
            currentPlan = idx
            RefreshData()
        End If
    End Sub

    ' ---------------------------------------------------------------- REFRESH
    Public Sub RefreshData() Implements IRefreshable.RefreshData
        Dim plan = Plans(currentPlan)

        lblPlanName.Text = plan.Name
        If plan.Price = 0D Then
            lblPlanPrice.Text = "Free"
            lblRenewal.Text = "No renewal needed"
        Else
            lblPlanPrice.Text = plan.Price.ToString("C0") & " / month"
            Dim renew = New Date(Date.Today.Year, Date.Today.Month, 1).AddMonths(1)
            lblRenewal.Text = "Renews on " & renew.ToString("MMM dd, yyyy")
        End If

        Dim inv = AppData.InvoicesIssuedThisMonth()
        Dim cust = AppData.Customers.Count
        Dim prod = AppData.Products.Count

        lblInvUse.Text = UsageText(inv, plan.InvoiceLimit)
        lblCustUse.Text = UsageText(cust, plan.CustomerLimit)
        lblProdUse.Text = UsageText(prod, plan.ProductLimit)
        barInv.SetUsage(inv, plan.InvoiceLimit)
        barCust.SetUsage(cust, plan.CustomerLimit)
        barProd.SetUsage(prod, plan.ProductLimit)

        RebuildPlanCards()
    End Sub

    Private Shared Function UsageText(used As Integer, limit As Integer) As String
        Return If(limit = UNLIMITED, $"{used} / Unlimited", $"{used} / {limit}")
    End Function

End Class
