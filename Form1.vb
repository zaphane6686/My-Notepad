Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Form1
    Private Sub QweToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles QweToolStripMenuItem.Click
        txtbx_main.Clear()
    End Sub

    Private Sub OpenToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles OpenToolStripMenuItem1.Click
        OpenFileDialog1.ShowDialog()
        If OpenFileDialog1.FileName = "" Then
            Exit Sub
        End If
        ' this part loads the file 
        Dim Tmp As String
        Tmp = ""
        FileSystem.FileOpen(1, OpenFileDialog1.FileName, OpenMode.Input)
        Do While Not FileSystem.EOF(1)
            Tmp = Tmp & FileSystem.LineInput(1)
            If Not FileSystem.EOF(1) Then
                Tmp = Tmp & Chr(13) & Chr(10)
            End If
        Loop
        FileSystem.FileClose(1)
        txtbx_main.Text = Tmp
    End Sub

    Private Sub SaveToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles SaveToolStripMenuItem1.Click
        sfd_main.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*"
        Try
            sfd_main.ShowDialog()
            If sfd_main.FileName = "" Then
                Exit Sub
            End If
            FileSystem.FileOpen(1, sfd_main.FileName, OpenMode.Output)
            FileSystem.Print(1, txtbx_main.Text)
            FileSystem.FileClose(1)
        Catch ex As Exception
            MsgBox("An error occurred while trying to save the file: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub FontToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles FontToolStripMenuItem.Click
        FontDialog1.ShowDialog()
        txtbx_main.Font = FontDialog1.Font
    End Sub
    Private Sub CopyToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CopyToolStripMenuItem.Click
        Clipboard.SetText(txtbx_main.SelectedText)
    End Sub

    Private Sub CutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CutToolStripMenuItem.Click
        Clipboard.SetText(txtbx_main.SelectedText)
        txtbx_main.SelectedText = ""
    End Sub

    Private Sub PasteToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PasteToolStripMenuItem.Click
        txtbx_main.SelectedText = Clipboard.GetText
    End Sub

    Private Sub AboutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AboutToolStripMenuItem.Click
        MsgBox("This application is a test of making a notepad application out 
of VB.NET", MsgBoxStyle.OkOnly, "About My Notepad")
    End Sub

    Private Sub CloseToolStripMenuItem2_Click(sender As Object, e As EventArgs) Handles CloseToolStripMenuItem2.Click
        Me.Close()
    End Sub
End Class
