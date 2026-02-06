Option Strict On
Imports System.Drawing

Public Class BarChartViz
    Implements IVisualizer

    Public Sub Render(root As FileSystemComponent, surface As IRenderSurface) Implements IVisualizer.Render
        Dim g = surface.G
        g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

        Dim f = TryCast(root, Folder)
        If f Is Nothing Then
            surface.AutoScrollMin = New Size(300, 200)
            Return
        End If

        Dim origin As New Point(20, 20)
        Dim y = origin.Y, x = origin.X
        Dim barH = 24, gapY = 8
        Dim font = SystemFonts.MenuFont

        Dim items = f.Children.ToList()
        If items.Count = 0 Then
            surface.AutoScrollMin = New Size(300, 200)
            Return
        End If

        Dim maxSize = Math.Max(1L, items.Max(Function(c) c.SizeKB))
        Dim fullWidth = 800
        Dim maxRight = origin.X

        For Each c In items
            Dim frac = CDbl(c.SizeKB) / CDbl(maxSize)
            Dim w = CInt(fullWidth * frac)
            Dim brush As Brush = If(TypeOf c Is Folder, Brushes.LightSteelBlue, Brushes.Moccasin)

            g.FillRectangle(brush, x, y, w, barH)
            g.DrawRectangle(Pens.DimGray, x, y, w, barH)
            g.DrawString($"({c.SizeKB} KB) {c.NameValue}", font, Brushes.Black, x + 6, y + 4)

            y += barH + gapY
            maxRight = Math.Max(maxRight, x + w)
        Next

        surface.AutoScrollMin = New Size(maxRight + 40, y + 40)
    End Sub
End Class
