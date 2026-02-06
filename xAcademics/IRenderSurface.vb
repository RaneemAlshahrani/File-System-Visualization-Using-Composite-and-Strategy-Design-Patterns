Option Strict On
Imports System.Drawing

Public Interface IRenderSurface
    ReadOnly Property G As Graphics
    Property AutoScrollMin As Size
    ReadOnly Property Viewport As Rectangle
    Sub ClearSurface()
End Interface
