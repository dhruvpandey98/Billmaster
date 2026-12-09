Imports System.Collections.Generic
Imports System.Drawing
Imports System.Linq
Imports System.Windows.Forms

Public Class ucDashboard
    Inherits System.Windows.Forms.UserControl
    Implements IPage, IRefreshable

    Public ReadOnly Property Title As String Implements IPage.Title
        Get
            Return "Dashboard"
        End Get
    End Property

    Public ReadOnly Property Subtitle As String Implements IPage.Subtitle
        Get
            Return "Your billing activity at a glance"
        End Get
    End Property

    Private lblRevValue, lblOutValue, lblOverValue, lblIssValue As Label
    Private dgv As DataGridView

    Public Sub New()
        BackColor = Color.FromArgb(244, 246, 249)
        Padding = New Padding(32, 28, 32, 24)
        BuildUI()
    End Sub

    Private Sub BuildUI()
        Dim tlp As New TableLayoutPanel With {
            .Dock = DockStyle.Top, .ColumnCount = 4, .RowCount = 1,
            .Height = 124, .BackColor = Color.Transparent
        }
        For i = 1 To 4
            tlp.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0!))
        Next

        Dim card1 = BuildCard("Revenue this month", "From paid invoices", Color.FromArgb(15, 23, 42), lblRevValue)
        Dim card2 = BuildCard("Outstanding", "Waiting for payment", Color.FromArgb(15, 23, 42), lblOutValue)
        Dim card3 = BuildCard("Overdue", "Past the due date", Color.FromArgb(168, 56, 56), lblOverValue)
        Dim card4 = BuildCard("Invoices issued", "This month", Color.FromArgb(15, 23, 42), lblIssValue)

        card1.Margin = New Padding(0, 0, 16, 0)
        card2.Margin = New Padding(0, 0, 16, 0)
        card3.Margin = New Padding(0, 0, 16, 0)
        card4.Margin = New Padding(0)

        tlp.Controls.Add(card1, 0, 0)
        tlp.Controls.Add(card2, 1, 0)
        tlp.Controls.Add(card3, 2, 0)
        tlp.Controls.Add(card4, 3, 0)

        Dim grid = BuildGrid()

        Controls.Add(grid)
        Controls.Add(New Panel With {.Dock = DockStyle.Top, .Height = 20, .BackColor = Color.Transparent})
        Controls.Add(tlp)
    End Sub

    Private Function BuildCard(title As String, note As String, valueColor As Color, ByRef valueLabel As Label) As Panel
        Dim outer As New Panel With {.BackColor = Color.FromArgb(226, 232, 240), .Dock = DockStyle.Fill, .Padding = New Padding(1)}
        Dim inner As New Panel With {.BackColor = Color.White, .Dock = DockStyle.Fill}

        inner.Controls.Add(New Label With {
            .Text = note, .Font = New Font("Segoe UI", 8.5!),
            .ForeColor = Color.FromArgb(100, 116, 139),
            .Location = New Point(20, 88), .Size = New Size(240, 18)
        })

        valueLabel = New Label With {
            .Text = "0", .Font = New Font("Segoe UI Semibold", 20.0!),
            .ForeColor = valueColor, .Location = New Point(18, 42),
            .Size = New Size(240, 40), .TextAlign = ContentAlignment.MiddleLeft
        }
        inner.Controls.Add(valueLabel)

        inner.Controls.Add(New Label With {
            .Text = title, .Font = New Font("Segoe UI", 9.0!),
            .ForeColor = Color.FromArgb(100, 116, 139),
            .Location = New Point(20, 18), .Size = New Size(240, 20)
        })

        outer.Controls.Add(inner)
        Return outer
    End Function

    Private Function BuildGrid() As Panel
        Dim outer As New Panel With {.BackColor = Color.FromArgb(226, 232, 240), .Dock = DockStyle.Fill, .Padding = New Padding(1)}
        Dim inner As New Panel With {.BackColor = Color.White, .Dock = DockStyle.Fill}

        Dim header As New Panel With {.Dock = DockStyle.Top, .Height = 72, .BackColor = Color.White}
        header.Controls.Add(New Label With {
            .Text = "Recent invoices", .Font = New Font("Segoe UI Semibold", 12.0!),
            .ForeColor = Color.FromArgb(15, 23, 42),
            .Location = New Point(24, 20), .Size = New Size(300, 32),
            .TextAlign = ContentAlignment.MiddleLeft
        })

        Dim btnNew As New Button With {
            .Text = "New invoice", .Size = New Size(150, 40), .Location = New Point(0, 16),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
            .BackColor = Color.FromArgb(201, 162, 93), .ForeColor = Color.FromArgb(15, 23, 42),
            .FlatStyle = FlatStyle.Flat, .Font = New Font("Segoe UI Semibold", 9.5!),
            .Cursor = Cursors.Hand
        }
        btnNew.FlatAppearance.BorderSize = 0
        btnNew.FlatAppearance.MouseOverBackColor = Color.FromArgb(214, 178, 112)
        btnNew.FlatAppearance.MouseDownBackColor = Color.FromArgb(186, 148, 80)

        AddHandler btnNew.Click, AddressOf NewInvoice_Click
        AddHandler header.Resize, Sub() btnNew.Left = header.Width - btnNew.Width - 24
        header.Controls.Add(btnNew)
        btnNew.Left = 1100

        dgv = New DataGridView With {
            .Dock = DockStyle.Fill, .BackgroundColor = Color.White, .BorderStyle = BorderStyle.None,
            .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
            .AllowUserToAddRows = False, .AllowUserToDeleteRows = False,
            .AllowUserToResizeRows = False, .MultiSelect = False, .ReadOnly = True,
            .RowHeadersVisible = False, .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .EnableHeadersVisualStyles = False, .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            .GridColor = Color.FromArgb(238, 242, 246), .RowTemplate = New DataGridViewRow With {.Height = 48}
        }
        dgv.ColumnHeadersHeight = 44
        dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgv.ColumnHeadersDefaultCellStyle = New DataGridViewCellStyle With {
            .BackColor = Color.FromArgb(248, 250, 252),
            .ForeColor = Color.FromArgb(100, 116, 139),
            .Font = New Font("Segoe UI Semibold", 9.0!),
            .Alignment = DataGridViewContentAlignment.MiddleLeft,
            .Padding = New Padding(24, 0, 0, 0),
            .SelectionBackColor = Color.FromArgb(248, 250, 252),
            .SelectionForeColor = Color.FromArgb(100, 116, 139)
        }
        dgv.DefaultCellStyle = New DataGridViewCellStyle With {
            .BackColor = Color.White, .ForeColor = Color.FromArgb(30, 41, 59),
            .Font = New Font("Segoe UI", 9.5!),
            .Alignment = DataGridViewContentAlignment.MiddleLeft,
            .Padding = New Padding(24, 0, 0, 0),
            .SelectionBackColor = Color.FromArgb(241, 245, 249),
            .SelectionForeColor = Color.FromArgb(15, 23, 42)
        }

        dgv.Columns.Add(Col("Invoice", 18))
        dgv.Columns.Add(Col("Customer", 34))
        dgv.Columns.Add(Col("Date", 18))

        Dim amountCol = Col("Amount", 16)
        amountCol.DefaultCellStyle = New DataGridViewCellStyle With {
            .Alignment = DataGridViewContentAlignment.MiddleRight,
            .Format = "C2",
            .Padding = New Padding(0, 0, 24, 0)
        }
        amountCol.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight
        amountCol.HeaderCell.Style.Padding = New Padding(0, 0, 24, 0)
        dgv.Columns.Add(amountCol)
        dgv.Columns.Add(Col("Status", 14))

        AddHandler dgv.CellFormatting, AddressOf Grid_CellFormatting

        inner.Controls.Add(dgv)
        inner.Controls.Add(header)
        outer.Controls.Add(inner)
        Return outer
    End Function

    Private Shared Function Col(name As String, weight As Single) As DataGridViewTextBoxColumn
        Return New DataGridViewTextBoxColumn With {
            .Name = name, .HeaderText = name, .ReadOnly = True, .FillWeight = weight
        }
    End Function

    Private Sub NewInvoice_Click(sender As Object, e As EventArgs)
        Using dlg As New frmNewInvoice()
            If dlg.ShowDialog(FindForm()) = DialogResult.OK Then
                RefreshData()
                For Each p In FindForm().Controls.Find("pnlPageHost", True).OfType(Of Panel)()
                    For Each c In p.Controls.OfType(Of IRefreshable)()
                        c.RefreshData()
                    Next
                Next
            End If
        End Using
    End Sub

    Private Sub Grid_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs)
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
        Dim dg = DirectCast(sender, DataGridView)
        Dim col = dg.Columns(e.ColumnIndex)
        If col.Name = "Status" AndAlso e.Value IsNot Nothing Then
            Select Case e.Value.ToString().ToLowerInvariant()
                Case "paid" : e.CellStyle.ForeColor = Color.FromArgb(21, 128, 83)
                Case "pending" : e.CellStyle.ForeColor = Color.FromArgb(161, 98, 7)
                Case "overdue" : e.CellStyle.ForeColor = Color.FromArgb(168, 56, 56)
            End Select
            e.CellStyle.Font = New Font("Segoe UI Semibold", 9.5!)
        ElseIf col.Name = "Date" AndAlso TypeOf e.Value Is Date Then
            e.Value = DirectCast(e.Value, Date).ToString("MMM dd, yyyy")
            e.FormattingApplied = True
        End If
    End Sub

    Public Sub RefreshData() Implements IRefreshable.RefreshData
        lblRevValue.Text = AppData.RevenueThisMonth().ToString("C2")
        lblOutValue.Text = AppData.OutstandingTotal().ToString("C2")
        lblOverValue.Text = AppData.OverdueTotal().ToString("C2")
        lblIssValue.Text = AppData.InvoicesIssuedThisMonth().ToString()

        dgv.Rows.Clear()
        For Each inv In AppData.RecentInvoices(8)
            dgv.Rows.Add(inv.Number, inv.CustomerName, inv.IssueDate, inv.Amount, inv.StatusText)
        Next
    End Sub
End Class