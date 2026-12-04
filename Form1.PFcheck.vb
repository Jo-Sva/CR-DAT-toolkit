Partial Class Form1
    Private Sub AddPFcheckTab(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim tp As New TabPage("PFcheck")
        tp.Controls.Add(New PFcheckControl With {.Dock = DockStyle.Fill})
        TabControl1.TabPages.Add(tp)
    End Sub
End Class