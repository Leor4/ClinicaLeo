

Public Class Tratamiento


    Public Property Id As Integer
    Public Property Descripcion As String
    Public Property NumeroTratamiento As Integer

    Public Sub New()

        Me.Descripcion = String.Empty
        Me.NumeroTratamiento = 0
    End Sub


    Public Sub New(id As Integer, descripcion As String, numeroTratamiento As Integer)
        Me.Id = id
        Me.Descripcion = descripcion
        Me.NumeroTratamiento = numeroTratamiento
    End Sub

End Class
