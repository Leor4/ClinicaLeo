
Imports MySql.Data.MySqlClient

Public Class ClaseConexion


    Private Const Servidor As String = "localhost"
    Private Const BaseDeDatos As String = "clinicareal_db"
    Private Const UsuarioDb As String = "root"
    Private Const PasswordDb As String = ""

    Public Shared Function ObtenerConexion() As MySqlConnection

        Dim cadenaDeConexion As String = $"Server={Servidor};Database={BaseDeDatos};Uid={UsuarioDb};Pwd={PasswordDb};"
        Dim conexion As New MySqlConnection(cadenaDeConexion)
        Return conexion
    End Function

End Class