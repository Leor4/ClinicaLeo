

Imports System.Data
Imports MySql.Data.MySqlClient
Imports System.Windows.Forms

Public Class EspecialidadDAO

    '  Método para obtener todas las especialidades 
    Public Function ObtenerTodasLasEspecialidades() As DataTable
        Dim dtEspecialidades As New DataTable()
        Dim query As String = "SELECT id, descripcion FROM especialidades ORDER BY descripcion"

        Using conexion As MySqlConnection = ClaseConexion.ObtenerConexion()
            Using cmd As New MySqlCommand(query, conexion)
                Try
                    conexion.Open()
                    Using adapter As New MySqlDataAdapter(cmd)
                        adapter.Fill(dtEspecialidades)
                    End Using
                Catch ex As MySqlException
                    MessageBox.Show("Error de base de datos al obtener especialidades: " & ex.Message, "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Catch ex As Exception
                    MessageBox.Show("Error al obtener especialidades: " & ex.Message, "Error General", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Using

        Return dtEspecialidades
    End Function

    ' Método para obtener una especialidad por su ID 
    Public Function ObtenerEspecialidadPorId(id As Integer) As Especialidad
        Dim especialidad As Especialidad = Nothing
        Dim query As String = "SELECT id, descripcion FROM especialidades WHERE id = @id"

        Using conexion As MySqlConnection = ClaseConexion.ObtenerConexion()
            Using cmd As New MySqlCommand(query, conexion)
                cmd.Parameters.AddWithValue("@id", id)

                Try
                    conexion.Open()
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            especialidad = New Especialidad()
                            especialidad.Id = reader.GetInt32("id")
                            especialidad.Descripcion = reader.GetString("descripcion")
                        End If
                    End Using
                Catch ex As MySqlException
                    MessageBox.Show("Error de base de datos al obtener especialidad por ID: " & ex.Message, "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Catch ex As Exception
                    MessageBox.Show("Error al obtener especialidad por ID: " & ex.Message, "Error General", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Using

        Return especialidad
    End Function

    ' Método para agregar una nueva especialidad
    Public Function AgregarEspecialidad(especialidad As Especialidad) As Boolean
        Dim resultado As Boolean = False
        Dim query As String = "INSERT INTO especialidades (descripcion) VALUES (@descripcion)"

        Using conexion As MySqlConnection = ClaseConexion.ObtenerConexion()
            Using cmd As New MySqlCommand(query, conexion)
                cmd.Parameters.AddWithValue("@descripcion", especialidad.Descripcion)

                Try
                    conexion.Open()
                    Dim filasAfectadas As Integer = cmd.ExecuteNonQuery()
                    resultado = (filasAfectadas > 0)
                Catch ex As MySqlException
                    MessageBox.Show("Error de base de datos al agregar especialidad: " & ex.Message, "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Catch ex As Exception
                    MessageBox.Show("Error al agregar especialidad: " & ex.Message, "Error General", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Using

        Return resultado
    End Function

    ' Método para actualizar una especialidad existente 
    Public Function ActualizarEspecialidad(especialidad As Especialidad) As Boolean
        Dim resultado As Boolean = False
        Dim query As String = "UPDATE especialidades SET descripcion = @descripcion WHERE id = @id"

        Using conexion As MySqlConnection = ClaseConexion.ObtenerConexion()
            Using cmd As New MySqlCommand(query, conexion)
                cmd.Parameters.AddWithValue("@descripcion", especialidad.Descripcion)
                cmd.Parameters.AddWithValue("@id", especialidad.Id)

                Try
                    conexion.Open()
                    Dim filasAfectadas As Integer = cmd.ExecuteNonQuery()
                    resultado = (filasAfectadas > 0)
                Catch ex As MySqlException
                    MessageBox.Show("Error de base de datos al actualizar especialidad: " & ex.Message, "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Catch ex As Exception
                    MessageBox.Show("Error al actualizar especialidad: " & ex.Message, "Error General", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Using

        Return resultado
    End Function

    'Método para eliminar una especialidad
    Public Function EliminarEspecialidad(id As Integer) As Boolean
        Dim resultado As Boolean = False
        Dim query As String = "DELETE FROM especialidades WHERE id = @id"

        Using conexion As MySqlConnection = ClaseConexion.ObtenerConexion()
            Using cmd As New MySqlCommand(query, conexion)
                cmd.Parameters.AddWithValue("@id", id)

                Try
                    conexion.Open()
                    Dim filasAfectadas As Integer = cmd.ExecuteNonQuery()
                    resultado = (filasAfectadas > 0)
                Catch ex As MySqlException
                    MessageBox.Show("Error de base de datos al eliminar especialidad: " & ex.Message, "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Catch ex As Exception
                    MessageBox.Show("Error al eliminar especialidad: " & ex.Message, "Error General", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Using

        Return resultado
    End Function

End Class