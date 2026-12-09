Imports System.Drawing
Imports System.Windows.Forms

Public Class ucProducts
    Inherits System.Windows.Forms.UserControl
    Implements IPage, IRefreshable, ISearchable

    Public ReadOnly Property Title As String Implements IPage.Title
        Get
            Return "Products"
        End Get
    End Property

    Public ReadOnly Property Subtitle As String Implements IPage.Subtitle
        Get
            Return "Plans, services and items"
        End Get
    End Property

    Private dgv As DataGridView
    Private _filter As String = ""

    Public Sub New()
        BackColor = Color.FromArgb(244, 246, 249)
        Padding = New Padding(32, 28, 32, 24)
        BuildUI()
    End Sub

    Private Sub BuildUI()
        Dim outer As New Panel With {.BackColor = Color.FromArgb(226, 232, 240), .Dock = DockStyle.Fill, .Padding = New Padding(1)}
        Dim inner As New Panel With {.BackColor = Color.White, .Dock = DockStyle.Fill}

        dgv = New DataGridView With {
            .Dock = DockStyle.Fill, .BackgroundColor = Color.White, .BorderStyle = BorderStyle.None,
            .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
            .AllowUserToAddRows = False, .ReadOnly = True, .RowHeadersVisible = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .EnableHeadersVisualStyles = False,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            .GridColor = Color.FromArgb(238, 242, 246),
            .RowTemplate = New DataGridViewRow With {.Height = 48}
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
            .Padding = New Padding(24, 0, 0, 0),
            .SelectionBackColor = Color.FromArgb(241, 245, 249)
        }

        dgv.Columns.Add(Col("Name", 40))
        dgv.Columns.Add(Col("Sku", 24))

        Dim price = Col("Price", 18)
        price.DefaultCellStyle = New DataGridViewCellStyle With {
            .Alignment = DataGridViewContentAlignment.MiddleRight,
            .Format = "C2", .Padding = New Padding(0, 0, 24, 0)
        }
        price.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight
        price.HeaderCell.Style.Padding = New Padding(0, 0, 24, 0)
        dgv.Columns.Add(price)

        Dim stock = Col("Stock", 18)
        stock.DefaultCellStyle = New DataGridViewCellStyle With {
            .Alignment = DataGridViewContentAlignment.MiddleRight,
            .Padding = New Padding(0, 0, 24, 0)
        }
        dgv.Columns.Add(stock)

        inner.Controls.Add(dgv)
        outer.Controls.Add(inner)
        Controls.Add(outer)
    End Sub

    Private Shared Function Col(name As String, weight As Single) As DataGridViewTextBoxColumn
        Return New DataGridViewTextBoxColumn With {
            .Name = name, .HeaderText = name, .ReadOnly = True, .FillWeight = weight
        }
    End Function

    Public Sub RefreshData() Implements IRefreshable.RefreshData
        dgv.Rows.Clear()
        For Each p In AppData.Products
            If _filter = "" OrElse
               p.Name.ToLower.Contains(_filter) OrElse
               p.Sku.ToLower.Contains(_filter) Then
                dgv.Rows.Add(p.Name, p.Sku, p.Price, p.Stock)
            End If
        Next
    End Sub

    Public Sub ApplySearch(term As String) Implements ISearchable.ApplySearch
        _filter = If(term, "").Trim().ToLowerInvariant()
        RefreshData()
    End Sub
End Class