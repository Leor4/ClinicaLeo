
Public Class Especialidad


    Public Property Id As Integer
    Public Property Descripcion As String

    ' Constructor 
    Public Sub New()
        Me.Descripcion = String.Empty
    End Sub

    ' Constructor 
    Public Sub New(id As Integer, descripcion As String)
        Me.Id = id
        Me.Descripcion = descripcion
    End Sub

End Class