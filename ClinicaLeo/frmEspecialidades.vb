Imports System.Drawing
Imports System.Windows.Forms
Imports System.Data
Imports MySql.Data.MySqlClient

Public Class frmEspecialidades

    ' Instancia del DAO para interactuar con la base de datos
    Private gestorEspecialidadesDAO As New EspecialidadDAO()
    ' Almacena el ID de la especialidad seleccionada para editar o eliminar
    Private idEspecialidadSeleccionada As Integer = -1

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub frmEspecialidades_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Configuración estética del formulario
        Me.BackColor = ColorTranslator.FromHtml("#ECF0F1")
        Me.FormBorderStyle = FormBorderStyle.None

        ' Configuración del panel superior y el título (Copiado de frmPersonas)
        If PanelTitulo IsNot Nothing Then
            PanelTitulo.BackColor = ColorTranslator.FromHtml("#7F8C8D")
        End If
        If lblTitulo IsNot Nothing Then
            lblTitulo.Text = "Gestión de Especialidades"
            lblTitulo.Font = New Font("Segoe UI", 16, FontStyle.Bold)
            lblTitulo.ForeColor = Color.White
            lblTitulo.Dock = DockStyle.Left
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter
        End If

        ' Estilos para el panel de botones (Copiado de frmPersonas)
        If PanelBotones IsNot Nothing Then
            PanelBotones.BackColor = ColorTranslator.FromHtml("#ECF0F1")
            PanelBotones.Dock = DockStyle.Top
            PanelBotones.Height = 50
        End If

        ' Estilos para el panel de datos (Copiado de frmPersonas)
        If PanelDatos IsNot Nothing Then
            PanelDatos.BackColor = ColorTranslator.FromHtml("#ECF0F1")
            PanelDatos.Dock = DockStyle.Fill
        End If

        ' Cargar datos y aplicar el estilo del DataGridView
        CargarDatosEspecialidades()
        AplicarEstiloADataGridView()
        ConfigurarAccionesSegunRol()
    End Sub


    Private Sub ConfigurarAccionesSegunRol()
        ' Solo el rol "Administrador" tiene permisos de CRUD sobre especialidades.
        If ClaseGlobal.g_tipoUsuario = "Administrador" Then
            btnNuevaEspecialidad.Visible = True
            btnEditarEspecialidad.Visible = True
            btnEliminarEspecialidad.Visible = True
        Else
            ' Ocultar los botones para cualquier otro rol (ej. Recepcionista, Doctor)
            btnNuevaEspecialidad.Visible = False
            btnEditarEspecialidad.Visible = False
            btnEliminarEspecialidad.Visible = False
        End If
    End Sub


    Public Sub CargarDatosEspecialidades()
        Try
            ' Utiliza el método del DAO para obtener todas las especialidades
            Dim especialidadesDataTable As DataTable = gestorEspecialidadesDAO.ObtenerTodasLasEspecialidades()
            dgvEspecialidades.DataSource = especialidadesDataTable

            ' Oculta la columna del ID para el usuario final, pero la mantenemos para la lógica
            If dgvEspecialidades.Columns.Contains("id") Then
                dgvEspecialidades.Columns("id").Visible = False
            End If
        Catch ex As Exception
            MessageBox.Show("Error al cargar las especialidades: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Sub dgvEspecialidades_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvEspecialidades.CellClick
        idEspecialidadSeleccionada = -1 ' Reinicia la selección
        If e.RowIndex >= 0 Then
            If dgvEspecialidades.Rows.Count > 0 AndAlso Not dgvEspecialidades.Rows(e.RowIndex).IsNewRow Then
                ' Obtiene el ID de la fila seleccionada de forma segura
                If dgvEspecialidades.Columns.Contains("id") Then
                    Dim celdaId As DataGridViewCell = dgvEspecialidades.Rows(e.RowIndex).Cells("id")
                    If celdaId IsNot Nothing AndAlso celdaId.Value IsNot Nothing AndAlso Not Convert.IsDBNull(celdaId.Value) Then
                        idEspecialidadSeleccionada = Convert.ToInt32(celdaId.Value)
                    End If
                End If
            End If
        End If
    End Sub


    Private Sub btnNuevaEspecialidad_Click(sender As Object, e As EventArgs) Handles btnNuevaEspecialidad.Click
        ' Validar permisos
        If ClaseGlobal.g_tipoUsuario <> "Administrador" Then
            MessageBox.Show("No tiene permisos para crear especialidades.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Return
        End If

        Dim formularioMantenimiento As New frmEspecialidadesMantenimiento()
        If formularioMantenimiento.ShowDialog() = DialogResult.OK Then
            CargarDatosEspecialidades() ' Recargar los datos después de una operación exitosa
        End If
    End Sub


    Private Sub btnEditarEspecialidad_Click(sender As Object, e As EventArgs) Handles btnEditarEspecialidad.Click
        ' Validar permisos
        If ClaseGlobal.g_tipoUsuario <> "Administrador" Then
            MessageBox.Show("No tiene permisos para editar especialidades.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Return
        End If

        If idEspecialidadSeleccionada <> -1 Then
            Dim formularioMantenimiento As New frmEspecialidadesMantenimiento(idEspecialidadSeleccionada)
            If formularioMantenimiento.ShowDialog() = DialogResult.OK Then
                CargarDatosEspecialidades()
            End If
        Else
            MessageBox.Show("Por favor, seleccione una especialidad de la lista para editar.", "Selección Requerida", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub


    Private Sub btnEliminarEspecialidad_Click(sender As Object, e As EventArgs) Handles btnEliminarEspecialidad.Click
        ' Validar permisos
        If ClaseGlobal.g_tipoUsuario <> "Administrador" Then
            MessageBox.Show("No tiene permisos para eliminar especialidades.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Return
        End If

        If idEspecialidadSeleccionada <> -1 Then
            Dim nombreEspecialidad As String = String.Empty
            ' Aseguramos que se accede a la fila seleccionada y la columna 'descripcion' exista
            If dgvEspecialidades.SelectedRows.Count > 0 AndAlso dgvEspecialidades.Columns.Contains("descripcion") Then
                nombreEspecialidad = dgvEspecialidades.SelectedRows(0).Cells("descripcion").Value.ToString()
            End If

            Dim resultadoConfirmacion As DialogResult = MessageBox.Show(
                $"¿Está seguro de que desea eliminar la especialidad '{nombreEspecialidad}'?",
                "Confirmar Eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            )

            If resultadoConfirmacion = DialogResult.Yes Then
                If gestorEspecialidadesDAO.EliminarEspecialidad(idEspecialidadSeleccionada) Then
                    MessageBox.Show("Especialidad eliminada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    idEspecialidadSeleccionada = -1 ' Resetea la selección
                    CargarDatosEspecialidades()
                Else
                    MessageBox.Show("No se pudo eliminar la especialidad.", "Error al Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End If
        Else
            MessageBox.Show("Por favor, seleccione una especialidad de la lista para eliminar.", "Selección Requerida", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub


    Private Sub AplicarEstiloADataGridView()
        dgvEspecialidades.ReadOnly = True
        dgvEspecialidades.AllowUserToAddRows = False
        dgvEspecialidades.AllowUserToDeleteRows = False
        dgvEspecialidades.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvEspecialidades.BackgroundColor = Color.White
        dgvEspecialidades.BorderStyle = BorderStyle.None
        dgvEspecialidades.EnableHeadersVisualStyles = False
        dgvEspecialidades.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        dgvEspecialidades.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#2C3E50")
        dgvEspecialidades.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvEspecialidades.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        dgvEspecialidades.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#2C3E50")
        dgvEspecialidades.RowsDefaultCellStyle.BackColor = Color.White
        dgvEspecialidades.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F2F3F4")
        dgvEspecialidades.RowsDefaultCellStyle.Font = New Font("Segoe UI", 9)
        dgvEspecialidades.RowsDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#3498DB")
        dgvEspecialidades.RowsDefaultCellStyle.SelectionForeColor = Color.White
        dgvEspecialidades.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal

        ' Ajusta todas las columnas para llenar el espacio disponible
        dgvEspecialidades.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    End Sub

    Private Sub lblTitulo_Click(sender As Object, e As EventArgs) Handles lblTitulo.Click

    End Sub
End Class