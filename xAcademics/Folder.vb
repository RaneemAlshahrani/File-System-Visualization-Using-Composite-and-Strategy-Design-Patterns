Option Strict On
Imports System.Collections.Generic

Public Class Folder
    Inherits FileSystemComponent

    Private ReadOnly _children As New List(Of FileSystemComponent)()

    Public Sub New(name As String)
        MyBase.New(name)
    End Sub

    Public Sub Add(child As FileSystemComponent)
        If child Is Nothing Then Throw New ArgumentNullException(NameOf(child))
        _children.Add(child)
    End Sub

    Public Sub Remove(child As FileSystemComponent)
        If child Is Nothing Then Return
        _children.Remove(child)
    End Sub

    Public ReadOnly Property Children As IReadOnlyList(Of FileSystemComponent)
        Get
            Return _children
        End Get
    End Property

    Public Overrides Function CalculateSize() As Long
        Dim sum As Long = 0
        For Each c In _children
            sum += c.CalculateSize()
        Next
        _sizeKB = sum
        Return _sizeKB
    End Function

End Class
