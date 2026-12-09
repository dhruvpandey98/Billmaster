Imports Microsoft.VisualBasic.ApplicationServices
Imports System.Windows.Forms

Namespace My
    ' Events available for MyApplication:
    ' Startup, Shutdown, UnhandledException, StartupNextInstance, NetworkAvailabilityChanged

    Partial Friend Class MyApplication

        ' Show the sign-in window before the main window is created.
        ' If the user closes it without signing in, the application does not start.
        Private Sub MyApplication_Startup(sender As Object, e As StartupEventArgs) Handles Me.Startup
            Using dlg As New frmLogin()
                If dlg.ShowDialog() <> DialogResult.OK Then
                    e.Cancel = True
                End If
            End Using
        End Sub

    End Class
End Namespace
