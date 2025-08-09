
Imports MySql.Data.MySqlClient
Imports System.Collections.Generic
Imports System.Data
Imports System.Windows.Forms

Public Class ConsultaDAO


	' Inserta una nueva consulta en la base de datos.

	Public Function Insertar(ByVal consulta As Consulta) As Boolean
		Dim resultado As Boolean = False

		Dim sql As String = "INSERT INTO consultas (numero, prioridad, fecha, presion, temperatura, peso, estatura, observaciones, persona_id, doctor_id, tratamiento_id) VALUES (@numero, @prioridad, @fecha, @presion, @temperatura, @peso, @estatura, @observaciones, @idpaciente, @iddoctor, @idtratamiento)"


		Using conexion As MySqlConnection = ClaseConexion.ObtenerConexion()
			Using comando As New MySqlCommand(sql, conexion)
				comando.Parameters.AddWithValue("@numero", consulta.Numero)
				comando.Parameters.AddWithValue("@prioridad", consulta.Prioridad)
				comando.Parameters.AddWithValue("@fecha", consulta.FechaConsulta)
				comando.Parameters.AddWithValue("@presion", consulta.Presion)
				comando.Parameters.AddWithValue("@temperatura", consulta.Temperatura)
				comando.Parameters.AddWithValue("@peso", consulta.Peso)
				comando.Parameters.AddWithValue("@estatura", consulta.Estatura)
				comando.Parameters.AddWithValue("@observaciones", consulta.Observaciones)
				comando.Parameters.AddWithValue("@idpaciente", consulta.IdPaciente)
				comando.Parameters.AddWithValue("@iddoctor", consulta.IdDoctor)
				comando.Parameters.AddWithValue("@idtratamiento", consulta.IdTratamiento)
				Try
					conexion.Open()
					Dim filasAfectadas As Integer = comando.ExecuteNonQuery()
					If filasAfectadas > 0 Then
						resultado = True
					End If
				Catch ex As MySqlException
					MessageBox.Show("Error al insertar la consulta: " & ex.Message, "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error)
				Catch ex As Exception
					MessageBox.Show("Ocurrió un error inesperado al insertar la consulta: " & ex.Message, "Error General", MessageBoxButtons.OK, MessageBoxIcon.Error)
				End Try
			End Using
		End Using
		Return resultado
	End Function


	' Modifica una consulta existente en la base de datos.

	Public Function Modificar(ByVal consulta As Consulta) As Boolean
		Dim resultado As Boolean = False

		Dim sql As String = "UPDATE consultas SET numero=@numero, prioridad=@prioridad, fecha=@fecha, presion=@presion, temperatura=@temperatura, peso=@peso, estatura=@estatura, observaciones=@observaciones, persona_id=@idpaciente, doctor_id=@iddoctor, tratamiento_id=@idtratamiento WHERE id=@id"


		Using conexion As MySqlConnection = ClaseConexion.ObtenerConexion()
			Using comando As New MySqlCommand(sql, conexion)
				comando.Parameters.AddWithValue("@numero", consulta.Numero)
				comando.Parameters.AddWithValue("@prioridad", consulta.Prioridad)
				comando.Parameters.AddWithValue("@fecha", consulta.FechaConsulta)
				comando.Parameters.AddWithValue("@presion", consulta.Presion)
				comando.Parameters.AddWithValue("@temperatura", consulta.Temperatura)
				comando.Parameters.AddWithValue("@peso", consulta.Peso)
				comando.Parameters.AddWithValue("@estatura", consulta.Estatura)
				comando.Parameters.AddWithValue("@observaciones", consulta.Observaciones)
				comando.Parameters.AddWithValue("@idpaciente", consulta.IdPaciente)
				comando.Parameters.AddWithValue("@iddoctor", consulta.IdDoctor)
				comando.Parameters.AddWithValue("@idtratamiento", consulta.IdTratamiento)
				comando.Parameters.AddWithValue("@id", consulta.Id)
				Try
					conexion.Open()
					Dim filasAfectadas As Integer = comando.ExecuteNonQuery()
					If filasAfectadas > 0 Then
						resultado = True
					End If
				Catch ex As MySqlException
					MessageBox.Show("Error al modificar la consulta: " & ex.Message, "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error)
				Catch ex As Exception
					MessageBox.Show("Ocurrió un error inesperado al modificar la consulta: " & ex.Message, "Error General", MessageBoxButtons.OK, MessageBoxIcon.Error)
				End Try
			End Using
		End Using
		Return resultado
	End Function


	' Elimina una consulta de la base de datos por su ID.

	Public Function EliminarConsulta(ByVal id As Integer) As Boolean
		Dim resultado As Boolean = False
		Dim sql As String = "DELETE FROM consultas WHERE id = @id"


		Using conexion As MySqlConnection = ClaseConexion.ObtenerConexion()
			Using comando As New MySqlCommand(sql, conexion)
				comando.Parameters.AddWithValue("@id", id)
				Try
					conexion.Open()
					Dim filasAfectadas As Integer = comando.ExecuteNonQuery()
					If filasAfectadas > 0 Then
						resultado = True
					End If
				Catch ex As MySqlException
					MessageBox.Show("Error al eliminar la consulta: " & ex.Message, "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error)
				Catch ex As Exception
					MessageBox.Show("Ocurrió un error inesperado al eliminar la consulta: " & ex.Message, "Error General", MessageBoxButtons.OK, MessageBoxIcon.Error)
				End Try
			End Using
		End Using
		Return resultado
	End Function


	' Obtiene una consulta por su ID y devuelve un objeto Consulta.

	Public Function ObtenerPorId(ByVal id As Integer) As Consulta
		Dim consulta As Consulta = Nothing
		Dim sql As String = "SELECT * FROM consultas WHERE id = @id"


		Using conexion As MySqlConnection = ClaseConexion.ObtenerConexion()
			Using comando As New MySqlCommand(sql, conexion)
				comando.Parameters.AddWithValue("@id", id)
				Try
					conexion.Open()
					Dim lector As MySqlDataReader = comando.ExecuteReader()
					If lector.Read() Then
						consulta = New Consulta()
						With consulta
							.Id = lector.GetInt32("id")
							.Numero = lector.GetString("numero")
							.Prioridad = lector.GetInt32("prioridad")
							.FechaConsulta = lector.GetDateTime("fecha")
							.Presion = lector.GetString("presion")
							.Temperatura = lector.GetDecimal("temperatura")
							.Peso = lector.GetDecimal("peso")
							.Estatura = lector.GetDecimal("estatura")
							.Observaciones = lector.GetString("observaciones")

							.IdPaciente = lector.GetInt32("persona_id")
							.IdDoctor = lector.GetInt32("doctor_id")
							.IdTratamiento = lector.GetInt32("tratamiento_id")
						End With
					End If
					lector.Close()
				Catch ex As MySqlException
					MessageBox.Show("Error al obtener la consulta por ID: " & ex.Message, "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error)
				Catch ex As Exception
					MessageBox.Show("Ocurrió un error inesperado al obtener la consulta por ID: " & ex.Message, "Error General", MessageBoxButtons.OK, MessageBoxIcon.Error)
				End Try
			End Using
		End Using
		Return consulta
	End Function


	Public Function ObtenerTodasLasConsultas() As DataTable
		Dim dt As New DataTable()

		Dim sql As String = "SELECT c.id, c.numero, p.nombre_completo AS Paciente, p.apellidos AS Apellidos, d.nombre_completo AS Doctor, t.descripcion AS Tratamiento, c.prioridad, c.fecha, c.presion, c.temperatura, c.peso, c.estatura, c.observaciones " &
							"FROM consultas c " &
							"INNER JOIN personas p ON c.persona_id = p.id " &
							"INNER JOIN doctores d ON c.doctor_id = d.id " &
							"INNER JOIN tratamientos t ON c.tratamiento_id = t.id"


		Using conexion As MySqlConnection = ClaseConexion.ObtenerConexion()
			Using adaptador As New MySqlDataAdapter(sql, conexion)
				Try

					adaptador.Fill(dt)
				Catch ex As MySqlException
					MessageBox.Show("Error al obtener todas las consultas: " & ex.Message, "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error)
				Catch ex As Exception
					MessageBox.Show("Ocurrió un error inesperado al obtener todas las consultas: " & ex.Message, "Error General", MessageBoxButtons.OK, MessageBoxIcon.Error)
				End Try
			End Using
		End Using
		Return dt
	End Function



	' Obtiene un DataTable con los datos detallados del reporte
	' utilizando la vista 'Vista_Detalle_Consultas'.

	Public Function ObtenerReporteCompleto() As DataTable
		Dim dt As New DataTable()

		' Consulta SQL para obtener todos los datos de la vista
		Dim sql As String = "SELECT * FROM Vista_Detalle_Consultas ORDER BY fecha DESC"

		Using conexion As MySqlConnection = ClaseConexion.ObtenerConexion()
			Using adaptador As New MySqlDataAdapter(sql, conexion)
				Try
					' El adaptador llena el DataTable automáticamente
					adaptador.Fill(dt)
				Catch ex As MySqlException
					MessageBox.Show("Error al obtener el reporte completo: " & ex.Message, "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error)
				Catch ex As Exception
					MessageBox.Show("Ocurrió un error inesperado al obtener el reporte: " & ex.Message, "Error General", MessageBoxButtons.OK, MessageBoxIcon.Error)
				End Try
			End Using
		End Using

		Return dt
	End Function

End Class
