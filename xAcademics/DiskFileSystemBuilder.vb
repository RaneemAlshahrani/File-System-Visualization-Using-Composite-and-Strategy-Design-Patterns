Option Strict On
Imports System.IO

Public Class DiskFileSystemBuilder
    Implements IFileSystemBuilder

    Public Function BuildFrom(folderPath As String) As Folder Implements IFileSystemBuilder.BuildFrom
        If String.IsNullOrWhiteSpace(folderPath) Then
            Throw New ArgumentException("Folder path cannot be empty.", NameOf(folderPath))
        End If

        Dim trimmed = folderPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
        Dim name = Path.GetFileName(trimmed)
        If String.IsNullOrEmpty(name) Then name = trimmed

        Dim root As New Folder(name)
        BuildInto(root, trimmed)
        Return root
    End Function

    Private Sub BuildInto(parent As Folder, folderPath As String)
        Dim dirs() As String = Array.Empty(Of String)()
        Try
            dirs = Directory.GetDirectories(folderPath)
        Catch ex As UnauthorizedAccessException
            Return ' skip protected
        Catch ex As IOException
            Return
        End Try

        For Each dirPath As String In dirs
            Dim name = Path.GetFileName(dirPath)
            Dim f As New Folder(name)
            parent.Add(f)
            BuildInto(f, dirPath)
        Next

        Dim files() As String = Array.Empty(Of String)()
        Try
            files = Directory.GetFiles(folderPath)
        Catch ex As UnauthorizedAccessException
            Return
        Catch ex As IOException
            Return
        End Try

        For Each filePath As String In files
            Try
                Dim fi As New FileInfo(filePath)
                Dim sizeKB As Long = CLng(Math.Ceiling(fi.Length / 1024.0R))
                parent.Add(New [File](fi.Name, sizeKB))
            Catch ex As IOException

            End Try
        Next
    End Sub
End Class
