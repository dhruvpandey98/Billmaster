
Imports System
Imports System.Drawing
Imports System.Linq
Imports System.Windows.Forms

Public Class ucInvoices
    Inherits UserControl
    Implements IPage, IRefreshable, ISearchable

    ' ==========================================================
    ' BILLMASTER THEME
    ' ==========================================================

    Private Shared ReadOnly Bg As Color = Color.FromArgb(17, 24, 39)
    Private Shared ReadOnly Surface As Color = Color.FromArgb(31, 41, 55)
    Private Shared ReadOnly SurfaceLight As Color = Color.FromArgb(38, 49, 65)
    Private Shared ReadOnly BorderColor As Color = Color.FromArgb(55, 65, 81)
    Private Shared ReadOnly WhiteText As Color = Color.FromArgb(243, 244, 246)
    Private Shared ReadOnly MutedText As Color = Color.FromArgb(156, 163, 175)
    Private Shared ReadOnly Gold As Color = Color.FromArgb(201, 162, 93)
    Private Shared ReadOnly Green As Color = Color.FromArgb(52, 211, 153)
    Private Shared ReadOnly Yellow As Color = Color.FromArgb(251, 191, 36)
    Private Shared ReadOnly Red As Color = Color.FromArgb(248, 113, 113)

    ' ==========================================================
    ' INTERFACES
    ' ==========================================================

    Public ReadOnly Property Title As String Implements IPage.Title
        Get
            Return "Invoices"
        End Get
    End Property

    Public ReadOnly Property Subtitle As String Implements IPage.Subtitle
        Get
            Return "Manage, track and organize your invoices"
        End Get
    End Property

    ' ==========================================================
    ' CONTROLS
    ' ==========================================================

    Private dgv As DataGridView
    Private txtSearch As TextBox
    Private cmbStatus As ComboBox

    Private lblTotal As Label
    Private lblPaid As Label
    Private lblPending As Label
    Private lblOverdue As Label

    Private lblTotalSub As Label
    Private lblPaidSub As Label
    Private lblPendingSub As Label
    Private lblOverdueSub As Label

    Private lblResultCount As Label

    Private _filter As String = ""
    Private _statusFilter As String = "All Status"

    ' ==========================================================
    ' CONSTRUCTOR
    ' ==========================================================

    Public Sub New()

        BackColor = Bg
        Dock = DockStyle.Fill
        Padding = New Padding(28, 24, 28, 22)

        BuildUI()

    End Sub

    ' ==========================================================
    ' MAIN UI
    ' ==========================================================

    Private Sub BuildUI()

        Dim layout As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 4,
            .BackColor = Bg,
            .Margin = New Padding(0),
            .Padding = New Padding(0)
        }

        layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 76))
        layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 116))
        layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 66))
        layout.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        layout.Controls.Add(BuildHeader(), 0, 0)
        layout.Controls.Add(BuildStatistics(), 0, 1)
        layout.Controls.Add(BuildToolbar(), 0, 2)
        layout.Controls.Add(BuildInvoiceGrid(), 0, 3)

        Controls.Add(layout)

        RefreshData()

    End Sub

    ' ==========================================================
    ' HEADER
    ' ==========================================================

    Private Function BuildHeader() As Control

        Dim panel As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Bg
        }

        Dim title As New Label With {
            .Text = "Invoices",
            .Font = New Font("Segoe UI Semibold", 21, FontStyle.Bold),
            .ForeColor = WhiteText,
            .Location = New Point(0, 0),
            .AutoSize = True
        }

        Dim subtitle As New Label With {
            .Text = "Create, manage and track all your business invoices.",
            .Font = New Font("Segoe UI", 9.5!),
            .ForeColor = MutedText,
            .Location = New Point(2, 40),
            .AutoSize = True
        }

        panel.Controls.Add(title)
        panel.Controls.Add(subtitle)

        Return panel

    End Function

    ' ==========================================================
    ' STATISTICS
    ' ==========================================================

    Private Function BuildStatistics() As Control

        Dim flow As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 4,
            .RowCount = 1,
            .BackColor = Bg,
            .Padding = New Padding(0, 3, 0, 9)
        }

        For i As Integer = 0 To 3
            flow.ColumnStyles.Add(
                New ColumnStyle(SizeType.Percent, 25))
        Next

        Dim c1 = BuildStatCard("TOTAL INVOICES", "0", "All generated invoices", Gold)
        Dim c2 = BuildStatCard("PAID AMOUNT", "₹0.00", "Successfully collected", Green)
        Dim c3 = BuildStatCard("PENDING AMOUNT", "₹0.00", "Awaiting payment", Yellow)
        Dim c4 = BuildStatCard("OVERDUE INVOICES", "0", "Payment past due", Red)

        lblTotal = DirectCast(c1.Controls("value"), Label)
        lblTotalSub = DirectCast(c1.Controls("description"), Label)

        lblPaid = DirectCast(c2.Controls("value"), Label)
        lblPaidSub = DirectCast(c2.Controls("description"), Label)

        lblPending = DirectCast(c3.Controls("value"), Label)
        lblPendingSub = DirectCast(c3.Controls("description"), Label)

        lblOverdue = DirectCast(c4.Controls("value"), Label)
        lblOverdueSub = DirectCast(c4.Controls("description"), Label)

        flow.Controls.Add(c1, 0, 0)
        flow.Controls.Add(c2, 1, 0)
        flow.Controls.Add(c3, 2, 0)
        flow.Controls.Add(c4, 3, 0)

        Return flow

    End Function

    Private Function BuildStatCard(
        heading As String,
        value As String,
        description As String,
        accent As Color
    ) As Panel

        Dim card As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Surface,
            .Margin = New Padding(0, 0, 12, 0),
            .Padding = New Padding(15)
        }

        Dim stripe As New Panel With {
            .BackColor = accent,
            .Location = New Point(0, 13),
            .Size = New Size(3, 35)
        }

        Dim lblHeading As New Label With {
            .Text = heading,
            .Font = New Font("Segoe UI Semibold", 8.0!, FontStyle.Bold),
            .ForeColor = MutedText,
            .Location = New Point(15, 12),
            .AutoSize = True
        }

        Dim lblValue As New Label With {
            .Name = "value",
            .Text = value,
            .Font = New Font("Segoe UI Semibold", 17, FontStyle.Bold),
            .ForeColor = WhiteText,
            .Location = New Point(15, 32),
            .AutoSize = True
        }

        Dim lblDescription As New Label With {
            .Name = "description",
            .Text = description,
            .Font = New Font("Segoe UI", 8.0!),
            .ForeColor = MutedText,
            .Location = New Point(16, 76),
            .AutoSize = True
        }

        card.Controls.Add(stripe)
        card.Controls.Add(lblHeading)
        card.Controls.Add(lblValue)
        card.Controls.Add(lblDescription)

        Return card

    End Function

    ' ==========================================================
    ' TOOLBAR
    ' ==========================================================

    Private Function BuildToolbar() As Control

        Dim panel As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Bg
        }

        txtSearch = New TextBox With {
            .Location = New Point(0, 12),
            .Size = New Size(260, 34),
            .BackColor = Surface,
            .ForeColor = WhiteText,
            .BorderStyle = BorderStyle.FixedSingle,
            .Font = New Font("Segoe UI", 9.5!),
            .Text = ""
        }

        cmbStatus = New ComboBox With {
            .Location = New Point(272, 12),
            .Size = New Size(145, 34),
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .BackColor = Surface,
            .ForeColor = WhiteText,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 9.0!)
        }

        cmbStatus.Items.AddRange(
            New Object() {
                "All Status",
                "Paid",
                "Pending",
                "Overdue"
            })

        cmbStatus.SelectedIndex = 0

        Dim btnNew As New Button With {
            .Text = "+  New Invoice",
            .Size = New Size(145, 36),
            .BackColor = Gold,
            .ForeColor = Bg,
            .Font = New Font("Segoe UI Semibold", 9.5!, FontStyle.Bold),
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand,
            .Anchor = AnchorStyles.Top Or AnchorStyles.Right
        }

        btnNew.FlatAppearance.BorderSize = 0
        btnNew.FlatAppearance.MouseOverBackColor =
            Color.FromArgb(220, 185, 125)

        AddHandler btnNew.Click, AddressOf NewInvoice_Click

        AddHandler panel.Resize,
            Sub()
                btnNew.Location =
                    New Point(panel.Width - btnNew.Width, 11)
            End Sub

        AddHandler txtSearch.TextChanged,
            Sub()
                _filter = txtSearch.Text.Trim().ToLowerInvariant()
                RefreshGrid()
            End Sub

        AddHandler cmbStatus.SelectedIndexChanged,
            Sub()
                _statusFilter = cmbStatus.Text
                RefreshGrid()
            End Sub

        panel.Controls.Add(txtSearch)
        panel.Controls.Add(cmbStatus)
        panel.Controls.Add(btnNew)

        Return panel

    End Function

    ' ==========================================================
    ' INVOICE TABLE
    ' ==========================================================

    Private Function BuildInvoiceGrid() As Control

        Dim container As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Surface,
            .Padding = New Padding(1)
        }

        Dim inner As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Surface
        }

        Dim tableHeader As New Panel With {
            .Dock = DockStyle.Top,
            .Height = 53,
            .BackColor = Surface
        }

        Dim heading As New Label With {
            .Text = "Invoice Records",
            .Font = New Font("Segoe UI Semibold", 11.0!, FontStyle.Bold),
            .ForeColor = WhiteText,
            .Location = New Point(19, 15),
            .AutoSize = True
        }

        lblResultCount = New Label With {
            .Text = "0 invoices",
            .Font = New Font("Segoe UI", 8.5!),
            .ForeColor = MutedText,
            .AutoSize = True,
            .Anchor = AnchorStyles.Top Or AnchorStyles.Right
        }

        AddHandler tableHeader.Resize,
            Sub()
                lblResultCount.Location =
                    New Point(tableHeader.Width - 105, 19)
            End Sub

        tableHeader.Controls.Add(heading)
        tableHeader.Controls.Add(lblResultCount)

        dgv = New DataGridView With {
            .Dock = DockStyle.Fill,
            .BackgroundColor = Surface,
            .BorderStyle = BorderStyle.None,
            .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .ReadOnly = True,
            .RowHeadersVisible = False,
            .MultiSelect = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .EnableHeadersVisualStyles = False,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            .GridColor = BorderColor,
            .RowTemplate = New DataGridViewRow With {.Height = 53}
        }

        dgv.ColumnHeadersHeight = 47
        dgv.ColumnHeadersHeightSizeMode =
            DataGridViewColumnHeadersHeightSizeMode.DisableResizing

        dgv.ColumnHeadersDefaultCellStyle =
            New DataGridViewCellStyle With {
                .BackColor = Color.FromArgb(25, 34, 48),
                .ForeColor = MutedText,
                .Font = New Font("Segoe UI Semibold", 8.5!, FontStyle.Bold),
                .Alignment = DataGridViewContentAlignment.MiddleLeft,
                .Padding = New Padding(15, 0, 0, 0),
                .SelectionBackColor = Color.FromArgb(25, 34, 48),
                .SelectionForeColor = MutedText
            }

        dgv.DefaultCellStyle =
            New DataGridViewCellStyle With {
                .BackColor = Surface,
                .ForeColor = WhiteText,
                .Font = New Font("Segoe UI", 9.0!),
                .Padding = New Padding(15, 0, 0, 0),
                .SelectionBackColor = SurfaceLight,
                .SelectionForeColor = WhiteText
            }

        dgv.AlternatingRowsDefaultCellStyle =
            New DataGridViewCellStyle With {
                .BackColor = Color.FromArgb(34, 45, 61),
                .ForeColor = WhiteText,
                .SelectionBackColor = SurfaceLight,
                .SelectionForeColor = WhiteText
            }

        dgv.Columns.Add(MakeColumn("Number", "INVOICE ID", 16))
        dgv.Columns.Add(MakeColumn("Customer", "CUSTOMER", 24))
        dgv.Columns.Add(MakeColumn("Issued", "ISSUE DATE", 15))
        dgv.Columns.Add(MakeColumn("Due", "DUE DATE", 15))

        Dim amountColumn = MakeColumn("Amount", "AMOUNT", 16)
        amountColumn.DefaultCellStyle.Alignment =
            DataGridViewContentAlignment.MiddleLeft
        dgv.Columns.Add(amountColumn)

        dgv.Columns.Add(MakeColumn("Status", "STATUS", 12))

        AddHandler dgv.CellFormatting, AddressOf Grid_CellFormatting
        AddHandler dgv.CellDoubleClick, AddressOf Grid_CellDoubleClick

        inner.Controls.Add(dgv)
        inner.Controls.Add(tableHeader)

        container.Controls.Add(inner)

        Return container

    End Function

    Private Shared Function MakeColumn(
        name As String,
        heading As String,
        weight As Single
    ) As DataGridViewTextBoxColumn

        Return New DataGridViewTextBoxColumn With {
            .Name = name,
            .HeaderText = heading,
            .ReadOnly = True,
            .FillWeight = weight,
            .SortMode = DataGridViewColumnSortMode.Automatic
        }

    End Function

    ' ==========================================================
    ' NEW INVOICE
    ' ==========================================================

    Private Sub NewInvoice_Click(sender As Object, e As EventArgs)

        Using dlg As New frmNewInvoice()

            If dlg.ShowDialog(FindForm()) = DialogResult.OK Then
                RefreshData()
            End If

        End Using

    End Sub

    ' ==========================================================
    ' GRID FORMATTING
    ' ==========================================================

    Private Sub Grid_CellFormatting(
        sender As Object,
        e As DataGridViewCellFormattingEventArgs
    )

        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return

        Dim columnName = dgv.Columns(e.ColumnIndex).Name

        If columnName = "Status" AndAlso e.Value IsNot Nothing Then

            Select Case e.Value.ToString().ToLowerInvariant()

                Case "paid"
                    e.CellStyle.ForeColor = Green

                Case "pending"
                    e.CellStyle.ForeColor = Yellow

                Case "overdue"
                    e.CellStyle.ForeColor = Red

                Case Else
                    e.CellStyle.ForeColor = MutedText

            End Select

            e.CellStyle.Font =
                New Font("Segoe UI Semibold", 9.0!, FontStyle.Bold)

        End If

        If (columnName = "Issued" OrElse columnName = "Due") AndAlso
            TypeOf e.Value Is Date Then

            e.Value = DirectCast(e.Value, Date).ToString("dd MMM yyyy")
            e.FormattingApplied = True

        End If

    End Sub

    ' ==========================================================
    ' INVOICE DETAILS
    ' ==========================================================

    Private Sub Grid_CellDoubleClick(
        sender As Object,
        e As DataGridViewCellEventArgs
    )

        If e.RowIndex < 0 Then Return

        Dim row = dgv.Rows(e.RowIndex)

        Dim details As String =
            "Invoice: " & Convert.ToString(row.Cells("Number").Value) &
            Environment.NewLine &
            "Customer: " & Convert.ToString(row.Cells("Customer").Value) &
            Environment.NewLine &
            "Issue Date: " & Convert.ToString(row.Cells("Issued").Value) &
            Environment.NewLine &
            "Due Date: " & Convert.ToString(row.Cells("Due").Value) &
            Environment.NewLine &
            "Amount: " & Convert.ToString(row.Cells("Amount").Value) &
            Environment.NewLine &
            "Status: " & Convert.ToString(row.Cells("Status").Value)

        MessageBox.Show(
            FindForm(),
            details,
            "Invoice Details",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        )

    End Sub

    ' ==========================================================
    ' REFRESH DATA
    ' ==========================================================

    Public Sub RefreshData() Implements IRefreshable.RefreshData

        If dgv Is Nothing Then Return

        UpdateStatistics()
        RefreshGrid()

    End Sub

    Private Sub UpdateStatistics()

        Dim invoices = AppData.Invoices.ToList()

        Dim paid = invoices.Where(
            Function(i) StatusOf(i) = "paid").ToList()

        Dim pending = invoices.Where(
            Function(i) StatusOf(i) = "pending").ToList()

        Dim overdue = invoices.Where(
            Function(i) StatusOf(i) = "overdue").ToList()

        lblTotal.Text = invoices.Count.ToString()

        lblPaid.Text = FormatMoney(
            paid.Sum(Function(i) Convert.ToDecimal(i.Amount)))

        lblPending.Text = FormatMoney(
            pending.Sum(Function(i) Convert.ToDecimal(i.Amount)))

        lblOverdue.Text = overdue.Count.ToString()

        lblTotalSub.Text = "All generated invoices"
        lblPaidSub.Text = paid.Count.ToString() & " paid invoices"
        lblPendingSub.Text = pending.Count.ToString() & " pending invoices"
        lblOverdueSub.Text = "Require attention"

    End Sub

    Private Sub RefreshGrid()

        If dgv Is Nothing Then Return

        dgv.Rows.Clear()

        Dim invoices = AppData.Invoices.
            OrderByDescending(Function(i) i.IssueDate)

        Dim displayed As Integer = 0

        For Each inv In invoices

            Dim number = If(inv.Number, "")
            Dim customer = If(inv.CustomerName, "")
            Dim status = StatusOf(inv)

            Dim matchesSearch =
                String.IsNullOrWhiteSpace(_filter) OrElse
                number.IndexOf(_filter, StringComparison.OrdinalIgnoreCase) >= 0 OrElse
                customer.IndexOf(_filter, StringComparison.OrdinalIgnoreCase) >= 0

            Dim matchesStatus =
                _statusFilter = "All Status" OrElse
                status.Equals(_statusFilter, StringComparison.OrdinalIgnoreCase)

            If matchesSearch AndAlso matchesStatus Then

                dgv.Rows.Add(
                    number,
                    customer,
                    inv.IssueDate,
                    inv.DueDate,
                    FormatMoney(Convert.ToDecimal(inv.Amount)),
                    inv.StatusText
                )

                displayed += 1

            End If

        Next

        lblResultCount.Text = displayed.ToString() & " invoices"

    End Sub

    Private Shared Function StatusOf(inv As Object) As String

        Return Convert.ToString(inv.StatusText).Trim().ToLowerInvariant()

    End Function

    Private Shared Function FormatMoney(amount As Decimal) As String

        Return "₹ " & amount.ToString("N2")

    End Function

    ' ==========================================================
    ' GLOBAL SEARCH FROM DASHBOARD
    ' ==========================================================

    Public Sub ApplySearch(term As String) Implements ISearchable.ApplySearch

        _filter = If(term, "").Trim().ToLowerInvariant()

        If txtSearch IsNot Nothing AndAlso txtSearch.Text <> If(term, "") Then

            txtSearch.Text = If(term, "")

        Else

            RefreshGrid()

        End If

    End Sub

End Class
