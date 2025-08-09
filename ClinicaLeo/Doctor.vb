
Public Class Doctor


    Public Property Id As Integer
    Public Property identificacion As String
    Public Property nombre_completo As String
    Public Property apellidos As String
    Public Property direccion As String
    Public Property telefono As String
    Public Property correo As String
    Public Property edad As Integer
    Public Property sexo As String
    Public Property FechaNacimiento As Date
    Public Property especialidad_id As Integer?
    Public Property usuarios_id As Integer?

    ' Constructor 
    Public Sub New()
        Me.identificacion = String.Empty
        Me.nombre_completo = String.Empty
        Me.apellidos = String.Empty
        Me.direccion = String.Empty
        Me.telefono = String.Empty
        Me.correo = String.Empty
        Me.edad = 0
        Me.sexo = String.Empty
        Me.FechaNacimiento = Date.Today
        Me.especialidad_id = Nothing
        Me.usuarios_id = Nothing
    End Sub

    ' Constructor 
    Public Sub New(id As Integer, identificacion As String, nombre_completo As String, apellidos As String,
                     direccion As String, telefono As String, correo As String, edad As Integer, sexo As String,
                   fechaNacimiento As Date, especialidad_id As Integer?, usuarios_id As Integer?)
        Me.Id = id
        Me.identificacion = identificacion
        Me.nombre_completo = nombre_completo
        Me.apellidos = apellidos
        Me.direccion = direccion
        Me.telefono = telefono
        Me.correo = correo
        Me.edad = edad
        Me.sexo = sexo
        Me.FechaNacimiento = fechaNacimiento
        Me.especialidad_id = especialidad_id
        Me.usuarios_id = usuarios_id
    End Sub

End Class