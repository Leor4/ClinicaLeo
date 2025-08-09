Imports System.Drawing
Imports System.Windows.Forms
Imports System.Data
Imports MySql.Data.MySqlClient
Public Class frmPersonas

    Private gestorPersonasDAO As New PersonaDAO()
    Private idPersonaActualSeleccionada As Integer = -1

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub frmPersonas_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.BackColor = ColorTranslator.FromHtml("#ECF0F1")
        Me.FormBorderStyle = FormBorderStyle.None ' Si es un formulario hijo en el dashboard

        If PanelTitulo IsNot Nothing Then PanelTitulo.BackColor = ColorTranslator.FromHtml("#7F8C8D")
        If lblTitulo IsNot Nothing Then
            lblTitulo.Text = "Gestión de Personas"
            lblTitulo.Font = New Font("Segoe UI", 16, FontStyle.Bold)
            lblTitulo.ForeColor = Color.White
            lblTitulo.Dock = DockStyle.Fill
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter
        End If
        If PanelBotones IsNot Nothing Then
            PanelBotones.BackColor = ColorTranslator.FromHtml("#ECF0F1")
            PanelBotones.Dock = DockStyle.Top
            PanelBotones.Height = 50
        End If
        If PanelDatos IsNot Nothing Then
            PanelDatos.BackColor = ColorTranslator.FromHtml("#ECF0F1")
            PanelDatos.Dock = DockStyle.Fill
        End If

        CargarDatosPersonasEnDataGridView()
        ConfigurarAccionesSegunRolDeUsuario()
    End Sub


    Private Sub ConfigurarAccionesSegunRolDeUsuario()
        ' Administrador y Recepcionista tienen acceso a CRUD completo
        If ClaseGlobal.g_tipoUsuario = "Administrador" OrElse ClaseGlobal.g_tipoUsuario = "Recepcionista" Then
            btnNuevaPersona.Visible = True
            btnEditarPersona.Visible = True
            btnEliminarPersona.Visible = True
            btnNuevaPersona.Enabled = True
            btnEditarPersona.Enabled = True
            btnEliminarPersona.Enabled = True
        ElseIf ClaseGlobal.g_tipoUsuario = "Doctor" Then
            ' Doctor solo puede ver, no gestionar (CRUD)
            btnNuevaPersona.Visible = False ' Oculta el botón
            btnEditarPersona.Visible = False
            btnEliminarPersona.Visible = False

        Else
            ' Cualquier otro rol o rol no definido no tiene acceso a CRUD
            btnNuevaPersona.Visible = False
            btnEditarPersona.Visible = False
            btnEliminarPersona.Visible = False
        End If
    End Sub


    Public Sub CargarDatosPersonasEnDataGridView()
        Try
            dgvPersonas.DataSource = gestorPersonasDAO.ObtenerTodasLasPersonas()

            If dgvPersonas.Columns.Contains("id") Then
                dgvPersonas.Columns("id").Visible = False
            End If

            AplicarEstiloADataGridView()
        Catch ex As Exception
            MessageBox.Show("Error al cargar personas: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Sub dgvPersonas_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPersonas.CellClick
        ' Reiniciar el ID seleccionado
        idPersonaActualSeleccionada = -1


        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
            '  Verificar que el DataGridView tiene filas cargadas y que la fila no es una fila de "nuevo registro"
            If dgvPersonas.Rows.Count > 0 AndAlso Not dgvPersonas.Rows(e.RowIndex).IsNewRow Then
                Dim filaSeleccionada As DataGridViewRow = dgvPersonas.Rows(e.RowIndex)

                ' Obtener el índice de la columna "id" de forma segura.
                Dim indiceColumnaId As Integer = -1
                If dgvPersonas.Columns.Contains("id") Then
                    indiceColumnaId = dgvPersonas.Columns("id").Index
                End If

                '  Si la columna 'id' fue encontrada por su nombre, acceder a su valor por índice.
                If indiceColumnaId <> -1 Then
                    Dim celdaId As DataGridViewCell = filaSeleccionada.Cells(indiceColumnaId)
                    If celdaId IsNot Nothing AndAlso celdaId.Value IsNot Nothing AndAlso Not Convert.IsDBNull(celdaId.Value) Then
                        idPersonaActualSeleccionada = Convert.ToInt32(celdaId.Value)
                    End If
                End If
            End If
        End If
    End Sub


    Private Sub btnNuevaPersona_Click(sender As Object, e As EventArgs) Handles btnNuevaPersona.Click
        ' **VERIFICACIÓN DE PERMISOS ADICIONAL PARA SEGURIDAD**
        If ClaseGlobal.g_tipoUsuario <> "Administrador" AndAlso ClaseGlobal.g_tipoUsuario <> "Recepcionista" Then
            MessageBox.Show("No tiene permisos para crear nuevas personas.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Return
        End If

        Dim formularioMantenimiento As New frmPersonasMantenimiento()

        If formularioMantenimiento.ShowDialog() = DialogResult.OK Then
            CargarDatosPersonasEnDataGridView() ' Recargar si se guardó una nueva persona
        End If
    End Sub


    Private Sub btnEditarPersona_Click(sender As Object, e As EventArgs) Handles btnEditarPersona.Click
        ' **VERIFICACIÓN DE PERMISOS ADICIONAL PARA SEGURIDAD**
        If ClaseGlobal.g_tipoUsuario <> "Administrador" AndAlso ClaseGlobal.g_tipoUsuario <> "Recepcionista" Then
            MessageBox.Show("No tiene permisos para editar personas.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Return
        End If

        If idPersonaActualSeleccionada <> -1 Then
            Dim formularioMantenimiento As New frmPersonasMantenimiento(idPersonaActualSeleccionada) ' Renombrado: variable local y usa el ID actual
            If formularioMantenimiento.ShowDialog() = DialogResult.OK Then
                CargarDatosPersonasEnDataGridView() ' Recargar si se actualizó la persona
            End If
        Else
            MessageBox.Show("Por favor, seleccione una persona de la lista para editar.", "Selección Requerida", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub


    Private Sub btnEliminarPersona_Click(sender As Object, e As EventArgs) Handles btnEliminarPersona.Click
        ' **VERIFICACIÓN DE PERMISOS ADICIONAL PARA SEGURIDAD**
        If ClaseGlobal.g_tipoUsuario <> "Administrador" AndAlso ClaseGlobal.g_tipoUsuario <> "Recepcionista" Then
            MessageBox.Show("No tiene permisos para eliminar personas.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Return
        End If

        If idPersonaActualSeleccionada <> -1 Then
            Dim nombreDeLaPersona As String = String.Empty

            ' Obtener el índice de la columna "nombre_completo" de forma segura.
            Dim indiceColumnaNombreCompleto As Integer = -1
            If dgvPersonas.Columns.Contains("nombre_completo") Then
                indiceColumnaNombreCompleto = dgvPersonas.Columns("nombre_completo").Index
            End If

            ' Aseguramos que hay una fila seleccionada y la columna 'nombre_completo' existe por su índice.
            If dgvPersonas.SelectedRows.Count > 0 AndAlso indiceColumnaNombreCompleto <> -1 Then
                Dim filaSeleccionada As DataGridViewRow = dgvPersonas.SelectedRows(0)
                Dim celdaNombre As DataGridViewCell = filaSeleccionada.Cells(indiceColumnaNombreCompleto) ' Renombrado: variable local

                If celdaNombre IsNot Nothing AndAlso celdaNombre.Value IsNot Nothing AndAlso Not Convert.IsDBNull(celdaNombre.Value) Then
                    nombreDeLaPersona = celdaNombre.Value.ToString()
                End If
            End If

            Dim resultadoConfirmacion As DialogResult = MessageBox.Show(
                $"¿Está seguro de que desea eliminar a '{nombreDeLaPersona}'?",
                "Confirmar Eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            )

            If resultadoConfirmacion = DialogResult.Yes Then
                If gestorPersonasDAO.EliminarPersona(idPersonaActualSeleccionada) Then
                    MessageBox.Show("Persona eliminada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    idPersonaActualSeleccionada = -1
                    CargarDatosPersonasEnDataGridView()
                Else
                    MessageBox.Show("No se pudo eliminar la persona. Revise los errores.", "Error al Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End If
        Else
            MessageBox.Show("Por favor, seleccione una persona de la lista para eliminar.", "Selección Requerida", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub


    Private Sub AplicarEstiloADataGridView()
        dgvPersonas.ReadOnly = True
        dgvPersonas.AllowUserToAddRows = False
        dgvPersonas.AllowUserToDeleteRows = False
        dgvPersonas.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvPersonas.BackgroundColor = Color.White
        dgvPersonas.BorderStyle = BorderStyle.None

        dgvPersonas.EnableHeadersVisualStyles = False
        dgvPersonas.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        dgvPersonas.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#2C3E50")
        dgvPersonas.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvPersonas.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        dgvPersonas.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#2C3E50")

        dgvPersonas.RowsDefaultCellStyle.BackColor = Color.White
        dgvPersonas.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F2F3F4")
        dgvPersonas.RowsDefaultCellStyle.Font = New Font("Segoe UI", 9)
        dgvPersonas.RowsDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#3498DB")
        dgvPersonas.RowsDefaultCellStyle.SelectionForeColor = Color.White
        dgvPersonas.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal


        dgvPersonas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells


        If dgvPersonas.Columns.Contains("direccion") Then
            dgvPersonas.Columns("direccion").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        End If

        If dgvPersonas.Columns.Contains("correo") Then
            dgvPersonas.Columns("correo").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        End If



    End Sub

    Private Sub PanelBotones_Paint(sender As Object, e As PaintEventArgs) Handles PanelBotones.Paint

    End Sub
End Class