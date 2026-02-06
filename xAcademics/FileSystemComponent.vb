Option Strict On

Public MustInherit Class FileSystemComponent
    Protected ReadOnly _name As String
    Protected _sizeKB As Long

    Protected Sub New(name As String)
        _name = name
    End Sub

    Public ReadOnly Property NameValue As String
        Get
            Return _name
        End Get
    End Property

    Public ReadOnly Property SizeKB As Long
        Get
            Return _sizeKB
        End Get
    End Property

    Public MustOverride Function CalculateSize() As Long
End Class
