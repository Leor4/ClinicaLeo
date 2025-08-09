
Public Class Persona


    Public Property Id As Integer
    Public Property Identificacion As String
    Public Property NombreCompleto As String
    Public Property Apellidos As String
    Public Property Direccion As String
    Public Property Telefono As String
    Public Property Correo As String
    Public Property Edad As Integer
    Public Property Sexo As String
    Public Property FechaNacimiento As Date
    Public Property TipoSangre As String
    Public Property ContactoEmergencia As String
    ' Propiedad nueva para almacenar el tipo de usuario ("Administrador", "Doctor", "Paciente")
    Public Property TipoUsuario As String

    ' Constructor 
    Public Sub New()

        Me.Identificacion = String.Empty
        Me.NombreCompleto = String.Empty
        Me.Apellidos = String.Empty
        Me.Direccion = String.Empty
        Me.Telefono = String.Empty
        Me.Correo = String.Empty
        Me.Edad = 0
        Me.Sexo = String.Empty
        Me.FechaNacimiento = Date.Today
        Me.TipoSangre = String.Empty
        Me.ContactoEmergencia = String.Empty
        Me.TipoUsuario = String.Empty
    End Sub


    Public Sub New(id As Integer, identificacion As String, nombreCompleto As String, apellidos As String,
                     direccion As String, telefono As String, correo As String, edad As Integer, sexo As String,
                     fechaNacimiento As Date, tipoSangre As String, contactoEmergencia As String,
                     tipoUsuario As String)
        Me.Id = id
        Me.Identificacion = identificacion
        Me.NombreCompleto = nombreCompleto
        Me.Apellidos = apellidos
        Me.Direccion = direccion
        Me.Telefono = telefono
        Me.Correo = correo
        Me.Edad = edad
        Me.Sexo = sexo
        Me.FechaNacimiento = fechaNacimiento
        Me.TipoSangre = tipoSangre
        Me.ContactoEmergencia = contactoEmergencia
        Me.TipoUsuario = tipoUsuario
    End Sub



End Class