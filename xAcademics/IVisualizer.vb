Option Strict On
Imports System.Drawing
Public Interface IVisualizer
    Sub Render(root As FileSystemComponent, surface As IRenderSurface)
End Interface
