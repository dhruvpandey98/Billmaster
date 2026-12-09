Imports System.Drawing
Imports System.Windows.Forms

Public Class ucPlaceholder
    Inherits System.Windows.Forms.UserControl
    Implements IPage, IRefreshable

    Private ReadOnly _title As String
    Private ReadOnly _sub As String
    Private ReadOnly _glyph As String

    Public ReadOnly Property Title As String Implements IPage.Title
        Get
            Return _title
        End Get
    End Property

    Public ReadOnly Property Subtitle As String Implements IPage.Subtitle
        Get
            Return _sub
        End Get
    End Property

    Public Sub New(title As String, subtitle As String, glyph As String)
        _title = title
        _sub = subtitle
        _glyph = glyph

        BackColor = Color.FromArgb(244, 246, 249)
        Padding = New Padding(32, 28, 32, 24)

        Dim card As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Color.White,
            .Padding = New Padding(1)
        }
        Dim inner As New Panel With {.Dock = DockStyle.Fill, .BackColor = Color.White}

        Dim glyphLbl As New Label With {
            .Text = _glyph, .Font = New Font("Segoe UI Emoji", 36.0!),
            .ForeColor = Color.FromArgb(148, 163, 184),
            .AutoSize = False, .Size = New Size(80, 80),
            .Location = New Point(48, 64),
            .TextAlign = ContentAlignment.MiddleCenter
        }
        Dim titleLbl As New Label With {
            .Text = _title, .Font = New Font("Segoe UI Semibold", 22.0!),
            .ForeColor = Color.FromArgb(15, 23, 42),
            .AutoSize = False, .Size = New Size(600, 44),
            .Location = New Point(48, 156)
        }
        Dim subLbl As New Label With {
            .Text = _sub & " — coming soon.", .Font = New Font("Segoe UI", 11.0!),
            .ForeColor = Color.FromArgb(100, 116, 139),
            .AutoSize = False, .Size = New Size(600, 30),
            .Location = New Point(48, 204)
        }
        inner.Controls.Add(glyphLbl)
        inner.Controls.Add(titleLbl)
        inner.Controls.Add(subLbl)
        card.Controls.Add(inner)
        Controls.Add(card)
    End Sub

    Public Sub RefreshData() Implements IRefreshable.RefreshData
        ' Nothing to refresh
    End Sub
End Class