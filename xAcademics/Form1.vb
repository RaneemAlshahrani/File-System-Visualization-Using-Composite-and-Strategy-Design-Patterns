Option Strict On
Imports System.IO
Imports System.Drawing
Imports System.Windows.Forms

Partial Public Class Form1

    Private _root As Folder
    Private _builder As IFileSystemBuilder = New DiskFileSystemBuilder()
    Private _visualizer As IVisualizer = New TreeViz()

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DrawingPanel.AutoScroll = True
    End Sub

    Private Sub Browse1_Click(sender As Object, e As EventArgs) Handles Browse1.Click
        Using dlg As New FolderBrowserDialog()
            dlg.Description = "Select a folder to visualize"
            dlg.RootFolder = Environment.SpecialFolder.Desktop
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                _root = _builder.BuildFrom(dlg.SelectedPath)
                _root.CalculateSize()

                TreeView1.BeginUpdate()
                TreeView1.Nodes.Clear()
                TreeView1.Nodes.Add(BuildTreeNode(_root))
                TreeView1.ExpandAll()
                TreeView1.EndUpdate()

                DrawingPanel.Invalidate()
            End If
        End Using
    End Sub

    Private Sub Tree2_Click(sender As Object, e As EventArgs) Handles Tree2.Click
        _visualizer = New TreeViz()
        DrawingPanel.Invalidate()
    End Sub

    Private Sub BarChart3_Click(sender As Object, e As EventArgs) Handles BarChart3.Click
        _visualizer = New BarChartViz()
        DrawingPanel.Invalidate()
    End Sub

    Private Sub DrawingPanel_Paint(sender As Object, e As PaintEventArgs) Handles DrawingPanel.Paint
        e.Graphics.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
        e.Graphics.TranslateTransform(DrawingPanel.AutoScrollPosition.X, DrawingPanel.AutoScrollPosition.Y)

        Dim surface As New PanelSurface(DrawingPanel, e.Graphics)

        If _root Is Nothing Then
            e.Graphics.DrawString("Click Browse to choose a folder.", SystemFonts.MenuFont, Brushes.Gray, 20, 20)
            Return
        End If

        _root.Visualize(_visualizer, surface)
    End Sub

    Private Function BuildTreeNode(comp As FileSystemComponent) As TreeNode
        Dim text = $"{comp.NameValue} [{comp.SizeKB:N0} KB]"
        Dim node As New TreeNode(text) With {.Tag = comp}

        Dim folder = TryCast(comp, Folder)
        If folder IsNot Nothing Then
            For Each child In folder.Children
                node.Nodes.Add(BuildTreeNode(child))
            Next
        End If

        Return node
    End Function

End Class
