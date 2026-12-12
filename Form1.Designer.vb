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
        Label1 = New Label()
        GroupBox = New GroupBox()
        radFemale = New RadioButton()
        radMale = New RadioButton()
        txtFullName = New TextBox()
        txtClientID = New TextBox()
        Age = New Label()
        Label3 = New Label()
        Label2 = New Label()
        GroupBox2 = New GroupBox()
        cmbSkillsLevel = New ComboBox()
        Label12 = New Label()
        cmbTrainingProgram = New ComboBox()
        Label5 = New Label()
        Label10 = New Label()
        txtDuration = New TextBox()
        GroupBox3 = New GroupBox()
        cmbProduct = New ComboBox()
        txtPrice = New TextBox()
        txtQty = New TextBox()
        Label6 = New Label()
        Label9 = New Label()
        Label8 = New Label()
        btnClear = New Button()
        Label7 = New Label()
        txtTotal = New TextBox()
        btnProcessData = New Button()
        lstDisplay = New ListBox()
        PictureBox1 = New PictureBox()
        btnExit = New Button()
        GroupBox.SuspendLayout()
        GroupBox2.SuspendLayout()
        GroupBox3.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Stencil", 25.8000011F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.DimGray
        Label1.Location = New Point(187, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(686, 52)
        Label1.TabIndex = 0
        Label1.Text = "VISION EMPOWERMENT SYSTEM "
        ' 
        ' GroupBox
        ' 
        GroupBox.Controls.Add(radFemale)
        GroupBox.Controls.Add(radMale)
        GroupBox.Controls.Add(txtFullName)
        GroupBox.Controls.Add(txtClientID)
        GroupBox.Controls.Add(Age)
        GroupBox.Controls.Add(Label3)
        GroupBox.Controls.Add(Label2)
        GroupBox.Location = New Point(12, 392)
        GroupBox.Name = "GroupBox"
        GroupBox.Size = New Size(259, 153)
        GroupBox.TabIndex = 1
        GroupBox.TabStop = False
        GroupBox.Text = "CLIENT INFORMATION"
        ' 
        ' radFemale
        ' 
        radFemale.AutoSize = True
        radFemale.Location = New Point(175, 109)
        radFemale.Name = "radFemale"
        radFemale.Size = New Size(78, 24)
        radFemale.TabIndex = 9
        radFemale.TabStop = True
        radFemale.Text = "Female"
        radFemale.UseVisualStyleBackColor = True
        ' 
        ' radMale
        ' 
        radMale.AutoSize = True
        radMale.Location = New Point(87, 111)
        radMale.Name = "radMale"
        radMale.Size = New Size(63, 24)
        radMale.TabIndex = 8
        radMale.TabStop = True
        radMale.Text = "Male"
        radMale.UseVisualStyleBackColor = True
        ' 
        ' txtFullName
        ' 
        txtFullName.Location = New Point(87, 61)
        txtFullName.Name = "txtFullName"
        txtFullName.Size = New Size(152, 27)
        txtFullName.TabIndex = 7
        ' 
        ' txtClientID
        ' 
        txtClientID.Location = New Point(87, 26)
        txtClientID.Name = "txtClientID"
        txtClientID.Size = New Size(152, 27)
        txtClientID.TabIndex = 6
        ' 
        ' Age
        ' 
        Age.AutoSize = True
        Age.Location = New Point(6, 113)
        Age.Name = "Age"
        Age.Size = New Size(57, 20)
        Age.TabIndex = 2
        Age.Text = "Gender"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(6, 68)
        Label3.Name = "Label3"
        Label3.Size = New Size(79, 20)
        Label3.TabIndex = 1
        Label3.Text = "Full Name:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(6, 32)
        Label2.Name = "Label2"
        Label2.Size = New Size(69, 20)
        Label2.TabIndex = 0
        Label2.Text = "Client ID:"
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Controls.Add(cmbSkillsLevel)
        GroupBox2.Controls.Add(Label12)
        GroupBox2.Controls.Add(cmbTrainingProgram)
        GroupBox2.Controls.Add(Label5)
        GroupBox2.Controls.Add(Label10)
        GroupBox2.Controls.Add(txtDuration)
        GroupBox2.Location = New Point(290, 392)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(287, 153)
        GroupBox2.TabIndex = 2
        GroupBox2.TabStop = False
        GroupBox2.Text = " TRAINEE MANAGEMENT"
        ' 
        ' cmbSkillsLevel
        ' 
        cmbSkillsLevel.FormattingEnabled = True
        cmbSkillsLevel.Location = New Point(141, 112)
        cmbSkillsLevel.Name = "cmbSkillsLevel"
        cmbSkillsLevel.Size = New Size(137, 28)
        cmbSkillsLevel.TabIndex = 6
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Location = New Point(19, 111)
        Label12.Name = "Label12"
        Label12.Size = New Size(74, 20)
        Label12.TabIndex = 8
        Label12.Text = "Skill level:"
        ' 
        ' cmbTrainingProgram
        ' 
        cmbTrainingProgram.FormattingEnabled = True
        cmbTrainingProgram.Location = New Point(141, 29)
        cmbTrainingProgram.Name = "cmbTrainingProgram"
        cmbTrainingProgram.Size = New Size(137, 28)
        cmbTrainingProgram.TabIndex = 3
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(8, 32)
        Label5.Name = "Label5"
        Label5.Size = New Size(127, 20)
        Label5.TabIndex = 0
        Label5.Text = "Training program:"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New Point(19, 68)
        Label10.Name = "Label10"
        Label10.Size = New Size(70, 20)
        Label10.TabIndex = 3
        Label10.Text = "Duration:"
        ' 
        ' txtDuration
        ' 
        txtDuration.Location = New Point(141, 73)
        txtDuration.Name = "txtDuration"
        txtDuration.Size = New Size(137, 27)
        txtDuration.TabIndex = 6
        ' 
        ' GroupBox3
        ' 
        GroupBox3.Controls.Add(cmbProduct)
        GroupBox3.Controls.Add(txtPrice)
        GroupBox3.Controls.Add(txtQty)
        GroupBox3.Controls.Add(Label6)
        GroupBox3.Controls.Add(Label9)
        GroupBox3.Controls.Add(Label8)
        GroupBox3.Location = New Point(609, 392)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Size = New Size(307, 153)
        GroupBox3.TabIndex = 2
        GroupBox3.TabStop = False
        GroupBox3.Text = "PRODUCTION WORKER MANAGEMENT"
        ' 
        ' cmbProduct
        ' 
        cmbProduct.FormattingEnabled = True
        cmbProduct.Location = New Point(97, 29)
        cmbProduct.Name = "cmbProduct"
        cmbProduct.Size = New Size(151, 28)
        cmbProduct.TabIndex = 9
        ' 
        ' txtPrice
        ' 
        txtPrice.Location = New Point(97, 73)
        txtPrice.Name = "txtPrice"
        txtPrice.Size = New Size(151, 27)
        txtPrice.TabIndex = 6
        ' 
        ' txtQty
        ' 
        txtQty.Location = New Point(97, 113)
        txtQty.Name = "txtQty"
        txtQty.Size = New Size(151, 27)
        txtQty.TabIndex = 6
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(6, 116)
        Label6.Name = "Label6"
        Label6.Size = New Size(68, 20)
        Label6.TabIndex = 4
        Label6.Text = "Quantity:"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(15, 76)
        Label9.Name = "Label9"
        Label9.Size = New Size(44, 20)
        Label9.TabIndex = 1
        Label9.Text = "Price:"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(6, 37)
        Label8.Name = "Label8"
        Label8.Size = New Size(63, 20)
        Label8.TabIndex = 0
        Label8.Text = "Product:"
        ' 
        ' btnClear
        ' 
        btnClear.Location = New Point(12, 559)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(189, 60)
        btnClear.TabIndex = 5
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(615, 579)
        Label7.Name = "Label7"
        Label7.Size = New Size(85, 20)
        Label7.TabIndex = 3
        Label7.Text = "Total Value:"
        ' 
        ' txtTotal
        ' 
        txtTotal.Location = New Point(706, 572)
        txtTotal.Name = "txtTotal"
        txtTotal.Size = New Size(151, 27)
        txtTotal.TabIndex = 6
        ' 
        ' btnProcessData
        ' 
        btnProcessData.Location = New Point(233, 559)
        btnProcessData.Name = "btnProcessData"
        btnProcessData.Size = New Size(165, 60)
        btnProcessData.TabIndex = 7
        btnProcessData.Text = "Process Data"
        btnProcessData.UseVisualStyleBackColor = True
        ' 
        ' lstDisplay
        ' 
        lstDisplay.FormattingEnabled = True
        lstDisplay.Location = New Point(12, 69)
        lstDisplay.Name = "lstDisplay"
        lstDisplay.Size = New Size(343, 284)
        lstDisplay.TabIndex = 3
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = My.Resources.Resources.ChatGPT_Image_Apr_19__2026__03_02_32_AM
        PictureBox1.Location = New Point(507, 111)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(396, 228)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 4
        PictureBox1.TabStop = False
        ' 
        ' btnExit
        ' 
        btnExit.Location = New Point(420, 559)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(157, 60)
        btnExit.TabIndex = 5
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.DodgerBlue
        ClientSize = New Size(929, 628)
        Controls.Add(btnClear)
        Controls.Add(btnExit)
        Controls.Add(btnProcessData)
        Controls.Add(txtTotal)
        Controls.Add(PictureBox1)
        Controls.Add(Label7)
        Controls.Add(lstDisplay)
        Controls.Add(GroupBox3)
        Controls.Add(GroupBox2)
        Controls.Add(GroupBox)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "Form1"
        GroupBox.ResumeLayout(False)
        GroupBox.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        GroupBox3.ResumeLayout(False)
        GroupBox3.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents GroupBox As GroupBox
    Friend WithEvents Age As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents Label5 As Label
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents cmbTrainingProgram As ComboBox
    Friend WithEvents btnClear As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents txtFullName As TextBox
    Friend WithEvents txtClientID As TextBox
    Friend WithEvents btnProcessData As Button
    Friend WithEvents txtPrice As TextBox
    Friend WithEvents txtQty As TextBox
    Friend WithEvents txtDuration As TextBox
    Friend WithEvents txtTotal As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents lstDisplay As ListBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents cmbProduct As ComboBox
    Friend WithEvents cmbSkillsLevel As ComboBox
    Friend WithEvents Label12 As Label
    Friend WithEvents btnExit As Button
    Friend WithEvents radMale As RadioButton
    Friend WithEvents radFemale As RadioButton

End Class
