
Imports MySql.Data.MySqlClient
Imports System.Data
Imports System.Windows.Forms

Public Class UsuarioDAO


    Public Function AgregarUsuario(ByVal nombreUsuario As String, ByVal contrasenaPlana As String, ByVal correoUsuario As String, ByVal tipoUsuario As String) As Boolean
        Try

            Dim contrasenaHasheada As String = Seguridad.HashearContrasenaSHA256(contrasenaPlana)

            Using conexionBD As MySqlConnection = ClaseConexion.ObtenerConexion()
                conexionBD.Open()
                Dim consultaSQL As String = "INSERT INTO usuarios (nombre, password, correo, tipo_usuario) VALUES (@nombre, @password, @correo, @tipo_usuario)"

                Using comandoBD As New MySqlCommand(consultaSQL, conexionBD)
                    comandoBD.Parameters.AddWithValue("@nombre", nombreUsuario)
                    comandoBD.Parameters.AddWithValue("@password", contrasenaHasheada) ' Almacenar la contraseña hasheada
                    comandoBD.Parameters.AddWithValue("@correo", correoUsuario)
                    comandoBD.Parameters.AddWithValue("@tipo_usuario", tipoUsuario)
                    Return comandoBD.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As MySqlException
            MessageBox.Show("Error de base de datos al agregar usuario: " & ex.Message, "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        Catch ex As Exception
            MessageBox.Show("Ocurrió un error inesperado al agregar usuario: " & ex.Message, "Error General", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function


    Public Function ActualizarUsuario(ByVal idUsuario As Integer, ByVal nuevoNombreUsuario As String, ByVal nuevaContrasenaPlana As String, ByVal nuevoCorreoUsuario As String, ByVal nuevoTipoUsuario As String) As Boolean
        Try
            Using conexionBD As MySqlConnection = ClaseConexion.ObtenerConexion()
                conexionBD.Open()

                Dim consultaSQL As String = "UPDATE usuarios SET nombre = @nombre, correo = @correo, tipo_usuario = @tipo_usuario"
                Dim contrasenaHasheada As String = String.Empty

                If Not String.IsNullOrWhiteSpace(nuevaContrasenaPlana) Then
                    ' Si se proporcionó una nueva contraseña, la hasheamos y la incluimos en la consulta.
                    contrasenaHasheada = Seguridad.HashearContrasenaSHA256(nuevaContrasenaPlana)
                    consultaSQL &= ", password = @password"
                End If
                consultaSQL &= " WHERE id = @id"

                Using comandoBD As New MySqlCommand(consultaSQL, conexionBD)
                    comandoBD.Parameters.AddWithValue("@nombre", nuevoNombreUsuario)
                    comandoBD.Parameters.AddWithValue("@correo", nuevoCorreoUsuario)
                    comandoBD.Parameters.AddWithValue("@tipo_usuario", nuevoTipoUsuario)
                    If Not String.IsNullOrWhiteSpace(nuevaContrasenaPlana) Then
                        comandoBD.Parameters.AddWithValue("@password", contrasenaHasheada)
                    End If
                    comandoBD.Parameters.AddWithValue("@id", idUsuario)
                    Return comandoBD.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As MySqlException
            MessageBox.Show("Error de base de datos al actualizar usuario: " & ex.Message, "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        Catch ex As Exception
            MessageBox.Show("Ocurrió un error inesperado al actualizar usuario: " & ex.Message, "Error General", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function


    Public Function ObtenerUsuarioPorId(ByVal idUsuario As Integer) As DataRow
        Dim tablaDatos As New DataTable()
        Try
            Using conexionBD As MySqlConnection = ClaseConexion.ObtenerConexion()
                conexionBD.Open()

                Dim consultaSQL As String = "SELECT id, nombre, correo, tipo_usuario FROM usuarios WHERE id = @id"

                Using comandoBD As New MySqlCommand(consultaSQL, conexionBD)
                    comandoBD.Parameters.AddWithValue("@id", idUsuario)
                    Using adaptadorBD As New MySqlDataAdapter(comandoBD)
                        adaptadorBD.Fill(tablaDatos)
                    End Using
                End Using
            End Using

            If tablaDatos.Rows.Count > 0 Then
                Return tablaDatos.Rows(0)
            Else
                Return Nothing
            End If
        Catch ex As MySqlException
            MessageBox.Show("Error de base de datos al obtener usuario por ID: " & ex.Message, "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        Catch ex As Exception
            MessageBox.Show("Ocurrió un error inesperado al obtener usuario por ID: " & ex.Message, "Error General", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function


    Public Function ObtenerTodosLosUsuarios() As DataTable
        Dim tablaDatos As New DataTable()
        Try
            Using conexionBD As MySqlConnection = ClaseConexion.ObtenerConexion()
                conexionBD.Open()

                Dim consultaSQL As String = "SELECT id, nombre, correo, tipo_usuario FROM usuarios"

                Using adaptadorBD As New MySqlDataAdapter(consultaSQL, conexionBD)
                    adaptadorBD.Fill(tablaDatos)
                End Using
            End Using
            Return tablaDatos
        Catch ex As MySqlException
            MessageBox.Show("Error de base de datos al obtener todos los usuarios: " & ex.Message, "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        Catch ex As Exception
            MessageBox.Show("Ocurrió un error inesperado al obtener todos los usuarios: " & ex.Message, "Error General", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function


    Public Function EliminarUsuario(ByVal idUsuario As Integer) As Boolean
        Try
            Using conexionBD As MySqlConnection = ClaseConexion.ObtenerConexion()
                conexionBD.Open()
                Dim consultaSQL As String = "DELETE FROM usuarios WHERE id = @id"

                Using comandoBD As New MySqlCommand(consultaSQL, conexionBD)
                    comandoBD.Parameters.AddWithValue("@id", idUsuario)
                    Return comandoBD.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As MySqlException
            MessageBox.Show("Error de base de datos al eliminar usuario: " & ex.Message, "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        Catch ex As Exception
            MessageBox.Show("Ocurrió un error inesperado al eliminar usuario: " & ex.Message, "Error General", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function



    Public Function ValidarCredencialesYObtenerTipoUsuario(ByVal nombreDeUsuarioIngresado As String, ByVal contrasenaPlanaIngresada As String) As String
        Dim tipoDeUsuario As String = ""
        Try
            Using conexionBD As MySqlConnection = ClaseConexion.ObtenerConexion()
                conexionBD.Open()


                Dim contrasenaHasheadaParaComparar As String = Seguridad.HashearContrasenaSHA256(contrasenaPlanaIngresada)


                Dim consultaSQL As String = "SELECT tipo_usuario FROM usuarios WHERE nombre = @nombreUsuario AND password = @password"

                Using comandoBD As New MySqlCommand(consultaSQL, conexionBD)
                    comandoBD.Parameters.AddWithValue("@nombreUsuario", nombreDeUsuarioIngresado)
                    comandoBD.Parameters.AddWithValue("@password", contrasenaHasheadaParaComparar)

                    Using lectorBD As MySqlDataReader = comandoBD.ExecuteReader()
                        If lectorBD.Read() Then
                            tipoDeUsuario = lectorBD("tipo_usuario").ToString()
                        End If
                    End Using
                End Using
            End Using
            Return tipoDeUsuario
        Catch ex As MySqlException
            MessageBox.Show("Error de base de datos durante la autenticación: " & ex.Message, "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return ""
        Catch ex As Exception
            MessageBox.Show("Ocurrió un error inesperado durante la autenticación: " & ex.Message, "Error General", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return ""
        End Try
    End Function

End Class