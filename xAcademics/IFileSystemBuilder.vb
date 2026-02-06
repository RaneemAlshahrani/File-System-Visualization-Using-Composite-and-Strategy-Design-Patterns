Option Strict On
Imports System.IO

Public Interface IFileSystemBuilder
    Function BuildFrom(folderPath As String) As Folder
End Interface
