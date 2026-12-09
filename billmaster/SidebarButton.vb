Imports System.ComponentModel
Imports System.Drawing.Drawing2D
Imports System.Drawing.Text

Public Class SidebarButton
    Inherits Control

    Friend Shared ReadOnly AccentColor As Color = Color.FromArgb(96, 165, 250)
    Friend Shared ReadOnly MutedColor As Color = Color.FromArgb(148, 163, 184)
    Friend Shared ReadOnly DangerColor As Color = Color.FromArgb(248, 113, 113)

    Private Shared ReadOnly IconFontName As String = ResolveIconFont()
    Private Shared ReadOnly IconFont As New Font(IconFontName, 13.0F, FontStyle.Regular, GraphicsUnit.Point)
    Private Shared ReadOnly TextFont As New Font("Segoe UI", 10.0F, FontStyle.Regular, GraphicsUnit.Point)
    Private Shared ReadOnly TextFontActive As New Font("Segoe UI Semibold", 10.0F, FontStyle.Regular, GraphicsUnit.Point)

    Private Const TF_ICON As TextFormatFlags = TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding Or TextFormatFlags.NoPrefix
    Private Const TF_TEXT As TextFormatFlags = TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix

    Private _glyph As String = ""
    Private _active As Boolean
    Private _collapsed As Boolean
    Private _isDanger As Boolean
    Private _isHover As Boolean
    Private _pressed As Boolean
    Private _hoverT As Single
    Private ReadOnly _timer As New Timer() With {.Interval = 15}

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        Cursor = Cursors.Hand
        Size = New Size(260, 44)
        AddHandler _timer.Tick, AddressOf OnAnimTick
    End Sub

    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property IconGlyph As String
        Get
            Return _glyph
        End Get
        Set(value As String)
            _glyph = value
            Invalidate()
        End Set
    End Property

    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property IsActive As Boolean
        Get
            Return _active
        End Get
        Set(value As Boolean)
            _active = value
            Invalidate()
        End Set
    End Property

    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property IsCollapsed As Boolean
        Get
            Return _collapsed
        End Get
        Set(value As Boolean)
            _collapsed = value
            Invalidate()
        End Set
    End Property

    <DefaultValue(False)>
    Public Property IsDanger As Boolean
        Get
            Return _isDanger
        End Get
        Set(value As Boolean)
            _isDanger = value
            Invalidate()
        End Set
    End Property

    Protected Overrides Sub OnTextChanged(e As EventArgs)
        MyBase.OnTextChanged(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        MyBase.OnMouseEnter(e)
        _isHover = True
        _timer.Start()
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        MyBase.OnMouseLeave(e)
        _isHover = False
        _pressed = False
        _timer.Start()
    End Sub

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        MyBase.OnMouseDown(e)
        If e.Button = MouseButtons.Left Then _pressed = True : Invalidate()
    End Sub

    Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
        MyBase.OnMouseUp(e)
        _pressed = False
        Invalidate()
    End Sub

    Private Sub OnAnimTick(sender As Object, e As EventArgs)
        Dim target As Single = If(_isHover, 1.0F, 0.0F)
        Dim d As Single = target - _hoverT
        If Math.Abs(d) < 0.08F Then
            _hoverT = target
            _timer.Stop()
        Else
            _hoverT += Math.Sign(d) * 0.16F
        End If
        Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.Clear(If(Parent IsNot Nothing, Parent.BackColor, BackColor))

        Dim r As New Rectangle(10, 2, Width - 21, Height - 5)

        Dim fillColor As Color
        If _active Then
            fillColor = Color.FromArgb(If(_pressed, 58, 42), AccentColor)
        Else
            Dim tint As Color = If(_isDanger, DangerColor, Color.White)
            Dim a As Integer = CInt(_hoverT * If(_isDanger, 30, 20)) + If(_pressed, 10, 0)
            fillColor = Color.FromArgb(a, tint)
        End If

        If fillColor.A > 0 Then
            Using p As GraphicsPath = RoundedRect(r, 10), b As New SolidBrush(fillColor)
                g.FillPath(b, p)
            End Using
        End If

        If _active Then
            Using p As GraphicsPath = RoundedRect(New Rectangle(-4, (Height - 22) \ 2, 8, 22), 4),
                  b As New SolidBrush(AccentColor)
                g.FillPath(b, p)
            End Using
        End If

        Dim textCol, iconCol As Color
        If _active Then
            textCol = Color.White
            iconCol = AccentColor
        ElseIf _isDanger Then
            textCol = Lerp(DangerColor, Color.FromArgb(252, 165, 165), _hoverT)
            iconCol = textCol
        Else
            textCol = Lerp(MutedColor, Color.White, _hoverT)
            iconCol = Lerp(MutedColor, Color.FromArgb(226, 232, 240), _hoverT)
        End If

        If Not String.IsNullOrEmpty(_glyph) Then
            Dim iconRect As Rectangle = If(_collapsed, r, New Rectangle(r.Left + 8, 0, 28, Height))
            TextRenderer.DrawText(g, _glyph, IconFont, iconRect, iconCol, TF_ICON)
        End If

        If Not _collapsed Then
            Dim textRect As New Rectangle(r.Left + 46, 0, Math.Max(0, r.Width - 50), Height)
            TextRenderer.DrawText(g, Text, If(_active, TextFontActive, TextFont), textRect, textCol, TF_TEXT)
        End If
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then _timer.Dispose()
        MyBase.Dispose(disposing)
    End Sub

    Private Shared Function Lerp(a As Color, b As Color, t As Single) As Color
        Return Color.FromArgb(CInt(a.R + (b.R - a.R) * t),
                              CInt(a.G + (b.G - a.G) * t),
                              CInt(a.B + (b.B - a.B) * t))
    End Function

    Private Shared Function ResolveIconFont() As String
        Using fc As New InstalledFontCollection()
            For Each fam In fc.Families
                If fam.Name = "Segoe Fluent Icons" Then Return fam.Name
            Next
        End Using
        Return "Segoe MDL2 Assets"
    End Function
End Class

Friend Module UiHelpers
    Friend Function RoundedRect(r As Rectangle, radius As Integer) As GraphicsPath
        Dim d As Integer = radius * 2
        Dim p As New GraphicsPath()
        p.AddArc(r.X, r.Y, d, d, 180, 90)
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90)
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90)
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90)
        p.CloseFigure()
        Return p
    End Function

    Friend Function CreateLogoMark(size As Integer) As Bitmap
        Dim bmp As New Bitmap(size, size)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.SmoothingMode = SmoothingMode.AntiAlias
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit
            Dim rect As New Rectangle(0, 0, size - 1, size - 1)
            Using p As GraphicsPath = RoundedRect(rect, size \ 4),
                  br As New LinearGradientBrush(rect, Color.FromArgb(59, 130, 246), Color.FromArgb(124, 92, 246), 45.0F)
                g.FillPath(br, p)
            End Using
            Using f As New Font("Segoe UI", size * 0.42F, FontStyle.Bold, GraphicsUnit.Pixel),
                  sf As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                g.DrawString("B", f, Brushes.White, New RectangleF(0, 1, size, size), sf)
            End Using
        End Using
        Return bmp
    End Function
End Module