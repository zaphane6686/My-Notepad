<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        txtbx_main = New TextBox()
        ms_kyaa = New MenuStrip()
        MenuStrip1 = New MenuStrip()
        NewToolStripMenuItem = New ToolStripMenuItem()
        QweToolStripMenuItem = New ToolStripMenuItem()
        OpenToolStripMenuItem1 = New ToolStripMenuItem()
        SaveToolStripMenuItem1 = New ToolStripMenuItem()
        CloseToolStripMenuItem2 = New ToolStripMenuItem()
        OpenToolStripMenuItem = New ToolStripMenuItem()
        FontToolStripMenuItem = New ToolStripMenuItem()
        CopyToolStripMenuItem = New ToolStripMenuItem()
        CutToolStripMenuItem = New ToolStripMenuItem()
        PasteToolStripMenuItem = New ToolStripMenuItem()
        HelpToolStripMenuItem = New ToolStripMenuItem()
        AboutToolStripMenuItem = New ToolStripMenuItem()
        sfd_main = New SaveFileDialog()
        OpenFileDialog1 = New OpenFileDialog()
        FontDialog1 = New FontDialog()
        MenuStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' txtbx_main
        ' 
        txtbx_main.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        txtbx_main.Location = New Point(0, 31)
        txtbx_main.Multiline = True
        txtbx_main.Name = "txtbx_main"
        txtbx_main.Size = New Size(1345, 684)
        txtbx_main.TabIndex = 0
        ' 
        ' ms_kyaa
        ' 
        ms_kyaa.ImageScalingSize = New Size(20, 20)
        ms_kyaa.Location = New Point(0, 28)
        ms_kyaa.Name = "ms_kyaa"
        ms_kyaa.Size = New Size(1347, 24)
        ms_kyaa.TabIndex = 1
        ms_kyaa.Text = "MenuStrip1"
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.ImageScalingSize = New Size(20, 20)
        MenuStrip1.Items.AddRange(New ToolStripItem() {NewToolStripMenuItem, OpenToolStripMenuItem, HelpToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1347, 28)
        MenuStrip1.TabIndex = 2
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' NewToolStripMenuItem
        ' 
        NewToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {QweToolStripMenuItem, OpenToolStripMenuItem1, SaveToolStripMenuItem1, CloseToolStripMenuItem2})
        NewToolStripMenuItem.Name = "NewToolStripMenuItem"
        NewToolStripMenuItem.Size = New Size(46, 24)
        NewToolStripMenuItem.Text = "File"
        ' 
        ' QweToolStripMenuItem
        ' 
        QweToolStripMenuItem.Name = "QweToolStripMenuItem"
        QweToolStripMenuItem.ShortcutKeys = Keys.Control Or Keys.F
        QweToolStripMenuItem.Size = New Size(224, 26)
        QweToolStripMenuItem.Text = "New"
        ' 
        ' OpenToolStripMenuItem1
        ' 
        OpenToolStripMenuItem1.Name = "OpenToolStripMenuItem1"
        OpenToolStripMenuItem1.ShortcutKeys = Keys.Control Or Keys.O
        OpenToolStripMenuItem1.Size = New Size(224, 26)
        OpenToolStripMenuItem1.Text = "Open"
        ' 
        ' SaveToolStripMenuItem1
        ' 
        SaveToolStripMenuItem1.Name = "SaveToolStripMenuItem1"
        SaveToolStripMenuItem1.ShortcutKeys = Keys.Control Or Keys.S
        SaveToolStripMenuItem1.Size = New Size(224, 26)
        SaveToolStripMenuItem1.Text = "Save"
        ' 
        ' CloseToolStripMenuItem2
        ' 
        CloseToolStripMenuItem2.Name = "CloseToolStripMenuItem2"
        CloseToolStripMenuItem2.ShortcutKeys = Keys.Control Or Keys.Alt Or Keys.C
        CloseToolStripMenuItem2.Size = New Size(224, 26)
        CloseToolStripMenuItem2.Text = "Close"
        ' 
        ' OpenToolStripMenuItem
        ' 
        OpenToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {FontToolStripMenuItem, CopyToolStripMenuItem, CutToolStripMenuItem, PasteToolStripMenuItem})
        OpenToolStripMenuItem.Name = "OpenToolStripMenuItem"
        OpenToolStripMenuItem.Size = New Size(49, 24)
        OpenToolStripMenuItem.Text = "Edit"
        ' 
        ' FontToolStripMenuItem
        ' 
        FontToolStripMenuItem.Name = "FontToolStripMenuItem"
        FontToolStripMenuItem.ShortcutKeys = Keys.Control Or Keys.Alt Or Keys.F
        FontToolStripMenuItem.Size = New Size(224, 26)
        FontToolStripMenuItem.Text = "Font"
        ' 
        ' CopyToolStripMenuItem
        ' 
        CopyToolStripMenuItem.Name = "CopyToolStripMenuItem"
        CopyToolStripMenuItem.ShortcutKeys = Keys.Control Or Keys.C
        CopyToolStripMenuItem.Size = New Size(224, 26)
        CopyToolStripMenuItem.Text = "Copy"
        ' 
        ' CutToolStripMenuItem
        ' 
        CutToolStripMenuItem.Name = "CutToolStripMenuItem"
        CutToolStripMenuItem.ShortcutKeys = Keys.Control Or Keys.X
        CutToolStripMenuItem.Size = New Size(224, 26)
        CutToolStripMenuItem.Text = "Cut"
        ' 
        ' PasteToolStripMenuItem
        ' 
        PasteToolStripMenuItem.Name = "PasteToolStripMenuItem"
        PasteToolStripMenuItem.ShortcutKeys = Keys.Control Or Keys.V
        PasteToolStripMenuItem.Size = New Size(224, 26)
        PasteToolStripMenuItem.Text = "Paste"
        ' 
        ' HelpToolStripMenuItem
        ' 
        HelpToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {AboutToolStripMenuItem})
        HelpToolStripMenuItem.Name = "HelpToolStripMenuItem"
        HelpToolStripMenuItem.Size = New Size(55, 24)
        HelpToolStripMenuItem.Text = "Help"
        ' 
        ' AboutToolStripMenuItem
        ' 
        AboutToolStripMenuItem.Name = "AboutToolStripMenuItem"
        AboutToolStripMenuItem.Size = New Size(224, 26)
        AboutToolStripMenuItem.Text = "About"
        ' 
        ' sfd_main
        ' 
        sfd_main.Filter = " Text files|*.txt"
        ' 
        ' OpenFileDialog1
        ' 
        OpenFileDialog1.FileName = "OpenFileDialog1"
        OpenFileDialog1.Filter = " Text files|*.txt"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1347, 715)
        Controls.Add(txtbx_main)
        Controls.Add(ms_kyaa)
        Controls.Add(MenuStrip1)
        MainMenuStrip = ms_kyaa
        Name = "Form1"
        Text = "My Notepad"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtbx_main As TextBox
    Friend WithEvents ms_kyaa As MenuStrip
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents NewToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents OpenToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents sfd_main As SaveFileDialog
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents QweToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents OpenToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents SaveToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents CloseToolStripMenuItem2 As ToolStripMenuItem
    Friend WithEvents FontToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents FontDialog1 As FontDialog
    Friend WithEvents CopyToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PasteToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents HelpToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AboutToolStripMenuItem As ToolStripMenuItem

End Class
