
Imports MySql.Data.MySqlClient
Imports System.Data
Imports System.Windows.Forms

Public Class PersonaDAO

    Public Function AgregarPersona(ByVal persona As Persona) As Integer
        Using conexionBD As MySqlConnection = ClaseConexion.ObtenerConexion()
            Try
                conexionBD.Open()

                Dim consultaSQL As String = "INSERT INTO personas (identificacion, nombre_completo, apellidos, direccion, telefono, " &
                                             "correo, edad, sexo, fecha_nacimiento, tipo_sangre, contacto_emergencia, tipo_usuario) " &
                                             "VALUES (@identificacion, @nombreCompleto, @apellidos, @direccion, @telefono, " &
                                             "@correo, @edad, @sexo, @fechaNacimiento, @tipoSangre, @contactoEmergencia, @tipoUsuario); " &
                                             "SELECT LAST_INSERT_ID();"

                Using comandoBD As New MySqlCommand(consultaSQL, conexionBD)
                    comandoBD.Parameters.AddWithValue("@identificacion", persona.Identificacion)
                    comandoBD.Parameters.AddWithValue("@nombreCompleto", persona.NombreCompleto)
                    comandoBD.Parameters.AddWithValue("@apellidos", persona.Apellidos)
                    comandoBD.Parameters.AddWithValue("@direccion", persona.Direccion)
                    comandoBD.Parameters.AddWithValue("@telefono", persona.Telefono)
                    comandoBD.Parameters.AddWithValue("@correo", persona.Correo)
                    comandoBD.Parameters.AddWithValue("@edad", persona.Edad)
                    comandoBD.Parameters.AddWithValue("@sexo", persona.Sexo)
                    comandoBD.Parameters.AddWithValue("@fechaNacimiento", persona.FechaNacimiento)
                    comandoBD.Parameters.AddWithValue("@tipoSangre", persona.TipoSangre)
                    comandoBD.Parameters.AddWithValue("@contactoEmergencia", persona.ContactoEmergencia)
                    comandoBD.Parameters.AddWithValue("@tipoUsuario", persona.TipoUsuario)

                    Dim lastId As Long = comandoBD.ExecuteScalar()
                    Return CInt(lastId)
                End Using
            Catch ex As MySqlException
                MessageBox.Show("Error de base de datos al agregar persona: " & ex.Message, "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return -1
            Catch ex As Exception
                MessageBox.Show("Ocurrió un error inesperado al agregar persona: " & ex.Message, "Error General", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return -1
            End Try
        End Using
    End Function

    Public Function ActualizarPersona(ByVal persona As Persona) As Boolean
        Using conexionBD As MySqlConnection = ClaseConexion.ObtenerConexion()
            Try
                conexionBD.Open()

                Dim consultaSQL As String = "UPDATE personas SET identificacion = @identificacion, nombre_completo = @nombreCompleto, " &
                                             "apellidos = @apellidos, direccion = @direccion, telefono = @telefono, " &
                                             "correo = @correo, edad = @edad, sexo = @sexo, fecha_nacimiento = @fechaNacimiento, " &
                                             "tipo_sangre = @tipoSangre, contacto_emergencia = @contactoEmergencia, tipo_usuario = @tipoUsuario " & ' <-- Cambio aquí
                                             "WHERE id = @id"

                Using comandoBD As New MySqlCommand(consultaSQL, conexionBD)
                    comandoBD.Parameters.AddWithValue("@identificacion", persona.Identificacion)
                    comandoBD.Parameters.AddWithValue("@nombreCompleto", persona.NombreCompleto)
                    comandoBD.Parameters.AddWithValue("@apellidos", persona.Apellidos)
                    comandoBD.Parameters.AddWithValue("@direccion", persona.Direccion)
                    comandoBD.Parameters.AddWithValue("@telefono", persona.Telefono)
                    comandoBD.Parameters.AddWithValue("@correo", persona.Correo)
                    comandoBD.Parameters.AddWithValue("@edad", persona.Edad)
                    comandoBD.Parameters.AddWithValue("@sexo", persona.Sexo)
                    comandoBD.Parameters.AddWithValue("@fechaNacimiento", persona.FechaNacimiento)
                    comandoBD.Parameters.AddWithValue("@tipoSangre", persona.TipoSangre)
                    comandoBD.Parameters.AddWithValue("@contactoEmergencia", persona.ContactoEmergencia)
                    comandoBD.Parameters.AddWithValue("@tipoUsuario", persona.TipoUsuario)
                    comandoBD.Parameters.AddWithValue("@id", persona.Id)

                    Return comandoBD.ExecuteNonQuery() > 0
                End Using
            Catch ex As MySqlException
                MessageBox.Show("Error de base de datos al actualizar persona: " & ex.Message, "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            Catch ex As Exception
                MessageBox.Show("Ocurrió un error inesperado al actualizar persona: " & ex.Message, "Error General", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            End Try
        End Using
    End Function

    Public Function ObtenerPersonaPorId(ByVal idDeLaPersona As Integer) As Persona
        Dim personaEncontrada As Persona = Nothing
        Using conexionBD As MySqlConnection = ClaseConexion.ObtenerConexion()
            Try
                conexionBD.Open()

                Dim consultaSQL As String = "SELECT id, identificacion, nombre_completo, apellidos, direccion, telefono, " &
                                             "correo, edad, sexo, fecha_nacimiento, tipo_sangre, contacto_emergencia, tipo_usuario " & ' <-- Cambio aquí
                                             "FROM personas WHERE id = @id"

                Using comandoBD As New MySqlCommand(consultaSQL, conexionBD)
                    comandoBD.Parameters.AddWithValue("@id", idDeLaPersona)
                    Using lectorBD As MySqlDataReader = comandoBD.ExecuteReader()
                        If lectorBD.Read() Then
                            personaEncontrada = New Persona()
                            personaEncontrada.Id = CInt(lectorBD("id"))
                            personaEncontrada.Identificacion = lectorBD("identificacion").ToString()
                            personaEncontrada.NombreCompleto = lectorBD("nombre_completo").ToString()
                            personaEncontrada.Apellidos = lectorBD("apellidos").ToString()
                            personaEncontrada.Direccion = lectorBD("direccion").ToString()
                            personaEncontrada.Telefono = lectorBD("telefono").ToString()
                            personaEncontrada.Correo = lectorBD("correo").ToString()
                            personaEncontrada.Edad = CInt(lectorBD("edad"))
                            personaEncontrada.Sexo = lectorBD("sexo").ToString()

                            If Not Convert.IsDBNull(lectorBD("fecha_nacimiento")) Then
                                personaEncontrada.FechaNacimiento = CDate(lectorBD("fecha_nacimiento"))
                            Else
                                personaEncontrada.FechaNacimiento = Date.MinValue
                            End If

                            personaEncontrada.TipoSangre = lectorBD("tipo_sangre").ToString()
                            personaEncontrada.ContactoEmergencia = lectorBD("contacto_emergencia").ToString()

                            ' <-- Cambio aquí: Lee el campo "tipo_usuario"
                            If Not Convert.IsDBNull(lectorBD("tipo_usuario")) Then
                                personaEncontrada.TipoUsuario = lectorBD("tipo_usuario").ToString()
                            Else
                                personaEncontrada.TipoUsuario = String.Empty
                            End If

                        End If
                    End Using
                End Using
                Return personaEncontrada
            Catch ex As MySqlException
                MessageBox.Show("Error de base de datos al obtener persona por ID: " & ex.Message, "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            Catch ex As Exception
                MessageBox.Show("Ocurrió un error inesperado al obtener persona por ID: " & ex.Message, "Error General", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            End Try
        End Using
    End Function

    Public Function ObtenerTodasLasPersonas() As DataTable
        Dim tablaDatos As New DataTable()
        Using conexionBD As MySqlConnection = ClaseConexion.ObtenerConexion()
            Try
                conexionBD.Open()

                Dim consultaSQL As String = "SELECT " &
                                             "id, identificacion, nombre_completo, apellidos, direccion, " &
                                             "telefono, correo, edad, sexo, fecha_nacimiento, " &
                                             "tipo_sangre, contacto_emergencia, tipo_usuario " & ' <-- Cambio aquí
                                             "FROM personas"

                Using adaptadorBD As New MySqlDataAdapter(consultaSQL, conexionBD)
                    adaptadorBD.Fill(tablaDatos)
                End Using
                Return tablaDatos
            Catch ex As MySqlException
                MessageBox.Show("Error de base de datos al obtener todas las personas: " & ex.Message, "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            Catch ex As Exception
                MessageBox.Show("Ocurrió un error inesperado al obtener todas las personas: " & ex.Message, "Error General", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            End Try
        End Using
    End Function

    Public Function EliminarPersona(ByVal idDeLaPersona As Integer) As Boolean
        Using conexionBD As MySqlConnection = ClaseConexion.ObtenerConexion()
            Try
                conexionBD.Open()

                Dim consultaSQL As String = "DELETE FROM personas WHERE id = @id"
                Using comandoBD As New MySqlCommand(consultaSQL, conexionBD)
                    comandoBD.Parameters.AddWithValue("@id", idDeLaPersona)
                    Return comandoBD.ExecuteNonQuery() > 0
                End Using
            Catch ex As MySqlException
                MessageBox.Show("Error de base de datos al eliminar persona: " & ex.Message, "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            Catch ex As Exception
                MessageBox.Show("Ocurrió un error inesperado al eliminar persona: " & ex.Message, "Error General", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            End Try
        End Using
    End Function

End Class