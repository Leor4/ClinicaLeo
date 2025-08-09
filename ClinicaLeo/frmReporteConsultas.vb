'---------------------------------------------------------------------------------------
' Archivo: frmReporteConsultas.vb
' Descripción: Código completo para el formulario de reportes.
'   - Carga datos de la vista 'vista_detalle_consultas' al iniciar el formulario.
'   - Genera un reporte de Excel a partir de los datos del DataGridView.
'   - Incluye el botón para cerrar el formulario.
'---------------------------------------------------------------------------------------

Imports MySql.Data.MySqlClient
Imports System.Data
Imports Microsoft.Office.Interop.Excel ' Asegúrate de tener esta referencia añadida en tu proyecto

Partial Public Class frmReporteConsultas

    '------------------------------------------------------------------------------------
    ' Maneja el evento Load del formulario.
    ' Se llama cuando el formulario se carga en la memoria.
    '------------------------------------------------------------------------------------
    Private Sub frmReporteConsultas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Llama a la subrutina para cargar los datos en el DataGridView
        CargarDatosEnDataGridView()
    End Sub

    '------------------------------------------------------------------------------------
    ' Carga los datos de la vista 'vista_detalle_consultas' en el DataGridView.
    ' Utiliza la clase de conexión proporcionada.
    '------------------------------------------------------------------------------------
    Private Sub CargarDatosEnDataGridView()
        Dim conexion As MySqlConnection = Nothing
        Try
            ' Obtiene la conexión desde la clase ClaseConexion
            conexion = ClaseConexion.ObtenerConexion()
            conexion.Open()

            ' Define la consulta SQL para obtener los datos de la vista
            Dim consultaSQL As String = "SELECT * FROM vista_detalle_consultas"
            Dim comando As New MySqlCommand(consultaSQL, conexion)

            ' Crea un adaptador y un DataTable para llenar el DataGridView
            Dim adaptador As New MySqlDataAdapter(comando)
            ' Se especifica System.Data.DataTable para evitar la ambigüedad.
            Dim tablaDeDatos As New System.Data.DataTable()
            adaptador.Fill(tablaDeDatos)

            ' Asigna el DataTable como origen de datos del DataGridView
            dgvReporte.DataSource = tablaDeDatos

        Catch ex As MySqlException
            ' Maneja errores específicos de la conexión a MySQL
            MessageBox.Show("Error al conectar con la base de datos: " & ex.Message, "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            ' Maneja cualquier otro error inesperado
            MessageBox.Show("Ocurrió un error al cargar los datos: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            ' Cierra la conexión si está abierta
            If conexion IsNot Nothing AndAlso conexion.State = ConnectionState.Open Then
                conexion.Close()
            End If
        End Try
    End Sub

    '------------------------------------------------------------------------------------
    ' Maneja el evento Click del botón para generar el reporte de Excel.
    ' Exporta los datos del DataGridView a un archivo de Excel.
    '------------------------------------------------------------------------------------
    Private Sub btnGenerarReporte_Click(sender As Object, e As EventArgs) Handles btnGenerarReporte.Click
        ' Verifica si hay datos en el DataGridView
        If dgvReporte.Rows.Count = 0 Then
            MessageBox.Show("No hay datos para generar el reporte de Excel.", "Generar Reporte", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        ' Se usa el nombre de tipo completo para evitar ambigüedad
        Dim aplicacionExcel As Microsoft.Office.Interop.Excel.Application = Nothing
        Dim libroTrabajo As Microsoft.Office.Interop.Excel.Workbook = Nothing
        Dim hojaCalculo As Microsoft.Office.Interop.Excel.Worksheet = Nothing
        Dim rangoCeldas As Microsoft.Office.Interop.Excel.Range = Nothing

        Try
            ' Inicia una nueva instancia de Excel y la hace visible
            aplicacionExcel = New Microsoft.Office.Interop.Excel.Application()
            aplicacionExcel.Visible = True

            libroTrabajo = aplicacionExcel.Workbooks.Add()
            hojaCalculo = CType(libroTrabajo.Worksheets(1), Microsoft.Office.Interop.Excel.Worksheet)

            ' Escribe los encabezados de las columnas en la primera fila de Excel
            For col As Integer = 0 To dgvReporte.ColumnCount - 1
                hojaCalculo.Cells(1, col + 1) = dgvReporte.Columns(col).HeaderText
            Next

            ' Escribe los datos del DataGridView en las celdas de Excel
            For fila As Integer = 0 To dgvReporte.Rows.Count - 1
                For col As Integer = 0 To dgvReporte.ColumnCount - 1
                    ' Verifica que la celda no esté vacía antes de escribir
                    Dim celda As Object = dgvReporte.Rows(fila).Cells(col).Value
                    If celda IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(celda.ToString()) Then
                        hojaCalculo.Cells(fila + 2, col + 1) = celda.ToString()
                    Else
                        ' Escribe un valor vacío si la celda lo está
                        hojaCalculo.Cells(fila + 2, col + 1) = ""
                    End If
                Next
            Next

            ' Ajusta el ancho de las columnas para que se ajusten al contenido
            rangoCeldas = hojaCalculo.UsedRange
            rangoCeldas.Columns.AutoFit()

            ' Mensaje de éxito que no interrumpe el flujo
            MessageBox.Show("El archivo de Excel se ha generado correctamente. Puedes cerrarlo cuando termines.", "Generar Reporte", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            ' Muestra un mensaje de error si algo sale mal y libera los objetos
            MessageBox.Show("Ocurrió un error al intentar generar el reporte de Excel: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            ' Si hubo un error, liberamos los objetos
            If rangoCeldas IsNot Nothing Then System.Runtime.InteropServices.Marshal.ReleaseComObject(rangoCeldas)
            If hojaCalculo IsNot Nothing Then System.Runtime.InteropServices.Marshal.ReleaseComObject(hojaCalculo)
            If libroTrabajo IsNot Nothing Then
                libroTrabajo.Close(False) ' Cierra sin guardar
                System.Runtime.InteropServices.Marshal.ReleaseComObject(libroTrabajo)
            End If
            If aplicacionExcel IsNot Nothing Then
                aplicacionExcel.Quit() ' Cierra Excel si hubo un error
                System.Runtime.InteropServices.Marshal.ReleaseComObject(aplicacionExcel)
            End If

            ' Limpia la memoria
            rangoCeldas = Nothing
            hojaCalculo = Nothing
            libroTrabajo = Nothing
            aplicacionExcel = Nothing
            GC.Collect()
            GC.WaitForPendingFinalizers()

        End Try
        ' IMPORTANTE: No hay bloque Finally.
        ' Si todo sale bien, la aplicación de Excel se queda abierta y la controlas tú.

    End Sub

    '------------------------------------------------------------------------------------
    ' Maneja el evento Click del botón para cerrar el formulario.
    ' Cierra el formulario actual.
    '------------------------------------------------------------------------------------
    Private Sub btnCerrar_Click(sender As Object, e As EventArgs) Handles btnCerrar.Click
        Me.Close()
    End Sub

End Class
