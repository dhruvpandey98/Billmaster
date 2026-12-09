Imports System.Drawing
Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmLogin
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.SuspendLayout()
        '
        ' frmLogin  (the controls are created in frmLogin.vb > BuildUI)
        '
        Me.AutoScaleDimensions = New SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = AutoScaleMode.Dpi
        Me.BackColor = Color.White
        Me.ClientSize = New Size(900, 560)
        Me.DoubleBuffered = True
        Me.Font = New Font("Segoe UI", 9.0!)
        Me.FormBorderStyle = FormBorderStyle.None
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmLogin"
        Me.ShowIcon = False
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Text = "BillMaster - Sign in"
        Me.ResumeLayout(False)
    End Sub

End Class