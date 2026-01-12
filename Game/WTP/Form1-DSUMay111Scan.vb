Public Class Form1
    Dim X As Integer
    Private Sub fp_btn_playGame_Click(sender As Object, e As EventArgs) Handles fp_btn_playGame.Click
        ' fp_BG.Visible = False
        '  fp_btn_playGame.Visible = False
        ' fp_btn_exit.Visible = False
        ' fp_description.Visible = False
        ' fp_MenuStrip.Visible = True
        Page1.Visible = False
        ExtBtn2.Visible = True
        Score.Text = X
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Page1.Visible = True
        Page1.BringToFront()
        X = 0
        Dim rg As New Random
        My.Computer.Audio.Play("US Anthem Instrumental.wav")
        ' fp_MenuStrip.Visible = False
        '  fp_description.Text = "This Game is designed to test your knowledge about the history of U.S. presidency by getting the correct president name shown in the pictures." & ControlChars.CrLf & "Click the 'Play Game' Button when ready or Exit now"
    End Sub


    Private Sub CloseToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CloseToolStripMenuItem.Click
        Me.Close()
    End Sub

    Private Sub fp_btn_exit_Click(sender As Object, e As EventArgs) Handles fp_btn_exit.Click
        Me.Close()
    End Sub
    Private Sub ExtBtn2_Click(sender As Object, e As EventArgs) Handles ExtBtn2.Click
        Me.Close()
    End Sub
    Private Sub Q1_SubmitBtn_Click(sender As Object, e As EventArgs) Handles Q1_SubmitBtn.Click
        If RadioButton1.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton2.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton3.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton4.Checked Then
            Score.Text = X + 10
            X = Score.Text
        Else
            Score.Text = X - 10
            X = Score.Text
        End If

        Question1.Visible = False
    End Sub

    Private Sub Q2_SubmitBtn_Click(sender As Object, e As EventArgs) Handles Q2_SubmitBtn.Click
        If RadioButton5.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton6.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton7.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton8.Checked Then
            Score.Text = X + 10
            X = Score.Text
        Else
            Score.Text = X - 10
            X = Score.Text
        End If

        Question2.Visible = False
    End Sub

    Private Sub Q3_SubmitBtn_Click(sender As Object, e As EventArgs) Handles Q3_SubmitBtn.Click
        If RadioButton9.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton10.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton11.Checked Then
            Score.Text = X + 10
            X = Score.Text
        ElseIf RadioButton12.Checked Then
            Score.Text = X - 10
            X = Score.Text
        Else
            Score.Text = X - 10
            X = Score.Text
        End If

        Question3.Visible = False
    End Sub

    Private Sub Q4_SubmitBtn_Click(sender As Object, e As EventArgs) Handles Q4_SubmitBtn.Click
        If RadioButton13.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton14.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton15.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton16.Checked Then
            Score.Text = X + 10
            X = Score.Text
        Else
            Score.Text = X - 10
            X = Score.Text
        End If

        Question4.Visible = False
    End Sub

    Private Sub Q5_SubmitBtn_Click(sender As Object, e As EventArgs) Handles Q5_SubmitBtn.Click
        If RadioButton17.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton18.Checked Then
            Score.Text = X + 10
            X = Score.Text
        ElseIf RadioButton19.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton20.Checked Then
            Score.Text = X - 10
            X = Score.Text
        Else
            Score.Text = X - 10
            X = Score.Text
        End If

        Question5.Visible = False
    End Sub

    Private Sub Q6_SubmitBtn_Click(sender As Object, e As EventArgs) Handles Q6_SubmitBtn.Click
        If RadioButton21.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton22.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton23.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton24.Checked Then
            Score.Text = X + 10
            X = Score.Text
        Else
            Score.Text = X - 10
            X = Score.Text
        End If

        Question6.Visible = False
    End Sub

    Private Sub Q7_SubmitBtn_Click(sender As Object, e As EventArgs) Handles Q7_SubmitBtn.Click
        If RadioButton25.Checked Then
            Score.Text = X + 10
            X = Score.Text
        ElseIf RadioButton26.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton27.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton28.Checked Then
            Score.Text = X - 10
            X = Score.Text
        Else
            Score.Text = X - 10
            X = Score.Text
        End If

        Question7.Visible = False
    End Sub

    Private Sub Q8_SubmitBtn_Click(sender As Object, e As EventArgs) Handles Q8_SubmitBtn.Click
        If RadioButton29.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton30.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton31.Checked Then
            Score.Text = X + 10
            X = Score.Text
        ElseIf RadioButton32.Checked Then
            Score.Text = X - 10
            X = Score.Text
        Else
            Score.Text = X - 10
            X = Score.Text
        End If

        Question8.Visible = False
    End Sub

    Private Sub Q9_SubmitBtn_Click(sender As Object, e As EventArgs) Handles Q9_SubmitBtn.Click
        If RadioButton33.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton34.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton35.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton36.Checked Then
            Score.Text = X + 10
            X = Score.Text
        Else
            Score.Text = X - 10
            X = Score.Text
        End If

        Question9.Visible = False
    End Sub

    Private Sub Q10_SubmitBtn_Click(sender As Object, e As EventArgs) Handles Q10_SubmitBtn.Click
        If RadioButton37.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton38.Checked Then
            Score.Text = X + 10
            X = Score.Text
        ElseIf RadioButton39.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton40.Checked Then
            Score.Text = X - 10
            X = Score.Text
        Else
            Score.Text = X - 10
            X = Score.Text
        End If

        Question10.Visible = False
    End Sub

    Private Sub Q11_SubmitBtn_Click(sender As Object, e As EventArgs) Handles Q11_SubmitBtn.Click
        If RadioButton41.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton42.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton43.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton44.Checked Then
            Score.Text = X + 10
            X = Score.Text
        Else
            Score.Text = X - 10
            X = Score.Text
        End If

        Question11.Visible = False
    End Sub

    Private Sub Q12_SubmitBtn_Click(sender As Object, e As EventArgs) Handles Q12_SubmitBtn.Click
        If RadioButton45.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton46.Checked Then
            Score.Text = X + 10
            X = Score.Text
        ElseIf RadioButton47.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton48.Checked Then
            Score.Text = X - 10
            X = Score.Text
        Else
            Score.Text = X - 10
            X = Score.Text
        End If

        Question12.Visible = False
    End Sub

    Private Sub Q13_SubmitBtn_Click(sender As Object, e As EventArgs) Handles Q13_SubmitBtn.Click
        If RadioButton49.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton50.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton51.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton52.Checked Then
            Score.Text = X + 10
            X = Score.Text
        Else
            Score.Text = X - 10
            X = Score.Text
        End If

        Question13.Visible = False
    End Sub

    Private Sub Q14_SubmitBtn_Click(sender As Object, e As EventArgs) Handles Q14_SubmitBtn.Click
        If RadioButton53.Checked Then
            Score.Text = X + 10
            X = Score.Text
        ElseIf RadioButton54.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton55.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton56.Checked Then
            Score.Text = X - 10
            X = Score.Text
        Else
            Score.Text = X - 10
            X = Score.Text
        End If

        Question14.Visible = False
    End Sub

    Private Sub Q15_SubmitBtn_Click(sender As Object, e As EventArgs) Handles Q15_SubmitBtn.Click
        If RadioButton57.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton58.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton59.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton60.Checked Then
            Score.Text = X + 10
            X = Score.Text
        Else
            Score.Text = X - 10
            X = Score.Text
        End If

        Question15.Visible = False
    End Sub

    Private Sub Q16_SubmitBtn_Click(sender As Object, e As EventArgs) Handles Q16_SubmitBtn.Click
        If RadioButton61.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton62.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton63.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton64.Checked Then
            Score.Text = X + 10
            X = Score.Text
        Else
            Score.Text = X - 10
            X = Score.Text
        End If

        Question16.Visible = False
    End Sub

    Private Sub Q17_SubmitBtn_Click(sender As Object, e As EventArgs) Handles Q17_SubmitBtn.Click
        If RadioButton65.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton66.Checked Then
            Score.Text = X + 10
            X = Score.Text
        ElseIf RadioButton67.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton68.Checked Then
            Score.Text = X - 10
            X = Score.Text
        Else
            Score.Text = X - 10
            X = Score.Text
        End If

        Question17.Visible = False
    End Sub

    Private Sub Q18_SubmitBtn_Click(sender As Object, e As EventArgs) Handles Q18_SubmitBtn.Click
        If RadioButton69.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton70.Checked Then
            Score.Text = X - 10
            X = Score.Text
        ElseIf RadioButton71.Checked Then
            Score.Text = X + 10
            X = Score.Text
        ElseIf RadioButton72.Checked Then
            Score.Text = X - 10
            X = Score.Text
        Else
            Score.Text = X - 10
            X = Score.Text
        End If

        Question18.Visible = False
    End Sub
End Class