Imports System.Media
'Efe Awo-Osagie
'deafveid@gmail.com
'Date created 2/23/2024
'Date updated 3/1/2024
Public Class Form1
    Dim X As Integer
    Dim High_Score As Integer = -200
    Dim F As String = "Very Poor!! You're a sorry excuse for a citizen."
    Dim D As String = "Poor! Probably reconsider your citizenship."
    Dim C As String = "Neutral! You did well. But go back to your history books."
    Dim B As String = "Good! Well done, But is this the best you can do?."
    Dim A As String = "EXCELLENT!!! A proud American."
    Private Sub fp_btn_playGame_Click(sender As Object, e As EventArgs) Handles fp_btn_playGame.Click
        Page1.Visible = False
        ExtBtn2.Visible = True
        Score.Text = X
        'HighScore.Visible = True
        'HS.Visible = True
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim GameRunning As Boolean
        GameRunning = True
        Page1.Visible = True
        Page1.BringToFront()
        My.Computer.Audio.Play("qpsrtus.wav", AudioPlayMode.BackgroundLoop)

    End Sub

    Private Sub MuteToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MuteToolStripMenuItem.Click
        My.Computer.Audio.Stop()
    End Sub

    Private Sub UnmuteToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UnmuteToolStripMenuItem.Click
        My.Computer.Audio.Play("qpsrtus.wav", AudioPlayMode.BackgroundLoop)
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
        Page2.Visible = False
        ExtBtn2.Visible = False
        fp_description.Visible = True
        FinishLabel.Visible = True
        Score_Label.Visible = True
        RatingLabel.Visible = True

        Dim finalscore As Integer = X
        If finalscore <= -100 Then
            Score_Label.ForeColor = Color.Red
            Score_Label.Text = X
            RatingLabel.ForeColor = Color.Red
            RatingLabel.Text = F
        ElseIf -80 <= finalscore And finalscore < 0 Then
            Score_Label.ForeColor = Color.Orange
            Score_Label.Text = X
            RatingLabel.Text = D
            RatingLabel.ForeColor = Color.Orange
        ElseIf 0 <= finalscore And finalscore < 60 Then
            Score_Label.ForeColor = Color.DarkGray
            Score_Label.Text = X
            RatingLabel.Text = C
            RatingLabel.ForeColor = Color.DarkGray
        ElseIf 60 <= finalscore And finalscore < 140 Then
            Score_Label.ForeColor = Color.DarkBlue
            Score_Label.Text = X
            RatingLabel.Text = B
            RatingLabel.ForeColor = Color.DarkBlue
        ElseIf 140 <= finalscore And finalscore < 200 Then
            Score_Label.ForeColor = Color.Green
            Score_Label.Text = X
            RatingLabel.Text = A
            RatingLabel.ForeColor = Color.Green
        End If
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

    Private Sub VersionToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VersionToolStripMenuItem.Click
        MsgBox("Who's the President v1.0.1 (2024)", , "Game Version")
    End Sub

    Private Sub AboutCreatorToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AboutCreatorToolStripMenuItem.Click
        MsgBox("2/23/2024" & ControlChars.CrLf & "Efe Awo-Osagie, a freshman at Dickinson State University, ND." & ControlChars.CrLf & ControlChars.CrLf & "Welcomes you to Who’s the President v1.0.1, I am thrilled to introduce you to this short game crafted with passion and dedication. As the creator of this software, I embarked on a journey to further establish my knowledge on Visual Basic Programming. Having a background in Computer programming,  This game is the culmination of countless hours of research, development, and refinement, aiming to simplify complex tasks and enhance your overall experience." & ControlChars.CrLf & ControlChars.CrLf & "P.S. Don't take this game to personal ;)" & ControlChars.CrLf & "ENJOY!! :)" & ControlChars.CrLf, MsgBoxStyle.Information, "About the creator")
    End Sub
End Class