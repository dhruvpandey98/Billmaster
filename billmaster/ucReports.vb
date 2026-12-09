Imports System.Collections.Generic
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Linq
Imports System.Windows.Forms

''' <summary>
''' Reports page: KPI cards, 6-month billing chart (stacked by status)
''' and a top-customers table. Light theme to match ucDashboard.
''' </summary>
Public Class ucReports
    Inherits System.Windows.Forms.UserControl
    Implements IPage, IRefreshable

    ' ---------------------------------------------------------------- THEME
    Private Shared ReadOnly Ink As Color = Color.FromArgb(15, 23, 42)
    Private Shared ReadOnly Muted As Color = Color.FromArgb(100, 116, 139)
    Private Shared ReadOnly Line As Color = Color.FromArgb(226, 232, 240)
    Private Shared ReadOnly PaidColor As Color = Color.FromArgb(22, 163, 112)
    Private Shared ReadOnly PendingColor As Color = Color.FromArgb(201, 162, 93)
    Private Shared ReadOnly OverdueColor As Color = Color.FromArgb(168, 56, 56)

    ' ---------------------------------------------------------------- IPage
    Public ReadOnly Property Title As String Implements IPage.Title
        Get
            Return "Reports"
        End Get
    End Property

    Public ReadOnly Property Subtitle As String Implements IPage.Subtitle
        Get
            Return "Monthly performance and analytics"
        End Get
    End Property

    ' ---------------------------------------------------------------- DATA
    Private Class MonthBucket
        Public Label As String
        Public Paid As Decimal
        Public Pending As Decimal
        Public Overdue As Decimal
        Public ReadOnly Property Total As Decimal
            Get
                Return Paid + Pending + Overdue
            End Get
        End Property
    End Class

    Private ReadOnly buckets As New List(Of MonthBucket)

    ' ---------------------------------------------------------------- CONTROLS
    Private lblBilled, lblCollected, lblOutstanding, lblRate As Label
    Private chartPanel As Panel
    Private dgv As DataGridView

    ' Panel with double buffering so the chart does not flicker
    Private Class BufferedPanel
        Inherits Panel
        Public Sub New()
            SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.UserPaint Or
                     ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        End Sub
    End Class

    Public Sub New()
        BackColor = Color.FromArgb(244, 246, 249)
        Padding = New Padding(32, 28, 32, 24)
        BuildUI()
    End Sub

    ' ---------------------------------------------------------------- UI
    Private Sub BuildUI()
        ' KPI cards
        Dim tlp As New TableLayoutPanel With {
            .Dock = DockStyle.Top, .ColumnCount = 4, .RowCount = 1,
            .Height = 124, .BackColor = Color.Transparent
        }
        For i = 1 To 4
            tlp.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0!))
        Next

        Dim c1 = BuildCard("Total billed", "All invoices", Ink, lblBilled)
        Dim c2 = BuildCard("Collected", "Paid invoices", PaidColor, lblCollected)
        Dim c3 = BuildCard("Outstanding", "Pending + overdue", OverdueColor, lblOutstanding)
        Dim c4 = BuildCard("Collection rate", "Paid vs. billed", Ink, lblRate)
        c1.Margin = New Padding(0, 0, 16, 0)
        c2.Margin = New Padding(0, 0, 16, 0)
        c3.Margin = New Padding(0, 0, 16, 0)
        c4.Margin = New Padding(0)
        tlp.Controls.Add(c1, 0, 0)
        tlp.Controls.Add(c2, 1, 0)
        tlp.Controls.Add(c3, 2, 0)
        tlp.Controls.Add(c4, 3, 0)

        Dim chartCard = BuildChartCard()
        Dim gridCard = BuildCustomersGrid()

        ' Dock order: Fill first, then Top controls (last added sits at the very top)
        Controls.Add(gridCard)
        Controls.Add(New Panel With {.Dock = DockStyle.Top, .Height = 20, .BackColor = Color.Transparent})
        Controls.Add(chartCard)
        Controls.Add(New Panel With {.Dock = DockStyle.Top, .Height = 20, .BackColor = Color.Transparent})
        Controls.Add(tlp)
    End Sub

    Private Function BuildCard(title As String, note As String, valueColor As Color, ByRef valueLabel As Label) As Panel
        Dim outer As New Panel With {.BackColor = Line, .Dock = DockStyle.Fill, .Padding = New Padding(1)}
        Dim inner As New Panel With {.BackColor = Color.White, .Dock = DockStyle.Fill}

        inner.Controls.Add(New Label With {
            .Text = note, .Font = New Font("Segoe UI", 8.5!), .ForeColor = Muted,
            .Location = New Point(20, 88), .Size = New Size(240, 18)
        })
        valueLabel = New Label With {
            .Text = "0", .Font = New Font("Segoe UI Semibold", 20.0!), .ForeColor = valueColor,
            .Location = New Point(18, 42), .Size = New Size(260, 40),
            .TextAlign = ContentAlignment.MiddleLeft
        }
        inner.Controls.Add(valueLabel)
        inner.Controls.Add(New Label With {
            .Text = title, .Font = New Font("Segoe UI", 9.0!), .ForeColor = Muted,
            .Location = New Point(20, 18), .Size = New Size(240, 20)
        })

        outer.Controls.Add(inner)
        Return outer
    End Function

    Private Function BuildChartCard() As Panel
        Dim outer As New Panel With {
            .BackColor = Line, .Dock = DockStyle.Top, .Height = 320, .Padding = New Padding(1)
        }
        Dim inner As New Panel With {.BackColor = Color.White, .Dock = DockStyle.Fill}

        Dim header As New Panel With {.Dock = DockStyle.Top, .Height = 64, .BackColor = Color.White}
        header.Controls.Add(New Label With {
            .Text = "Billing by month", .Font = New Font("Segoe UI Semibold", 12.0!),
            .ForeColor = Ink, .Location = New Point(24, 16), .Size = New Size(300, 32),
            .TextAlign = ContentAlignment.MiddleLeft
        })

        ' Legend (right aligned)
        Dim legend As New BufferedPanel With {
            .Size = New Size(290, 28), .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
            .BackColor = Color.White
        }
        AddHandler legend.Paint, AddressOf Legend_Paint
        AddHandler header.Resize, Sub() legend.Location = New Point(header.Width - legend.Width - 24, 18)
        header.Controls.Add(legend)
        legend.Location = New Point(800, 18)

        chartPanel = New BufferedPanel With {.Dock = DockStyle.Fill, .BackColor = Color.White}
        AddHandler chartPanel.Paint, AddressOf Chart_Paint

        inner.Controls.Add(chartPanel)
        inner.Controls.Add(header)
        outer.Controls.Add(inner)
        Return outer
    End Function

    Private Sub Legend_Paint(sender As Object, e As PaintEventArgs)
        Dim items = {Tuple.Create("Paid", PaidColor),
                     Tuple.Create("Pending", PendingColor),
                     Tuple.Create("Overdue", OverdueColor)}
        Dim x As Integer = 0
        Using f As New Font("Segoe UI", 9.0!), txt As New SolidBrush(Muted)
            For Each it In items
                Using b As New SolidBrush(it.Item2)
                    e.Graphics.FillRectangle(b, x, 8, 12, 12)
                End Using
                e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit
                e.Graphics.DrawString(it.Item1, f, txt, x + 18, 5)
                x += 18 + CInt(e.Graphics.MeasureString(it.Item1, f).Width) + 16
            Next
        End Using
    End Sub

    Private Sub Chart_Paint(sender As Object, e As PaintEventArgs)
        Dim g = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit

        Dim w = chartPanel.ClientSize.Width
        Dim h = chartPanel.ClientSize.Height
        Dim left = 80, right = 28, top = 10, bottom = 36
        Dim plotW = w - left - right
        Dim plotH = h - top - bottom
        If plotW < 50 OrElse plotH < 50 OrElse buckets.Count = 0 Then Return

        Dim maxVal As Decimal = buckets.Max(Function(b) b.Total)
        Dim niceMax = NiceCeiling(maxVal)

        Using f As New Font("Segoe UI", 8.5!),
              txt As New SolidBrush(Muted),
              grid As New Pen(Color.FromArgb(238, 242, 246), 1)

            ' Gridlines + y labels (5 steps)
            Dim steps = 4
            For i = 0 To steps
                Dim y = top + plotH - CInt(plotH * i / steps)
                g.DrawLine(grid, left, y, left + plotW, y)
                Dim lbl = (niceMax * i / steps).ToString("C0")
                Dim sz = g.MeasureString(lbl, f)
                g.DrawString(lbl, f, txt, left - sz.Width - 8, y - sz.Height / 2)
            Next

            ' Bars
            Dim slot = plotW / buckets.Count
            Dim barW = Math.Min(64.0, slot * 0.5)
            For idx = 0 To buckets.Count - 1
                Dim bk = buckets(idx)
                Dim x As Single = CSng(left + slot * idx + (slot - barW) / 2)
                Dim yBottom = CSng(top + plotH)

                Dim segs = {Tuple.Create(bk.Paid, PaidColor),
                            Tuple.Create(bk.Pending, PendingColor),
                            Tuple.Create(bk.Overdue, OverdueColor)}
                For Each s In segs
                    If s.Item1 <= 0D Then Continue For
                    Dim segH = CSng(plotH * CDbl(s.Item1 / niceMax))
                    Using br As New SolidBrush(s.Item2)
                        g.FillRectangle(br, x, yBottom - segH, CSng(barW), segH)
                    End Using
                    yBottom -= segH
                Next

                ' Month label
                Dim msz = g.MeasureString(bk.Label, f)
                g.DrawString(bk.Label, f, txt, CSng(x + barW / 2 - msz.Width / 2), top + plotH + 8)
            Next
        End Using
    End Sub

    ' Round the max up to a "nice" number for the y axis
    Private Shared Function NiceCeiling(v As Decimal) As Decimal
        If v <= 0D Then Return 1000D
        Dim mag As Decimal = CDec(Math.Pow(10, Math.Floor(Math.Log10(CDbl(v)))))
        For Each m In {1D, 2D, 2.5D, 5D, 10D}
            If v <= m * mag Then Return m * mag
        Next
        Return 10D * mag
    End Function

    Private Function BuildCustomersGrid() As Panel
        Dim outer As New Panel With {.BackColor = Line, .Dock = DockStyle.Fill, .Padding = New Padding(1)}
        Dim inner As New Panel With {.BackColor = Color.White, .Dock = DockStyle.Fill}

        Dim header As New Panel With {.Dock = DockStyle.Top, .Height = 64, .BackColor = Color.White}
        header.Controls.Add(New Label With {
            .Text = "Top customers", .Font = New Font("Segoe UI Semibold", 12.0!),
            .ForeColor = Ink, .Location = New Point(24, 16), .Size = New Size(300, 32),
            .TextAlign = ContentAlignment.MiddleLeft
        })

        dgv = New DataGridView With {
            .Dock = DockStyle.Fill, .BackgroundColor = Color.White, .BorderStyle = BorderStyle.None,
            .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
            .AllowUserToAddRows = False, .AllowUserToDeleteRows = False,
            .AllowUserToResizeRows = False, .MultiSelect = False, .ReadOnly = True,
            .RowHeadersVisible = False, .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .EnableHeadersVisualStyles = False,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            .GridColor = Color.FromArgb(238, 242, 246),
            .RowTemplate = New DataGridViewRow With {.Height = 44}
        }
        dgv.ColumnHeadersHeight = 40
        dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgv.ColumnHeadersDefaultCellStyle = New DataGridViewCellStyle With {
            .BackColor = Color.FromArgb(248, 250, 252), .ForeColor = Muted,
            .Font = New Font("Segoe UI Semibold", 9.0!),
            .Alignment = DataGridViewContentAlignment.MiddleLeft,
            .Padding = New Padding(24, 0, 0, 0),
            .SelectionBackColor = Color.FromArgb(248, 250, 252), .SelectionForeColor = Muted
        }
        dgv.DefaultCellStyle = New DataGridViewCellStyle With {
            .BackColor = Color.White, .ForeColor = Color.FromArgb(30, 41, 59),
            .Font = New Font("Segoe UI", 9.5!),
            .Alignment = DataGridViewContentAlignment.MiddleLeft,
            .Padding = New Padding(24, 0, 0, 0),
            .SelectionBackColor = Color.FromArgb(241, 245, 249), .SelectionForeColor = Ink
        }

        dgv.Columns.Add(Col("Customer", 36))
        dgv.Columns.Add(Col("Invoices", 14))
        dgv.Columns.Add(RightCol("Billed", 18))
        dgv.Columns.Add(RightCol("Paid", 18))
        dgv.Columns.Add(RightCol("Outstanding", 18))

        inner.Controls.Add(dgv)
        inner.Controls.Add(header)
        outer.Controls.Add(inner)
        Return outer
    End Function

    Private Shared Function Col(name As String, weight As Single) As DataGridViewTextBoxColumn
        Return New DataGridViewTextBoxColumn With {
            .Name = name, .HeaderText = name.ToUpper(), .FillWeight = weight, .SortMode = DataGridViewColumnSortMode.NotSortable
        }
    End Function

    Private Shared Function RightCol(name As String, weight As Single) As DataGridViewTextBoxColumn
        Dim c = Col(name, weight)
        c.DefaultCellStyle = New DataGridViewCellStyle With {
            .Alignment = DataGridViewContentAlignment.MiddleRight,
            .Format = "C2", .Padding = New Padding(0, 0, 24, 0)
        }
        c.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight
        c.HeaderCell.Style.Padding = New Padding(0, 0, 24, 0)
        Return c
    End Function

    ' ---------------------------------------------------------------- REFRESH
    Public Sub RefreshData() Implements IRefreshable.RefreshData
        Dim invoices = AppData.Invoices.ToList()

        ' KPIs
        Dim billed As Decimal = 0D, paid As Decimal = 0D, outstanding As Decimal = 0D
        For Each inv In invoices
            billed += inv.Amount
            If inv.Status = InvoiceStatus.Paid Then
                paid += inv.Amount
            Else
                outstanding += inv.Amount
            End If
        Next
        lblBilled.Text = billed.ToString("C2")
        lblCollected.Text = paid.ToString("C2")
        lblOutstanding.Text = outstanding.ToString("C2")
        lblRate.Text = If(billed > 0D, (paid / billed).ToString("P0"), "0%")

        ' Last 6 months (oldest -> newest)
        buckets.Clear()
        Dim firstOfThisMonth = New Date(Date.Today.Year, Date.Today.Month, 1)
        For i = 5 To 0 Step -1
            Dim m = firstOfThisMonth.AddMonths(-i)
            Dim bk As New MonthBucket With {.Label = m.ToString("MMM yyyy")}
            For Each inv In invoices
                If inv.IssueDate.Year = m.Year AndAlso inv.IssueDate.Month = m.Month Then
                    Select Case inv.Status
                        Case InvoiceStatus.Paid : bk.Paid += inv.Amount
                        Case InvoiceStatus.Pending : bk.Pending += inv.Amount
                        Case InvoiceStatus.Overdue : bk.Overdue += inv.Amount
                    End Select
                End If
            Next
            buckets.Add(bk)
        Next
        chartPanel.Invalidate()

        ' Top customers by billed amount
        dgv.Rows.Clear()
        Dim groups = invoices.GroupBy(Function(i) i.CustomerName).
                              Select(Function(g) New With {
                                  .Name = g.Key,
                                  .Count = g.Count(),
                                  .Billed = g.Sum(Function(x) x.Amount),
                                  .Paid = g.Where(Function(x) x.Status = InvoiceStatus.Paid).Sum(Function(x) x.Amount)
                              }).
                              OrderByDescending(Function(x) x.Billed).
                              Take(8)
        For Each c In groups
            dgv.Rows.Add(c.Name, c.Count, c.Billed, c.Paid, c.Billed - c.Paid)
        Next
    End Sub

End Class
