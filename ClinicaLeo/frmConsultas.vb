
Imports System.Drawing
Imports System.Windows.Forms
Imports System.Data
Imports MySql.Data.MySqlClient

Public Class frmConsultas

    Private gestorConsultasDAO As New ConsultaDAO()
    Private idConsultaActualSeleccionada As Integer = -1



    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub frmConsultas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Configuración estética del formulario
        Me.BackColor = ColorTranslator.FromHtml("#ECF0F1")
        Me.FormBorderStyle = FormBorderStyle.None ' Si es un formulario hijo en el dashboard

        CargarDatosConsultasEnDataGridView()
        ConfigurarAccionesSegunRolDeUsuario()
    End Sub

    Private Sub ConfigurarAccionesSegunRolDeUsuario()
        ' Administrador y Recepcionista tienen acceso a CRUD completo
        If ClaseGlobal.g_tipoUsuario = "Administrador" OrElse ClaseGlobal.g_tipoUsuario = "Recepcionista" Then
            If btnAgregar IsNot Nothing Then btnAgregar.Visible = True
            If btnEditar IsNot Nothing Then btnEditar.Visible = True
            If btnEliminar IsNot Nothing Then btnEliminar.Visible = True
        ElseIf ClaseGlobal.g_tipoUsuario = "Doctor" Then
            ' Doctor solo puede ver, no gestionar (CRUD)
            If btnAgregar IsNot Nothing Then btnAgregar.Visible = False ' Oculta el botón
            If btnEditar IsNot Nothing Then btnEditar.Visible = False
            If btnEliminar IsNot Nothing Then btnEliminar.Visible = False

        Else
            ' Cualquier otro rol o rol no definido no tiene acceso a CRUD
            If btnAgregar IsNot Nothing Then btnAgregar.Visible = False
            If btnEditar IsNot Nothing Then btnEditar.Visible = False
            If btnEliminar IsNot Nothing Then btnEliminar.Visible = False
        End If
    End Sub


    Public Sub CargarDatosConsultasEnDataGridView()
        Try
            dgvConsultas.DataSource = gestorConsultasDAO.ObtenerTodasLasConsultas()

            ' Ocultar la columna 'id' después de que los datos se han cargado.
            If dgvConsultas.Columns.Contains("id") Then
                dgvConsultas.Columns("id").Visible = False
            End If

            AplicarEstiloADataGridView() ' Llama al método de estilo
        Catch ex As Exception
            MessageBox.Show("Error al cargar consultas: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    ' Maneja el evento de clic en una celda del DataGridView para obtener el ID de la consulta seleccionada.

    Private Sub dgvConsultas_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvConsultas.CellClick
        ' Reiniciar el ID seleccionado
        idConsultaActualSeleccionada = -1

        ' 1. Asegurarse de que el clic fue en una fila de datos válida
        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
            ' 2. Verificar que el DataGridView tiene filas cargadas y que la fila no es una fila de "nuevo registro"
            If dgvConsultas.Rows.Count > 0 AndAlso Not dgvConsultas.Rows(e.RowIndex).IsNewRow Then
                Dim filaSeleccionada As DataGridViewRow = dgvConsultas.Rows(e.RowIndex)

                ' Obtener el índice de la columna "id" de forma segura.
                Dim indiceColumnaId As Integer = -1
                If dgvConsultas.Columns.Contains("id") Then
                    indiceColumnaId = dgvConsultas.Columns("id").Index
                End If

                ' 3. Si la columna 'id' fue encontrada por su nombre, acceder a su valor por índice.
                If indiceColumnaId <> -1 Then
                    Dim celdaId As DataGridViewCell = filaSeleccionada.Cells(indiceColumnaId)
                    If celdaId IsNot Nothing AndAlso celdaId.Value IsNot Nothing AndAlso Not Convert.IsDBNull(celdaId.Value) Then
                        idConsultaActualSeleccionada = Convert.ToInt32(celdaId.Value)
                    End If
                End If
            End If
        End If
    End Sub


    ' Maneja el clic en el botón "Agregar". Abre el formulario de mantenimiento en modo creación.

    Private Sub btnAgregar_Click(sender As Object, e As EventArgs) Handles btnAgregar.Click
        ' **VERIFICACIÓN DE PERMISOS ADICIONAL PARA SEGURIDAD**
        If ClaseGlobal.g_tipoUsuario <> "Administrador" AndAlso ClaseGlobal.g_tipoUsuario <> "Recepcionista" Then
            MessageBox.Show("No tiene permisos para crear nuevas consultas.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Return
        End If

        Dim formularioMantenimiento As New frmConsultaMantenimiento1()

        If formularioMantenimiento.ShowDialog() = DialogResult.OK Then
            CargarDatosConsultasEnDataGridView() ' Recargar si se guardó una nueva consulta
        End If
    End Sub




    Private Sub btnEditar_Click(sender As Object, e As EventArgs) Handles btnEditar.Click
        ' **VERIFICACIÓN DE PERMISOS ADICIONAL PARA SEGURIDAD**
        If ClaseGlobal.g_tipoUsuario <> "Administrador" AndAlso ClaseGlobal.g_tipoUsuario <> "Recepcionista" Then
            MessageBox.Show("No tiene permisos para editar consultas.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Return
        End If

        If idConsultaActualSeleccionada <> -1 Then
            Dim formularioMantenimiento As New frmConsultaMantenimiento1(idConsultaActualSeleccionada)
            If formularioMantenimiento.ShowDialog() = DialogResult.OK Then
                CargarDatosConsultasEnDataGridView() ' Recargar si se actualizó la consulta
            End If
        Else
            MessageBox.Show("Por favor, seleccione una consulta de la lista para editar.", "Selección Requerida", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub




    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        ' **VERIFICACIÓN DE PERMISOS ADICIONAL PARA SEGURIDAD**
        If ClaseGlobal.g_tipoUsuario <> "Administrador" AndAlso ClaseGlobal.g_tipoUsuario <> "Recepcionista" Then
            MessageBox.Show("No tiene permisos para eliminar consultas.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Return
        End If

        If idConsultaActualSeleccionada <> -1 Then
            Dim numeroDeLaConsulta As String = String.Empty


            Dim indiceColumnaNumero As Integer = -1
            If dgvConsultas.Columns.Contains("numero") Then
                indiceColumnaNumero = dgvConsultas.Columns("numero").Index
            End If

            If dgvConsultas.SelectedRows.Count > 0 AndAlso indiceColumnaNumero <> -1 Then
                Dim filaSeleccionada As DataGridViewRow = dgvConsultas.SelectedRows(0)
                Dim celdaNumero As DataGridViewCell = filaSeleccionada.Cells(indiceColumnaNumero)

                If celdaNumero IsNot Nothing AndAlso celdaNumero.Value IsNot Nothing AndAlso Not Convert.IsDBNull(celdaNumero.Value) Then
                    numeroDeLaConsulta = celdaNumero.Value.ToString()
                End If
            End If

            Dim resultadoConfirmacion As DialogResult = MessageBox.Show(
                $"¿Está seguro de que desea eliminar la consulta con el número '{numeroDeLaConsulta}'?",
                "Confirmar Eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            )

            If resultadoConfirmacion = DialogResult.Yes Then
                If gestorConsultasDAO.EliminarConsulta(idConsultaActualSeleccionada) Then
                    MessageBox.Show("Consulta eliminada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    idConsultaActualSeleccionada = -1 ' Resetear selección
                    CargarDatosConsultasEnDataGridView() ' Recargar los datos
                Else
                    MessageBox.Show("No se pudo eliminar la consulta. Revise los errores.", "Error al Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End If
        Else
            MessageBox.Show("Por favor, seleccione una consulta de la lista para eliminar.", "Selección Requerida", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub


    ' Aplica un estilo visual consistente al DataGridView.

    Private Sub AplicarEstiloADataGridView()
        ' Propiedades básicas
        dgvConsultas.ReadOnly = True
        dgvConsultas.AllowUserToAddRows = False
        dgvConsultas.AllowUserToDeleteRows = False
        dgvConsultas.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvConsultas.BackgroundColor = Color.White
        dgvConsultas.BorderStyle = BorderStyle.None

        dgvConsultas.EnableHeadersVisualStyles = False
        dgvConsultas.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        dgvConsultas.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#2C3E50")
        dgvConsultas.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvConsultas.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        dgvConsultas.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#2C3E50")

        dgvConsultas.RowsDefaultCellStyle.BackColor = Color.White
        dgvConsultas.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F2F3F4")
        dgvConsultas.RowsDefaultCellStyle.Font = New Font("Segoe UI", 9)
        dgvConsultas.RowsDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#3498DB")
        dgvConsultas.RowsDefaultCellStyle.SelectionForeColor = Color.White
        dgvConsultas.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal


        dgvConsultas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells


        If dgvConsultas.Columns.Contains("Observaciones") Then
            dgvConsultas.Columns("Observaciones").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        End If


        If dgvConsultas.Columns.Contains("Paciente") Then
            dgvConsultas.Columns("Paciente").AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells
        End If

        If dgvConsultas.Columns.Contains("Apellidos") Then
            dgvConsultas.Columns("Apellidos").AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells
        End If

        If dgvConsultas.Columns.Contains("Doctor") Then
            dgvConsultas.Columns("Doctor").AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells
        End If

        If dgvConsultas.Columns.Contains("Tratamiento") Then
            dgvConsultas.Columns("Tratamiento").AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells
        End If

    End Sub

End Class
