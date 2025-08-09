

Imports MySql.Data.MySqlClient
Imports System.Data
Imports System.Windows.Forms

Public Class TratamientoDAO


    Public Function AgregarTratamiento(ByVal tratamiento As Tratamiento) As Integer
        Using conexionBD As MySqlConnection = ClaseConexion.ObtenerConexion()
            Try
                conexionBD.Open()

                Dim consultaSQL As String = "INSERT INTO tratamientos (descripcion, numero_tratamiento) " &
                                             "VALUES (@descripcion, @numero_tratamiento); " &
                                             "SELECT LAST_INSERT_ID();"

                Using comandoBD As New MySqlCommand(consultaSQL, conexionBD)
                    comandoBD.Parameters.AddWithValue("@descripcion", tratamiento.Descripcion)
                    comandoBD.Parameters.AddWithValue("@numero_tratamiento", tratamiento.NumeroTratamiento)

                    Dim lastId As Long = CType(comandoBD.ExecuteScalar(), Long)
                    Return CInt(lastId)
                End Using
            Catch ex As MySqlException
                MessageBox.Show("Error de base de datos al agregar tratamiento: " & ex.Message, "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return -1
            Catch ex As Exception
                MessageBox.Show("Ocurrió un error inesperado al agregar tratamiento: " & ex.Message, "Error General", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return -1
            End Try
        End Using
    End Function


    Public Function ActualizarTratamiento(ByVal tratamiento As Tratamiento) As Boolean
        Using conexionBD As MySqlConnection = ClaseConexion.ObtenerConexion()
            Try
                conexionBD.Open()

                Dim consultaSQL As String = "UPDATE tratamientos SET descripcion = @descripcion, numero_tratamiento = @numero_tratamiento " &
                                             "WHERE id = @id"

                Using comandoBD As New MySqlCommand(consultaSQL, conexionBD)
                    comandoBD.Parameters.AddWithValue("@descripcion", tratamiento.Descripcion)
                    comandoBD.Parameters.AddWithValue("@numero_tratamiento", tratamiento.NumeroTratamiento)
                    comandoBD.Parameters.AddWithValue("@id", tratamiento.Id)

                    Return comandoBD.ExecuteNonQuery() > 0
                End Using
            Catch ex As MySqlException
                MessageBox.Show("Error de base de datos al actualizar tratamiento: " & ex.Message, "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            Catch ex As Exception
                MessageBox.Show("Ocurrió un error inesperado al actualizar tratamiento: " & ex.Message, "Error General", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            End Try
        End Using
    End Function


    Public Function ObtenerTratamientoPorId(ByVal idDelTratamiento As Integer) As Tratamiento
        Dim tratamientoEncontrado As Tratamiento = Nothing
        Using conexionBD As MySqlConnection = ClaseConexion.ObtenerConexion()
            Try
                conexionBD.Open()

                Dim consultaSQL As String = "SELECT id, descripcion, numero_tratamiento FROM tratamientos WHERE id = @id"

                Using comandoBD As New MySqlCommand(consultaSQL, conexionBD)
                    comandoBD.Parameters.AddWithValue("@id", idDelTratamiento)
                    Using lectorBD As MySqlDataReader = comandoBD.ExecuteReader()
                        If lectorBD.Read() Then
                            tratamientoEncontrado = New Tratamiento() With {
                                .Id = CInt(lectorBD("id")),
                                .Descripcion = lectorBD("descripcion").ToString(),
                                .NumeroTratamiento = CInt(lectorBD("numero_tratamiento"))
                            }
                        End If
                    End Using
                End Using
                Return tratamientoEncontrado
            Catch ex As MySqlException
                MessageBox.Show("Error de base de datos al obtener tratamiento por ID: " & ex.Message, "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            Catch ex As Exception
                MessageBox.Show("Ocurrió un error inesperado al obtener tratamiento por ID: " & ex.Message, "Error General", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            End Try
        End Using
    End Function


    Public Function ObtenerTodosLosTratamientos() As DataTable
        Dim tablaDatos As New DataTable()
        Using conexionBD As MySqlConnection = ClaseConexion.ObtenerConexion()
            Try
                conexionBD.Open()
                Dim consultaSQL As String = "SELECT id, descripcion, numero_tratamiento FROM tratamientos"
                Using adaptadorBD As New MySqlDataAdapter(consultaSQL, conexionBD)
                    adaptadorBD.Fill(tablaDatos)
                End Using
                Return tablaDatos
            Catch ex As MySqlException
                MessageBox.Show("Error de base de datos al obtener todos los tratamientos: " & ex.Message, "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            Catch ex As Exception
                MessageBox.Show("Ocurrió un error inesperado al obtener todos los tratamientos: " & ex.Message, "Error General", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            End Try
        End Using
    End Function


    Public Function EliminarTratamiento(ByVal idDelTratamiento As Integer) As Boolean
        Using conexionBD As MySqlConnection = ClaseConexion.ObtenerConexion()
            Try
                conexionBD.Open()

                Dim consultaSQL As String = "DELETE FROM tratamientos WHERE id = @id"
                Using comandoBD As New MySqlCommand(consultaSQL, conexionBD)
                    comandoBD.Parameters.AddWithValue("@id", idDelTratamiento)
                    Return comandoBD.ExecuteNonQuery() > 0
                End Using
            Catch ex As MySqlException
                MessageBox.Show("Error de base de datos al eliminar tratamiento: " & ex.Message, "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            Catch ex As Exception
                MessageBox.Show("Ocurrió un error inesperado al eliminar tratamiento: " & ex.Message, "Error General", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            End Try
        End Using
    End Function


    Public Function ObtenerTodasLasConsultas() As DataTable
        Dim tablaDatos As New DataTable()
        Using conexionBD As MySqlConnection = ClaseConexion.ObtenerConexion()
            Try
                conexionBD.Open()

                Dim consultaSQL As String = "SELECT id, CONCAT('Consulta #', id, ' - Paciente ID: ', paciente_id) AS id_consulta_mostrado FROM consultas"

                Using adaptadorBD As New MySqlDataAdapter(consultaSQL, conexionBD)
                    adaptadorBD.Fill(tablaDatos)
                End Using
                Return tablaDatos
            Catch ex As MySqlException
                MessageBox.Show("Error de base de datos al obtener las consultas: " & ex.Message, "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            Catch ex As Exception
                MessageBox.Show("Ocurrió un error inesperado al obtener las consultas: " & ex.Message, "Error General", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            End Try
        End Using
    End Function

End Class
