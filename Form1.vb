Public Class Form1
    Private Sub btnProcessData_Click(sender As Object, e As EventArgs) Handles btnProcessData.Click

        'Gender Variable
        Dim gender As String = ""

        If radMale.Checked = True Then
            gender = "Male"
        ElseIf radFemale.Checked = True Then
            gender = "Female"
        End If

        'Variables
        Dim clientID As String = txtClientID.Text
        Dim fullName As String = txtFullName.Text
        Dim trainingProgram As String = cmbTrainingProgram.Text
        Dim duration As String = txtDuration.Text
        Dim skillLevel As String = cmbSkillsLevel.Text
        Dim product As String = cmbProduct.Text

        Dim price As Decimal
        Dim quantity As Integer
        Dim total As Decimal

        'Validation
        If txtClientID.Text = "" Or txtFullName.Text = "" Then
            MessageBox.Show("Please enter client details")
            Exit Sub
        End If

        If cmbTrainingProgram.SelectedIndex = -1 Then
            MessageBox.Show("Please select a training program")
            Exit Sub
        End If

        If cmbProduct.SelectedIndex = -1 Then
            MessageBox.Show("Please select a product")
            Exit Sub
        End If

        'Convert values
        price = Val(txtPrice.Text)
        quantity = Val(txtQty.Text)

        'Calculate Total
        total = price * quantity

        'Display total
        txtTotal.Text = total.ToString()

        'Display in ListBox
        lstDisplay.Items.Add(" --CLIENT DETAILS--")
        lstDisplay.Items.Add("Client ID: " & clientID)
        lstDisplay.Items.Add("Full Name: " & fullName)
        lstDisplay.Items.Add("Gender: " & gender)

        lstDisplay.Items.Add(" ")

        lstDisplay.Items.Add("--TRAINING DETAILS --")
        lstDisplay.Items.Add("Training Program: " & trainingProgram)
        lstDisplay.Items.Add("Duration: " & duration)
        lstDisplay.Items.Add("Skill Level: " & skillLevel)

        lstDisplay.Items.Add(" ")

        lstDisplay.Items.Add("--PRODUCT DETAILS --")
        lstDisplay.Items.Add("Product: " & product)
        lstDisplay.Items.Add("Price: R" & price)
        lstDisplay.Items.Add("Quantity: " & quantity)
        lstDisplay.Items.Add("Total Value: R" & total)

        lstDisplay.Items.Add(" ")
        lstDisplay.Items.Add("-----------------------------")


    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Products
        cmbProduct.Items.Add("Braille Book")
        cmbProduct.Items.Add("Walking Cane")
        cmbProduct.Items.Add("Brush")
        cmbProduct.Items.Add("Mat")

        'Training Programs
        cmbTrainingProgram.Items.Add("Braille Training")
        cmbTrainingProgram.Items.Add("Mobility Training")
        cmbTrainingProgram.Items.Add("Vocational Training")

        'Skills 
        cmbSkillsLevel.Items.Add("Beginner")
        cmbSkillsLevel.Items.Add("Intermediate")
        cmbSkillsLevel.Items.Add("Advanced")



        radFemale.Checked = True
        radMale.Checked = False

    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtClientID.Clear()
        txtFullName.Clear()
        txtPrice.Clear()
        txtQty.Clear()
        txtTotal.Clear()
        txtDuration.Clear()
        cmbTrainingProgram.SelectedIndex = -1
        cmbSkillsLevel.SelectedIndex = -1
        cmbProduct.SelectedIndex = -1

        radMale.Checked = False
        radFemale.Checked = False

        lstDisplay.Items.Clear()
    End Sub

    Private Sub cmbProgram_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbTrainingProgram.SelectedIndexChanged

        If cmbTrainingProgram.Text = "Braille Training" Then

            cmbProduct.Text = "Braille Book"
            txtPrice.Text = "150"

        ElseIf cmbTrainingProgram.Text = "Mobility Training" Then

            cmbProduct.Text = "Walking Cane"
            txtPrice.Text = "200"

        ElseIf cmbTrainingProgram.Text = "Vocational Training" Then

            cmbProduct.Text = "Brush"
            txtPrice.Text = "50"

        End If

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Application.Exit()
    End Sub
End Class
