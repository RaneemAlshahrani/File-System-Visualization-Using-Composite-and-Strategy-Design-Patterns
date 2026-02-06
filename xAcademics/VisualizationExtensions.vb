Option Strict On
Imports System.Runtime.CompilerServices

Public Module VisualizationExtensions
    <Extension()>
    Public Sub Visualize(root As FileSystemComponent, vis As IVisualizer, surface As IRenderSurface)
        vis.Render(root, surface)
    End Sub
End Module
