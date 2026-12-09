Imports System.Drawing
Imports System.Windows.Forms
Imports System.Drawing.Drawing2D
Imports System.Runtime.InteropServices

Partial Class frmDashboard

    <DllImport("user32.dll")> Private Shared Function ReleaseCapture() As Boolean
    End Function
    <DllImport("user32.dll")> Private Shared Function SendMessage(hWnd As IntPtr, msg As Integer, wParam As Integer, lParam As Integer) As IntPtr
    End Function

    Private Const WM_NCLBUTTONDOWN As Integer = &HA1
    Private Const WM_NCHITTEST As Integer = &H84
    Private Const WM_GETMINMAXINFO As Integer = &H24
    Private Const HTCAPTION As Integer = 2
    Private Const WS_MINIMIZEBOX As Integer = &H20000
    Private Const WS_MAXIMIZEBOX As Integer = &H10000

    Private Const HTLEFT As Integer = 10
    Private Const HTRIGHT As Integer = 11
    Private Const HTTOP As Integer = 12
    Private Const HTTOPLEFT As Integer = 13
    Private Const HTTOPRIGHT As Integer = 14
    Private Const HTBOTTOM As Integer = 15
    Private Const HTBOTTOMLEFT As Integer = 16
    Private Const HTBOTTOMRIGHT As Integer = 17

    Private Const RESIZE_BORDER As Integer = 6
    Private _lastHeaderClick As Integer

    <StructLayout(LayoutKind.Sequential)>
    Private Structure NativePoint
        Public X As Integer
        Public Y As Integer
    End Structure

    <StructLayout(LayoutKind.Sequential)>
    Private Structure MINMAXINFO
        Public ptReserved As NativePoint
        Public ptMaxSize As NativePoint
        Public ptMaxPosition As NativePoint
        Public ptMinTrackSize As NativePoint
        Public ptMaxTrackSize As NativePoint
    End Structure

    Protected Overrides ReadOnly Property CreateParams As CreateParams
        Get
            Dim cp = MyBase.CreateParams
            cp.Style = cp.Style Or WS_MINIMIZEBOX Or WS_MAXIMIZEBOX
            Return cp
        End Get
    End Property

    Private Sub Chrome_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        RoundPicture(picUser)
        AppData.Reload()
        FitToScreen()
    End Sub

    ' Makes sure the window never ends up larger than the screen (high-DPI safe)
    Private Sub FitToScreen()
        Dim wa = Screen.FromControl(Me).WorkingArea

        ' Never let the minimum size be larger than the screen
        Me.MinimumSize = New Size(Math.Min(Me.MinimumSize.Width, wa.Width),
                                  Math.Min(Me.MinimumSize.Height, wa.Height))

        ' Size used when the window is restored (not maximized)
        Dim w = Math.Min(Me.Width, CInt(wa.Width * 0.9))
        Dim h = Math.Min(Me.Height, CInt(wa.Height * 0.9))
        Me.Size = New Size(w, h)
        Me.Location = New Point(wa.Left + (wa.Width - w) \ 2, wa.Top + (wa.Height - h) \ 2)

        ' Start filling the screen (taskbar stays visible)
        Me.WindowState = FormWindowState.Maximized
    End Sub

    Private Sub Header_MouseDown(sender As Object, e As MouseEventArgs) _
        Handles pnlHeader.MouseDown, lblPageTitle.MouseDown, lblPageSubtitle.MouseDown

        If e.Button <> MouseButtons.Left Then Return

        Dim now = Environment.TickCount
        Dim delta = now - _lastHeaderClick
        If delta >= 0 AndAlso delta < 350 Then
            _lastHeaderClick = 0
            ToggleMaximize()
            Return
        End If

        _lastHeaderClick = now
        ReleaseCapture()
        SendMessage(Me.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0)
    End Sub

    Private Sub ToggleMaximize()
        Me.WindowState = If(Me.WindowState = FormWindowState.Maximized,
                            FormWindowState.Normal, FormWindowState.Maximized)
    End Sub

    Private Sub btnMinimize_Click(sender As Object, e As EventArgs) Handles btnMinimize.Click
        Me.WindowState = FormWindowState.Minimized
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnClose_MouseEnter(sender As Object, e As EventArgs) Handles btnClose.MouseEnter
        btnClose.ForeColor = Color.FromArgb(185, 28, 28)
    End Sub

    Private Sub btnClose_MouseLeave(sender As Object, e As EventArgs) Handles btnClose.MouseLeave
        btnClose.ForeColor = Color.FromArgb(71, 85, 105)
    End Sub

    Private Sub picUser_SizeChanged(sender As Object, e As EventArgs) Handles picUser.SizeChanged
        RoundPicture(picUser)
    End Sub

    Private Shared Sub RoundPicture(pic As PictureBox)
        Using gp As New GraphicsPath()
            gp.AddEllipse(0, 0, pic.Width - 1, pic.Height - 1)
            pic.Region = New Region(gp)
        End Using
    End Sub

    Protected Overrides Sub WndProc(ByRef m As Message)
        If m.Msg = WM_NCHITTEST Then
            MyBase.WndProc(m)
            If m.Result = New IntPtr(1) Then ' HTCLIENT
                Dim x = CInt(m.LParam.ToInt32() And &HFFFF)
                Dim y = CInt((m.LParam.ToInt32() >> 16) And &HFFFF)
                Dim pos = PointToClient(New Point(x, y))
                Dim w = ClientSize.Width
                Dim h = ClientSize.Height

                Dim leftEdge = pos.X <= RESIZE_BORDER
                Dim rightEdge = pos.X >= w - RESIZE_BORDER
                Dim topEdge = pos.Y <= RESIZE_BORDER
                Dim bottomEdge = pos.Y >= h - RESIZE_BORDER

                If topEdge AndAlso leftEdge Then
                    m.Result = New IntPtr(HTTOPLEFT)
                ElseIf topEdge AndAlso rightEdge Then
                    m.Result = New IntPtr(HTTOPRIGHT)
                ElseIf bottomEdge AndAlso leftEdge Then
                    m.Result = New IntPtr(HTBOTTOMLEFT)
                ElseIf bottomEdge AndAlso rightEdge Then
                    m.Result = New IntPtr(HTBOTTOMRIGHT)
                ElseIf leftEdge Then
                    m.Result = New IntPtr(HTLEFT)
                ElseIf rightEdge Then
                    m.Result = New IntPtr(HTRIGHT)
                ElseIf topEdge Then
                    m.Result = New IntPtr(HTTOP)
                ElseIf bottomEdge Then
                    m.Result = New IntPtr(HTBOTTOM)
                End If
            End If
            Return
        End If

        If m.Msg = WM_GETMINMAXINFO Then
            Dim mmi = Marshal.PtrToStructure(Of MINMAXINFO)(m.LParam)
            Dim scr As Screen = Screen.FromHandle(Me.Handle)
            mmi.ptMaxPosition.X = scr.WorkingArea.X - scr.Bounds.X
            mmi.ptMaxPosition.Y = scr.WorkingArea.Y - scr.Bounds.Y
            mmi.ptMaxSize.X = scr.WorkingArea.Width
            mmi.ptMaxSize.Y = scr.WorkingArea.Height
            mmi.ptMinTrackSize.X = Me.MinimumSize.Width
            mmi.ptMinTrackSize.Y = Me.MinimumSize.Height
            Marshal.StructureToPtr(mmi, m.LParam, True)
            Return
        End If

        MyBase.WndProc(m)
    End Sub
End Class