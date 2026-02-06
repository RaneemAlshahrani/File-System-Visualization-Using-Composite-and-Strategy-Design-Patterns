Option Strict On

Public Class File
    Inherits FileSystemComponent

    Private ReadOnly _fileSizeKB As Long
    Public ReadOnly Property Extension As String

    Public Sub New(name As String, sizeKB As Long)
        MyBase.New(name)
        _fileSizeKB = sizeKB
        Dim dot = name.LastIndexOf("."c)
        Extension = If(dot >= 0, name.Substring(dot + 1), "")
    End Sub

    Public Overrides Function CalculateSize() As Long
        _sizeKB = _fileSizeKB
        Return _sizeKB
    End Function
End Class
