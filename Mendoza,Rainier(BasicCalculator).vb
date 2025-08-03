Public Class Form3
    Private Sub btnback2_Click(sender As Object, e As EventArgs) Handles btnback2.Click
        Me.Hide()
        Form1.Show()
    End Sub

    Private Sub btnsub1_Click(sender As Object, e As EventArgs) Handles btnsub1.Click
        txtanswer2.Text = Val(txtfirst2.Text) - Val(txtsecond2.Text)
    End Sub

    Private Sub btnclear2_Click(sender As Object, e As EventArgs) Handles btnclear2.Click
        txtanswer2.Text = ""
        txtfirst2.Text = ""
        txtsecond2.Text = ""
    End Sub

    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class