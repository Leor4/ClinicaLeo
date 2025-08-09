
Imports MySql.Data.MySqlClient
Imports System.Data
Imports System.Windows.Forms

Public Class DoctorDAO

    Public Function AgregarDoctor(ByVal doctor As Doctor) As Integer
        Using conexionBD As MySqlConnection = ClaseConexion.ObtenerConexion()
            Try
                conexionBD.Open()

                Dim consultaSQL As String = "INSERT INTO doctores (identificacion, nombre_completo, apellidos, direccion, telefono, " &
                                             "correo, edad, sexo, fecha_nacimiento, especialidad_id) " & ' Se eliminó usuarios_id
                                             "VALUES (@identificacion, @nombre_completo, @apellidos, @direccion, @telefono, " &
                                             "@correo, @edad, @sexo, @fechaNacimiento, @especialidad_id); " & ' Se eliminó @usuarios_id
                                             "SELECT LAST_INSERT_ID();"

                Using comandoBD As New MySqlCommand(consultaSQL, conexionBD)
                    comandoBD.Parameters.AddWithValue("@identificacion", doctor.identificacion)
                    comandoBD.Parameters.AddWithValue("@nombre_completo", doctor.nombre_completo)
                    comandoBD.Parameters.AddWithValue("@apellidos", doctor.apellidos)
                    comandoBD.Parameters.AddWithValue("@direccion", doctor.direccion)
                    comandoBD.Parameters.AddWithValue("@telefono", doctor.telefono)
                    comandoBD.Parameters.AddWithValue("@correo", doctor.correo)
                    comandoBD.Parameters.AddWithValue("@edad", doctor.edad)
                    comandoBD.Parameters.AddWithValue("@sexo", doctor.sexo)
                    comandoBD.Parameters.AddWithValue("@fechaNacimiento", doctor.FechaNacimiento)

                    If doctor.especialidad_id.HasValue Then
                        comandoBD.Parameters.AddWithValue("@especialidad_id", doctor.especialidad_id.Value)
                    Else
                        comandoBD.Parameters.AddWithValue("@especialidad_id", DBNull.Value)
                    End If



                    Dim lastId As Long = comandoBD.ExecuteScalar()
                    Return CInt(lastId)
                End Using
            Catch ex As MySqlException
                MessageBox.Show("Error de base de datos al agregar doctor: " & ex.Message, "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return -1
            Catch ex As Exception
                MessageBox.Show("Ocurrió un error inesperado al agregar doctor: " & ex.Message, "Error General", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return -1
            End Try
        End Using
    End Function

    Public Function ActualizarDoctor(ByVal doctor As Doctor) As Boolean
        Using conexionBD As MySqlConnection = ClaseConexion.ObtenerConexion()
            Try
                conexionBD.Open()

                Dim consultaSQL As String = "UPDATE doctores SET identificacion = @identificacion, nombre_completo = @nombre_completo, " &
                                             "apellidos = @apellidos, direccion = @direccion, telefono = @telefono, " &
                                             "correo = @correo, edad = @edad, sexo = @sexo, fecha_nacimiento = @fechaNacimiento, " &
                                             "especialidad_id = @especialidad_id " &
                                             "WHERE id = @id"

                Using comandoBD As New MySqlCommand(consultaSQL, conexionBD)
                    comandoBD.Parameters.AddWithValue("@identificacion", doctor.identificacion)
                    comandoBD.Parameters.AddWithValue("@nombre_completo", doctor.nombre_completo)
                    comandoBD.Parameters.AddWithValue("@apellidos", doctor.apellidos)
                    comandoBD.Parameters.AddWithValue("@direccion", doctor.direccion)
                    comandoBD.Parameters.AddWithValue("@telefono", doctor.telefono)
                    comandoBD.Parameters.AddWithValue("@correo", doctor.correo)
                    comandoBD.Parameters.AddWithValue("@edad", doctor.edad)
                    comandoBD.Parameters.AddWithValue("@sexo", doctor.sexo)
                    comandoBD.Parameters.AddWithValue("@fechaNacimiento", doctor.FechaNacimiento)

                    If doctor.especialidad_id.HasValue Then
                        comandoBD.Parameters.AddWithValue("@especialidad_id", doctor.especialidad_id.Value)
                    Else
                        comandoBD.Parameters.AddWithValue("@especialidad_id", DBNull.Value)
                    End If



                    comandoBD.Parameters.AddWithValue("@id", doctor.Id)

                    Return comandoBD.ExecuteNonQuery() > 0
                End Using
            Catch ex As MySqlException
                MessageBox.Show("Error de base de datos al actualizar doctor: " & ex.Message, "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            Catch ex As Exception
                MessageBox.Show("Ocurrió un error inesperado al actualizar doctor: " & ex.Message, "Error General", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            End Try
        End Using
    End Function

    Public Function ObtenerDoctorPorId(ByVal idDelDoctor As Integer) As Doctor
        Dim doctorEncontrado As Doctor = Nothing
        Using conexionBD As MySqlConnection = ClaseConexion.ObtenerConexion()
            Try
                conexionBD.Open()

                Dim consultaSQL As String = "SELECT d.id, d.identificacion, d.nombre_completo, d.apellidos, d.direccion, d.telefono, " &
                                             "d.correo, d.edad, d.sexo, d.fecha_nacimiento, d.especialidad_id, " &
                                             "e.descripcion as especialidad_descripcion " &
                                             "FROM doctores d " &
                                             "LEFT JOIN especialidades e ON d.especialidad_id = e.id " &
                                             "WHERE d.id = @id"

                Using comandoBD As New MySqlCommand(consultaSQL, conexionBD)
                    comandoBD.Parameters.AddWithValue("@id", idDelDoctor)
                    Using lectorBD As MySqlDataReader = comandoBD.ExecuteReader()
                        If lectorBD.Read() Then
                            doctorEncontrado = New Doctor()
                            doctorEncontrado.Id = CInt(lectorBD("id"))
                            doctorEncontrado.identificacion = lectorBD("identificacion").ToString()
                            doctorEncontrado.nombre_completo = lectorBD("nombre_completo").ToString()
                            doctorEncontrado.apellidos = lectorBD("apellidos").ToString()
                            doctorEncontrado.direccion = lectorBD("direccion").ToString()
                            doctorEncontrado.telefono = lectorBD("telefono").ToString()
                            doctorEncontrado.correo = lectorBD("correo").ToString()
                            doctorEncontrado.edad = CInt(lectorBD("edad"))
                            doctorEncontrado.sexo = lectorBD("sexo").ToString()

                            If Not Convert.IsDBNull(lectorBD("fecha_nacimiento")) Then
                                doctorEncontrado.FechaNacimiento = CDate(lectorBD("fecha_nacimiento"))
                            Else
                                doctorEncontrado.FechaNacimiento = Date.MinValue
                            End If

                            If Not Convert.IsDBNull(lectorBD("especialidad_id")) Then
                                doctorEncontrado.especialidad_id = CInt(lectorBD("especialidad_id"))
                            Else
                                doctorEncontrado.especialidad_id = Nothing
                            End If



                        End If
                    End Using
                End Using
                Return doctorEncontrado
            Catch ex As MySqlException
                MessageBox.Show("Error de base de datos al obtener doctor por ID: " & ex.Message, "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            Catch ex As Exception
                MessageBox.Show("Ocurrió un error inesperado al obtener doctor por ID: " & ex.Message, "Error General", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            End Try
        End Using
    End Function

    Public Function ObtenerTodosLosDoctores() As DataTable
        Dim tablaDatos As New DataTable()
        Using conexionBD As MySqlConnection = ClaseConexion.ObtenerConexion()
            Try
                conexionBD.Open()

                Dim consultaSQL As String = "SELECT d.id, d.identificacion, d.nombre_completo, d.apellidos, d.direccion, " &
                                             "d.telefono, d.correo, d.edad, d.sexo, d.fecha_nacimiento, " &
                                             "e.descripcion AS especialidad_descripcion " &
                                             "FROM doctores d " &
                                             "LEFT JOIN especialidades e ON d.especialidad_id = e.id"

                Using adaptadorBD As New MySqlDataAdapter(consultaSQL, conexionBD)
                    adaptadorBD.Fill(tablaDatos)
                End Using
                Return tablaDatos
            Catch ex As MySqlException
                MessageBox.Show("Error de base de datos al obtener todos los doctores: " & ex.Message, "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            Catch ex As Exception
                MessageBox.Show("Ocurrió un error inesperado al obtener todos los doctores: " & ex.Message, "Error General", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            End Try
        End Using
    End Function

    Public Function EliminarDoctor(ByVal idDelDoctor As Integer) As Boolean
        Using conexionBD As MySqlConnection = ClaseConexion.ObtenerConexion()
            Try
                conexionBD.Open()

                Dim consultaSQL As String = "DELETE FROM doctores WHERE id = @id"
                Using comandoBD As New MySqlCommand(consultaSQL, conexionBD)
                    comandoBD.Parameters.AddWithValue("@id", idDelDoctor)
                    Return comandoBD.ExecuteNonQuery() > 0
                End Using
            Catch ex As MySqlException
                MessageBox.Show("Error de base de datos al eliminar doctor: " & ex.Message, "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            Catch ex As Exception
                MessageBox.Show("Ocurrió un error inesperado al eliminar doctor: " & ex.Message, "Error General", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            End Try
        End Using
    End Function

End Class