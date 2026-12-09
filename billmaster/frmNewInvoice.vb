Imports System.Drawing
Imports System.Linq
Imports System.Windows.Forms

Public Class frmNewInvoice
    Inherits Form

    Public ReadOnly Property CreatedInvoice As Invoice

    Private txtCustomer As ComboBox
    Private numAmount As NumericUpDown
    Private dtpIssued As DateTimePicker
    Private dtpDue As DateTimePicker
    Private cboStatus As ComboBox

    Public Sub New()
        FormBorderStyle = FormBorderStyle.FixedDialog
        StartPosition = FormStartPosition.CenterParent
        MaximizeBox = False : MinimizeBox = False
        ShowInTaskbar = False
        Text = "New invoice"
        ClientSize = New Size(480, 420)
        BackColor = Color.White
        Font = New Font("Segoe UI", 9.5!)

        BuildUI()
    End Sub

    Private Sub BuildUI()
        Dim lblTitle As New Label With {
            .Text = "New invoice", .Font = New Font("Segoe UI Semibold", 16.0!),
            .ForeColor = Color.FromArgb(15, 23, 42),
            .Location = New Point(28, 22), .Size = New Size(420, 32)
        }
        Dim lblHint As New Label With {
            .Text = "Enter the details below. It'll appear in the dashboard immediately.",
            .Font = New Font("Segoe UI", 9.0!),
            .ForeColor = Color.FromArgb(100, 116, 139),
            .Location = New Point(30, 56), .Size = New Size(420, 20)
        }

        txtCustomer = MakeCombo("Customer",
            AppData.Customers.Select(Function(c) c.Name).ToArray(), 92)

        numAmount = New NumericUpDown With {
            .Location = New Point(28, 152), .Size = New Size(424, 28),
            .Maximum = 1000000, .DecimalPlaces = 2,
            .ThousandsSeparator = True, .Minimum = 0, .Value = 0
        }
        AddFieldLabel("Amount", 132)

        dtpIssued = New DateTimePicker With {
            .Location = New Point(28, 212), .Size = New Size(204, 28),
            .Format = DateTimePickerFormat.Short, .Value = Date.Today
        }
        AddFieldLabel("Issue date", 192)

        dtpDue = New DateTimePicker With {
            .Location = New Point(248, 212), .Size = New Size(204, 28),
            .Format = DateTimePickerFormat.Short, .Value = Date.Today.AddDays(30)
        }
        AddFieldLabel("Due date", 192, 248)

        cboStatus = MakeCombo("Status",
            New String() {"Pending", "Paid", "Overdue"}, 272)

        Dim btnOk As New Button With {
            .Text = "Create invoice", .Size = New Size(200, 40),
            .Location = New Point(252, 348),
            .BackColor = Color.FromArgb(201, 162, 93), .ForeColor = Color.FromArgb(15, 23, 42),
            .FlatStyle = FlatStyle.Flat, .Font = New Font("Segoe UI Semibold", 9.5!),
            .Cursor = Cursors.Hand
        }
        btnOk.FlatAppearance.BorderSize = 0
        btnOk.FlatAppearance.MouseOverBackColor = Color.FromArgb(214, 178, 112)
        btnOk.FlatAppearance.MouseDownBackColor = Color.FromArgb(186, 148, 80)

        Dim btnCancel As New Button With {
            .Text = "Cancel", .Size = New Size(120, 40),
            .Location = New Point(118, 348),
            .FlatStyle = FlatStyle.Flat, .Font = New Font("Segoe UI", 9.5!),
            .BackColor = Color.White, .ForeColor = Color.FromArgb(71, 85, 105)
        }
        btnCancel.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240)
        btnCancel.FlatAppearance.BorderSize = 1

        AddHandler btnOk.Click, AddressOf Ok_Click
        AddHandler btnCancel.Click, Sub() DialogResult = DialogResult.Cancel

        Controls.AddRange({lblTitle, lblHint, txtCustomer, numAmount,
                           dtpIssued, dtpDue, cboStatus, btnOk, btnCancel})
    End Sub

    Private Sub AddFieldLabel(text As String, y As Integer, Optional x As Integer = 28)
        Controls.Add(New Label With {
            .Text = text, .Location = New Point(x, y), .Size = New Size(200, 18),
            .ForeColor = Color.FromArgb(71, 85, 105), .Font = New Font("Segoe UI Semibold", 8.5!)
        })
    End Sub

    Private Function MakeCombo(label As String, items As String(), y As Integer) As ComboBox
        AddFieldLabel(label, y - 20)
        Dim cb As New ComboBox With {
            .Location = New Point(28, y), .Size = New Size(424, 28),
            .DropDownStyle = ComboBoxStyle.DropDownList, .FlatStyle = FlatStyle.Flat
        }
        cb.Items.AddRange(items)
        If cb.Items.Count > 0 Then cb.SelectedIndex = 0
        Controls.Add(cb)
        Return cb
    End Function

    Private Sub Ok_Click(sender As Object, e As EventArgs)
        If txtCustomer.SelectedIndex < 0 Then
            MessageBox.Show(Me, "Please select a customer.", "New invoice",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim st As InvoiceStatus
        Select Case cboStatus.SelectedItem.ToString()
            Case "Paid"    : st = InvoiceStatus.Paid
            Case "Pending" : st = InvoiceStatus.Pending
            Case Else      : st = InvoiceStatus.Overdue
        End Select

        Dim nextId = If(AppData.Invoices.Count = 0, 1, AppData.Invoices.Max(Function(i) i.Id) + 1)
        Dim number = $"INV-{2400 + nextId:D4}"

        Dim inv As New Invoice With {
            .Id = nextId, .Number = number,
            .CustomerName = txtCustomer.SelectedItem.ToString(),
            .IssueDate = dtpIssued.Value,
            .DueDate = dtpDue.Value,
            .Amount = numAmount.Value,
            .Status = st
        }
        AppData.Invoices.Add(inv)

        DialogResult = DialogResult.OK
    End Sub
End Class