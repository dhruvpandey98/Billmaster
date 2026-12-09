Public Enum InvoiceStatus
    Paid
    Pending
    Overdue
End Enum

Public Class Invoice
    Public Property Id As Integer
    Public Property Number As String
    Public Property CustomerName As String
    Public Property IssueDate As Date
    Public Property DueDate As Date
    Public Property Amount As Decimal
    Public Property Status As InvoiceStatus

    Public ReadOnly Property StatusText As String
        Get
            Select Case Status
                Case InvoiceStatus.Paid : Return "Paid"
                Case InvoiceStatus.Pending : Return "Pending"
                Case InvoiceStatus.Overdue : Return "Overdue"
            End Select
            Return ""
        End Get
    End Property
End Class

Public Class Customer
    Public Property Id As Integer
    Public Property Name As String
    Public Property Email As String
    Public Property Phone As String
    Public Property TotalBilled As Decimal
    Public Property Invoices As Integer
End Class

Public Class Product
    Public Property Id As Integer
    Public Property Name As String
    Public Property Sku As String
    Public Property Price As Decimal
    Public Property Stock As Integer
End Class