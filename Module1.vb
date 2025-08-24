Imports System.IO
Module Module1

    Sub Main()
        Dim texttosave = "hi json for umi"
        Dim folderpath As String = "C:\Deployents"
        Dim FILEPATH As String = Path.Combine(folderpath, "inputjson.txt")
        Try

            'If Not Directory.Exists(folderpath) Then
            '    Directory.CreateDirectory(folderpath)
            'End If
            File.WriteAllText(FILEPATH, texttosave)
        Catch ex As Exception
            Console.WriteLine(ex.Message & ex.StackTrace.ToString & " ")
            Console.ReadKey()
        End Try
    End Sub

End Module
