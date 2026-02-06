Option Strict On
Imports System.Drawing
Imports System.Windows.Forms

Public Class PanelSurface
    Implements IRenderSurface

    Private ReadOnly _panel As Panel
    Private ReadOnly _g As Graphics

    Public Sub New(panel As Panel, g As Graphics)
        _panel = panel
        _g = g
    End Sub

    Public ReadOnly Property G As Graphics Implements IRenderSurface.G
        Get
            Return _g
        End Get
    End Property

    Public Property AutoScrollMin As Size Implements IRenderSurface.AutoScrollMin
        Get
            Return _panel.AutoScrollMinSize
        End Get
        Set(value As Size)
            _panel.AutoScrollMinSize = value
        End Set
    End Property

    Public ReadOnly Property Viewport As Rectangle Implements IRenderSurface.Viewport
        Get
            Return _panel.ClientRectangle
        End Get
    End Property

    Public Sub ClearSurface() Implements IRenderSurface.ClearSurface
        _g.Clear(SystemColors.Window)
    End Sub
End Class
