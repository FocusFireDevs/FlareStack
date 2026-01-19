Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Web1.Source = New Uri("https://flarestacksearch.pages.dev/")
        Web2.Source = New Uri("https://flarestacksearch.pages.dev/")
        Web3.Source = New Uri("https://flarestacksearch.pages.dev/")
        Web4.Source = New Uri("https://flarestacksearch.pages.dev/")
        Web1.Visible = True
        Web1.Enabled = True
        Web2.Visible = False
        Web2.Enabled = False
        Web3.Visible = False
        Web3.Enabled = False
        Web4.Visible = False
        Web4.Enabled = False
    End Sub

    Private Sub Back_Click(sender As Object, e As EventArgs) Handles Back.Click
        Web1.GoBack()
        Web2.GoBack()
        Web3.GoBack()
        Web4.GoBack()
    End Sub

    Private Sub Forward_Click(sender As Object, e As EventArgs) Handles Forward.Click
        Web1.GoForward()
        Web2.GoForward()
        Web3.GoForward()
        Web4.GoForward()
    End Sub

    Private Sub Reload_Click(sender As Object, e As EventArgs) Handles Reload.Click
        Web1.Reload()
        Web2.Reload()
        Web3.Reload()
        Web4.Reload()
    End Sub

    Private Sub Home_Click(sender As Object, e As EventArgs) Handles Home.Click
        Web1.Source = New Uri("https://flarestacksearch.pages.dev/")
        Web2.Source = New Uri("https://flarestacksearch.pages.dev/")
        Web3.Source = New Uri("https://flarestacksearch.pages.dev/")
        Web4.Source = New Uri("https://flarestacksearch.pages.dev/")
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Web1.Source = New Uri("https://ghosterysearch.com/search?q=" + TextBox1.Text)
        Web2.Source = New Uri("https://ghosterysearch.com/search?q=" + TextBox1.Text)
        Web3.Source = New Uri("https://ghosterysearch.com/search?q=" + TextBox1.Text)
        Web4.Source = New Uri("https://ghosterysearch.com/search?q=" + TextBox1.Text)
    End Sub

    Private Sub Tab1_Click(sender As Object, e As EventArgs) Handles Tab1.Click
        Web1.Visible = True
        Web1.Enabled = True
        Web2.Visible = False
        Web2.Enabled = False
        Web3.Visible = False
        Web3.Enabled = False
        Web4.Visible = False
        Web4.Enabled = False
    End Sub

    Private Sub Tab2_Click(sender As Object, e As EventArgs) Handles Tab2.Click
        Web2.Visible = True
        Web2.Enabled = True
        Web1.Visible = False
        Web1.Enabled = False
        Web3.Visible = False
        Web3.Enabled = False
        Web4.Visible = False
        Web4.Enabled = False
    End Sub

    Private Sub Tab3_Click(sender As Object, e As EventArgs) Handles Tab3.Click
        Web3.Visible = True
        Web3.Enabled = True
        Web1.Visible = False
        Web1.Enabled = False
        Web2.Visible = False
        Web2.Enabled = False
        Web4.Visible = False
        Web4.Enabled = False
    End Sub

    Private Sub Tab4_Click(sender As Object, e As EventArgs) Handles Tab4.Click
        Web4.Visible = True
        Web4.Enabled = True
        Web1.Visible = False
        Web1.Enabled = False
        Web3.Visible = False
        Web3.Enabled = False
        Web2.Visible = False
        Web2.Enabled = False
    End Sub
End Class
