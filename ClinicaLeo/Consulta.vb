
Public Class Consulta


    Public Property Id As Integer
    Public Property Numero As String
    Public Property Prioridad As Integer ' 1: Alta, 2: Media, 3: Baja
    Public Property FechaConsulta As Date
    Public Property Presion As String
    Public Property Temperatura As Decimal
    Public Property Peso As Decimal
    Public Property Estatura As Decimal
    Public Property Observaciones As String
    Public Property IdPaciente As Integer
    Public Property IdDoctor As Integer
    Public Property IdTratamiento As Integer

    ' Constructor 
    Public Sub New()

        Me.Numero = String.Empty
        Me.Prioridad = 3 ' Por defecto, prioridad baja
        Me.FechaConsulta = Date.Today
        Me.Presion = String.Empty
        Me.Temperatura = 0D
        Me.Peso = 0D
        Me.Estatura = 0D
        Me.Observaciones = String.Empty
        Me.IdPaciente = 0
        Me.IdDoctor = 0
        Me.IdTratamiento = 0
    End Sub

    ' Constructor 
    Public Sub New(id As Integer, numero As String, prioridad As Integer, fechaConsulta As Date,
                   presion As String, temperatura As Decimal, peso As Decimal,
                   estatura As Decimal, observaciones As String, idPaciente As Integer,
                   idDoctor As Integer, idTratamiento As Integer)
        Me.Id = id
        Me.Numero = numero
        Me.Prioridad = prioridad
        Me.FechaConsulta = fechaConsulta
        Me.Presion = presion
        Me.Temperatura = temperatura
        Me.Peso = peso
        Me.Estatura = estatura
        Me.Observaciones = observaciones
        Me.IdPaciente = idPaciente
        Me.IdDoctor = idDoctor
        Me.IdTratamiento = idTratamiento
    End Sub



End Class