<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        DrawingPanel = New Panel()
        TreeView1 = New TreeView()
        Browse1 = New Button()
        Tree2 = New Button()
        BarChart3 = New Button()
        SuspendLayout()
        ' 
        ' DrawingPanel
        ' 
        DrawingPanel.BackgroundImageLayout = ImageLayout.Zoom
        DrawingPanel.BorderStyle = BorderStyle.FixedSingle
        DrawingPanel.Location = New Point(463, 91)
        DrawingPanel.Margin = New Padding(4, 5, 4, 5)
        DrawingPanel.Name = "DrawingPanel"
        DrawingPanel.Size = New Size(743, 532)
        DrawingPanel.AutoScroll = True
        DrawingPanel.TabIndex = 0
        ' 
        ' TreeView1
        ' 
        TreeView1.Location = New Point(38, 31)
        TreeView1.Name = "TreeView1"
        TreeView1.Size = New Size(309, 534)
        TreeView1.TabIndex = 4
        ' 
        ' Browse1
        ' 
        Browse1.BackColor = SystemColors.ButtonShadow
        Browse1.Location = New Point(187, 589)
        Browse1.Name = "Browse1"
        Browse1.Size = New Size(160, 34)
        Browse1.TabIndex = 5
        Browse1.Text = "Browse"
        Browse1.UseVisualStyleBackColor = False
        ' 
        ' Tree2
        ' 
        Tree2.BackColor = SystemColors.ButtonShadow
        Tree2.ForeColor = SystemColors.ControlText
        Tree2.Location = New Point(463, 31)
        Tree2.Name = "Tree2"
        Tree2.Size = New Size(160, 34)
        Tree2.TabIndex = 6
        Tree2.Text = "Tree"
        Tree2.UseVisualStyleBackColor = False
        ' 
        ' BarChart3
        ' 
        BarChart3.BackColor = SystemColors.ButtonShadow
        BarChart3.BackgroundImageLayout = ImageLayout.None
        BarChart3.Location = New Point(661, 31)
        BarChart3.Name = "BarChart3"
        BarChart3.Size = New Size(160, 34)
        BarChart3.TabIndex = 7
        BarChart3.Text = "Bar Chart"
        BarChart3.UseVisualStyleBackColor = False
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1247, 666)
        Controls.Add(BarChart3)
        Controls.Add(Tree2)
        Controls.Add(Browse1)
        Controls.Add(TreeView1)
        Controls.Add(DrawingPanel)
        Margin = New Padding(4, 5, 4, 5)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)

    End Sub

    Friend WithEvents DrawingPanel As Panel
    Friend WithEvents TreeView1 As TreeView
    Friend WithEvents Browse1 As Button
    Friend WithEvents Tree2 As Button
    Friend WithEvents BarChart3 As Button
End Class
