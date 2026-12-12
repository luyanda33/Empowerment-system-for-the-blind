Public Class Trainee
    Private TraineeID As Integer
    Private Duration As Integer
    Private skillLevel As String

    Public Sub New(traineeID As Integer, duration As Integer, skillLevel As String)
        Me.TraineeID = traineeID
        Me.Duration = duration
        Me.skillLevel = skillLevel
    End Sub

    Public Property TraineeIDProp As Integer
        Get
            Return TraineeID
        End Get
        Set(value As Integer)
            TraineeID = value
        End Set
    End Property

    Public Property DurationProp As Integer
        Get
            Return Duration
        End Get
        Set(value As Integer)
            Duration = value
        End Set
    End Property

    Public Property SkillLevelProp As String
        Get
            Return skillLevel
        End Get
        Set(value As String)
            skillLevel = value
        End Set
    End Property

    '  Methods
    Public Function EnrollInProgram(programName As String) As String
        Return TraineeID & " enrolled in " & programName
    End Function
    Public Function UpdateSkillLevel(newSkillLevel As String) As String
        skillLevel = newSkillLevel
        Return "Trainee " & TraineeID & " skill level updated to " & newSkillLevel
    End Function
    Public Function CompleteTraining() As String
        Return "Trainee " & TraineeID & " has completed the training."
    End Function
    Public Function RequestFeedback() As String
        Return "Trainee " & TraineeID & " has requested feedback on their performance."
    End Function

End Class
