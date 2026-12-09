Imports System.Collections.Generic
Imports System.Linq
Imports System.Windows.Forms
Imports MySql.Data.MySqlClient


Public Module AppData

    Private _customers As New List(Of Customer)
    Private _products As New List(Of Product)
    Private _invoices As New List(Of Invoice)
    Private _loaded As Boolean
    Private _loadedForUser As Integer = -1

    Public ReadOnly Property Customers As List(Of Customer)
        Get
            EnsureLoaded()
            Return _customers
        End Get
    End Property


    Public ReadOnly Property Products As List(Of Product)
        Get
            EnsureLoaded()
            Return _products
        End Get
    End Property

    Public ReadOnly Property Invoices As List(Of Invoice)
        Get
            EnsureLoaded()
            Return _invoices
        End Get
    End Property

    Private Function CurrentUserId() As Integer
        Return If(Auth.CurrentUser Is Nothing, 0, Auth.CurrentUser.Id)
    End Function

    ' Reloads when nothing is loaded yet OR a different user has signed in
    Private Sub EnsureLoaded()
        If Not _loaded OrElse CurrentUserId() <> _loadedForUser Then Reload()
    End Sub

    ''' <summary>
    ''' Re-reads everything from MySQL. If the database cannot be reached,
    ''' the previous data stays on screen and a message explains why.
    ''' </summary>
    Public Sub Reload()
        Dim cust As New List(Of Customer)
        Dim prod As New List(Of Product)
        Dim inv As New List(Of Invoice)

        Try
            Using cn = Db.GetConnection()
                cn.Open()

                ' ---- Customers (with their invoice totals)
                Using cmd As New MySqlCommand(
                    "SELECT c.CustomerID, c.CustomerName, c.Email, c.Phone, " &
                    "       COALESCE(SUM(i.TotalAmount), 0) AS TotalBilled, " &
                    "       COUNT(i.InvoiceID) AS InvoiceCount " &
                    "FROM Customers c " &
                    "LEFT JOIN Invoices i ON i.CustomerID = c.CustomerID " &
                    "WHERE 1 = 1" & ScopeSql("c") & " " &
                    "GROUP BY c.CustomerID, c.CustomerName, c.Email, c.Phone " &
                    "ORDER BY c.CustomerName", cn)
                    AddScopeParam(cmd)
                    Using rd = cmd.ExecuteReader()
                        While rd.Read()
                            cust.Add(New Customer With {
                                .Id = Convert.ToInt32(rd("CustomerID")),
                                .Name = Str(rd, "CustomerName"),
                                .Email = Str(rd, "Email"),
                                .Phone = Str(rd, "Phone"),
                                .TotalBilled = Dec(rd, "TotalBilled"),
                                .Invoices = Convert.ToInt32(rd("InvoiceCount"))
                            })
                        End While
                    End Using
                End Using

                ' ---- Products (active only)
                Using cmd As New MySqlCommand(
                    "SELECT ProductID, ProductName, SKU, Price, Stock " &
                    "FROM Products p WHERE p.IsActive = 1" & ScopeSql("p") & " ORDER BY ProductName", cn)
                    AddScopeParam(cmd)
                    Using rd = cmd.ExecuteReader()
                        While rd.Read()
                            prod.Add(New Product With {
                                .Id = Convert.ToInt32(rd("ProductID")),
                                .Name = Str(rd, "ProductName"),
                                .Sku = Str(rd, "SKU"),
                                .Price = Dec(rd, "Price"),
                                .Stock = Convert.ToInt32(rd("Stock"))
                            })
                        End While
                    End Using
                End Using

                ' ---- Invoices (newest first)
                Using cmd As New MySqlCommand(
                    "SELECT i.InvoiceID, i.InvoiceNumber, c.CustomerName, i.IssueDate, " &
                    "       i.DueDate, i.TotalAmount, i.Status " &
                    "FROM Invoices i " &
                    "JOIN Customers c ON c.CustomerID = i.CustomerID " &
                    "WHERE 1 = 1" & ScopeSql("i") & " " &
                    "ORDER BY i.IssueDate DESC, i.InvoiceID DESC", cn)
                    AddScopeParam(cmd)
                    Using rd = cmd.ExecuteReader()
                        While rd.Read()
                            inv.Add(New Invoice With {
                                .Id = Convert.ToInt32(rd("InvoiceID")),
                                .Number = Str(rd, "InvoiceNumber"),
                                .CustomerName = Str(rd, "CustomerName"),
                                .IssueDate = DateOf(rd, "IssueDate"),
                                .DueDate = DateOf(rd, "DueDate"),
                                .Amount = Dec(rd, "TotalAmount"),
                                .Status = ParseStatus(Str(rd, "Status"))
                            })
                        End While
                    End Using
                End Using
            End Using

            _customers = cust
            _products = prod
            _invoices = inv
            _loaded = True
            _loadedForUser = CurrentUserId()

        Catch ex As Exception
            ' Never keep another user's rows on screen after a failed load
            If CurrentUserId() <> _loadedForUser Then
                _customers = New List(Of Customer)
                _products = New List(Of Product)
                _invoices = New List(Of Invoice)
            End If
            _loaded = True   ' do not retry on every property access
            _loadedForUser = CurrentUserId()
            MessageBox.Show("Could not load data from the database:" & vbCrLf & vbCrLf & ex.Message,
                            "BillMaster", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    ' ------------------------------------------------------------------
    '  Dashboard figures
    ' ------------------------------------------------------------------

    ' ------------------------------------------------------------------
    '  Per-user data: each user sees only the rows they own.
    '  Admins see everything (delete the Admin line to change that).
    ' ------------------------------------------------------------------

    Private Function ScopeSql(tbl As String) As String
        Dim u = Auth.CurrentUser
        If u Is Nothing Then Return " AND 1 = 0"          ' nobody signed in: no data
        If Permissions.CanSeeAllData() Then Return ""      ' admins see all users' data
        Return " AND " & tbl & ".OwnerUserID = @uid"
    End Function

    Private Sub AddScopeParam(cmd As MySqlCommand)
        If Auth.CurrentUser IsNot Nothing Then
            cmd.Parameters.AddWithValue("@uid", Auth.CurrentUser.Id)
        End If
    End Sub

    Private Function IsThisMonth(d As Date) As Boolean
        Return d.Year = Date.Today.Year AndAlso d.Month = Date.Today.Month
    End Function

    ''' <summary>Paid invoices issued this month.</summary>
    Public Function RevenueThisMonth() As Decimal
        Return Invoices.Where(Function(i) i.Status = InvoiceStatus.Paid AndAlso IsThisMonth(i.IssueDate)).
                        Sum(Function(i) i.Amount)
    End Function

    ''' <summary>Pending plus overdue invoices.</summary>
    Public Function OutstandingTotal() As Decimal
        Return Invoices.Where(Function(i) i.Status <> InvoiceStatus.Paid).
                        Sum(Function(i) i.Amount)
    End Function

    Public Function OverdueTotal() As Decimal
        Return Invoices.Where(Function(i) i.Status = InvoiceStatus.Overdue).
                        Sum(Function(i) i.Amount)
    End Function

    Public Function InvoicesIssuedThisMonth() As Integer
        Return Invoices.Where(Function(i) IsThisMonth(i.IssueDate)).Count()
    End Function

    Public Function RecentInvoices(count As Integer) As List(Of Invoice)
        Return Invoices.OrderByDescending(Function(i) i.IssueDate).
                        ThenByDescending(Function(i) i.Id).
                        Take(count).ToList()
    End Function

    ' ------------------------------------------------------------------
    '  Reader helpers (NULL-safe)
    ' ------------------------------------------------------------------

    Private Function Str(rd As MySqlDataReader, col As String) As String
        Dim i = rd.GetOrdinal(col)
        Return If(rd.IsDBNull(i), "", Convert.ToString(rd.GetValue(i)))
    End Function

    Private Function Dec(rd As MySqlDataReader, col As String) As Decimal
        Dim i = rd.GetOrdinal(col)
        Return If(rd.IsDBNull(i), 0D, Convert.ToDecimal(rd.GetValue(i)))
    End Function

    Private Function DateOf(rd As MySqlDataReader, col As String) As Date
        Dim i = rd.GetOrdinal(col)
        Return If(rd.IsDBNull(i), Date.MinValue, Convert.ToDateTime(rd.GetValue(i)))
    End Function

    ' The database also allows "Draft"; the pages only know three states,
    ' so a draft is shown as Pending.
    Private Function ParseStatus(s As String) As InvoiceStatus
        Select Case s.Trim().ToLowerInvariant()
            Case "paid" : Return InvoiceStatus.Paid
            Case "overdue" : Return InvoiceStatus.Overdue
            Case Else : Return InvoiceStatus.Pending
        End Select
    End Function

End Module