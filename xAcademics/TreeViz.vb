Option Strict On
Imports System.Drawing

Public Class TreeViz
    Implements IVisualizer

    Public Sub Render(root As FileSystemComponent, surface As IRenderSurface) Implements IVisualizer.Render
        Dim g = surface.G
        g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

        Dim origin As New Point(20, 20)
        Dim indent As Integer = 80
        Dim gapY As Integer = 20

        Dim currentY As Integer = origin.Y
        Dim maxRight As Integer = origin.X

        Dim f = TryCast(root, Folder)
        If f IsNot Nothing Then
            DrawFolder(g, f, origin.X + 10, currentY, indent, gapY, maxRight)
        Else
            DrawFile(g, DirectCast(root, File), origin.X + indent + 10, currentY, maxRight)
        End If

        surface.AutoScrollMin = New Size(maxRight + 80, currentY + 80)
    End Sub

    Private Sub DrawFolder(g As Graphics,
                           folder As Folder,
                           trunkX As Integer,
                           ByRef currentY As Integer,
                           indent As Integer,
                           gapY As Integer,
                           ByRef maxRight As Integer)

        Dim font = SystemFonts.MenuFont
        Dim label = folder.NameValue
        Dim textSz = TextRenderer.MeasureText(label, font)
        Dim boxW = Math.Max(80, textSz.Width + 10)
        Dim boxH = textSz.Height + 6

        Dim boxX = trunkX
        Dim boxY = currentY

        g.FillRectangle(Brushes.Gainsboro, boxX, boxY, boxW, boxH)
        g.DrawRectangle(Pens.DimGray, boxX, boxY, boxW, boxH)
        g.DrawString(label, font, Brushes.Black, boxX, boxY)

        maxRight = Math.Max(maxRight, boxX + boxW)
        Dim bottom = boxY + boxH

        Dim childY = bottom
        Dim lastMidY As Integer = -1

        For Each c In folder.Children
            childY += gapY

            If TypeOf c Is Folder Then
                Dim childTrunkX = trunkX + indent
                currentY = childY
                DrawFolder(g, DirectCast(c, Folder), childTrunkX, currentY, indent, gapY, maxRight)

                Dim midY = childY + boxH \ 2
                g.DrawLine(Pens.Silver, trunkX, midY, childTrunkX, midY)
                lastMidY = midY
                childY = currentY
            Else
                currentY = childY
                Dim fileMidY = DrawFile(g, DirectCast(c, File), trunkX + indent, currentY, maxRight)
                g.DrawLine(Pens.Silver, trunkX, fileMidY, trunkX + indent, fileMidY)
                lastMidY = fileMidY
                childY = currentY
            End If
        Next

        If lastMidY <> -1 Then
            g.DrawLine(Pens.Silver, trunkX, bottom, trunkX, lastMidY)
        End If

    End Sub

    Private Function DrawFile(g As Graphics,
                              file As File,
                              boxX As Integer,
                              ByRef currentY As Integer,
                              ByRef maxRight As Integer) As Integer

        Dim font = SystemFonts.MenuFont
        Dim label = file.NameValue
        Dim textSz = TextRenderer.MeasureText(label, font)
        Dim boxW = Math.Max(80, textSz.Width + 10)
        Dim boxH = textSz.Height + 6
        Dim boxY = currentY

        g.FillRectangle(Brushes.LightSteelBlue, boxX, boxY, boxW, boxH)
        g.DrawRectangle(Pens.DimGray, boxX, boxY, boxW, boxH)
        g.DrawString(label, font, Brushes.Black, boxX, boxY)

        maxRight = Math.Max(maxRight, boxX + boxW)
        currentY = boxY + boxH
        Return boxY + boxH \ 2
    End Function
End Class
