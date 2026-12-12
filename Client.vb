Public Class Client
    Private ClientID As Integer
    Private FullName As String
    Private Gender As String


    Public Sub New(clientID As Integer, FullName As String, Gender As String)
        Me.ClientID = clientID
        Me.FullName = FullName
        Me.Gender = Gender
    End Sub

    Public Property ClientIDProp As Integer
        Get
            Return ClientID
        End Get
        Set(value As Integer)
            ClientID = value
        End Set
    End Property

    Public Property FullNameProp As String
        Get
            Return FullName
        End Get
        Set(value As String)
            FullName = value
        End Set
    End Property

    Public Property GenderProp As String
        Get
            Return Gender
        End Get
        Set(value As String)
            Gender = value
        End Set
    End Property

    '  Methods
    Public Function Register() As String
        Return "Client Registered: " & ClientID
    End Function

    Public Function UpdateDetails(newName As String, newAge As String) As String
        FullName = newName
        ' Age property is not defined, so this line is commented out
        ' Age = newAge
        Return "Client Updated: " & newAge
    End Function

    Public Function RequestTrainingProgram(programName As String) As String
        Return ClientID & " requested training for " & programName
    End Function
End Class

