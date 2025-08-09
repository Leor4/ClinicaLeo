
Imports System.Drawing
Imports System.Windows.Forms
Imports System.Data
Imports MySql.Data.MySqlClient

Public Class frmTratamiento


    Private gestorTratamientosDAO As New TratamientoDAO()

    ' Constructor 
    Public Sub New()
        InitializeComponent()
    End Sub


    Private Sub frmTratamiento_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Configuración estética del formulario y sus paneles
        Me.BackColor = ColorTranslator.FromHtml("#ECF0F1")
        Me.FormBorderStyle = FormBorderStyle.None

        If PanelTitulo IsNot Nothing Then PanelTitulo.BackColor = ColorTranslator.FromHtml("#7F8C8D")
        If lblTitulo IsNot Nothing Then
            lblTitulo.Text = "Gestión de Tratamientos"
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

        ' Carga los datos al iniciar el formulario
        CargarDatosTratamientosEnDataGridView()

        ' Configura la visibilidad de los botones según el rol del usuario
        ConfigurarAccionesSegunRolDeUsuario()
    End Sub


    Private Sub ConfigurarAccionesSegunRolDeUsuario()
        ' Administrador y Recepcionista tienen acceso a CRUD completo
        If ClaseGlobal.g_tipoUsuario = "Administrador" OrElse ClaseGlobal.g_tipoUsuario = "Recepcionista" Then
            btnAgregar.Visible = True
            btnEditar.Visible = True
            btnEliminar.Visible = True
            btnAgregar.Enabled = True
            btnEditar.Enabled = True
            btnEliminar.Enabled = True
        ElseIf ClaseGlobal.g_tipoUsuario = "Doctor" Then
            ' Doctor solo puede ver
            btnAgregar.Visible = False
            btnEditar.Visible = False
            btnEliminar.Visible = False
        Else
            ' Cualquier otro rol no tiene acceso
            btnAgregar.Visible = False
            btnEditar.Visible = False
            btnEliminar.Visible = False
        End If
    End Sub


    Public Sub CargarDatosTratamientosEnDataGridView()
        Try

            dgvTratamientos.DataSource = gestorTratamientosDAO.ObtenerTodosLosTratamientos()

            ' Ocultar la columna 'id' después de que los datos se han cargado.
            If dgvTratamientos.Columns.Contains("id") Then
                dgvTratamientos.Columns("id").Visible = False
            End If

            AplicarEstiloADataGridView()
        Catch ex As Exception
            MessageBox.Show("Error al cargar tratamientos: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Sub btnNuevoTratamiento_Click(sender As Object, e As EventArgs) Handles btnAgregar.Click
        If ClaseGlobal.g_tipoUsuario <> "Administrador" AndAlso ClaseGlobal.g_tipoUsuario <> "Recepcionista" Then
            MessageBox.Show("No tiene permisos para crear nuevos tratamientos.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Return
        End If


        Dim formularioMantenimiento As New frmTratamientoMantenimiento()

        If formularioMantenimiento.ShowDialog() = DialogResult.OK Then
            CargarDatosTratamientosEnDataGridView()
        End If
    End Sub


    Private Sub btnEditarTratamiento_Click(sender As Object, e As EventArgs) Handles btnEditar.Click
        If ClaseGlobal.g_tipoUsuario <> "Administrador" AndAlso ClaseGlobal.g_tipoUsuario <> "Recepcionista" Then
            MessageBox.Show("No tiene permisos para editar tratamientos.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Return
        End If

        ' Usar CurrentRow para obtener el ID de la fila seleccionada
        If dgvTratamientos.CurrentRow IsNot Nothing AndAlso Not dgvTratamientos.CurrentRow.IsNewRow Then
            Dim idTratamientoAEditar As Integer = Convert.ToInt32(dgvTratamientos.CurrentRow.Cells("id").Value)
            Dim formularioMantenimiento As New frmTratamientoMantenimiento(idTratamientoAEditar)
            If formularioMantenimiento.ShowDialog() = DialogResult.OK Then
                CargarDatosTratamientosEnDataGridView() ' Recargar si se actualizó el tratamiento
            End If
        Else
            MessageBox.Show("Por favor, seleccione un tratamiento de la lista para editar.", "Selección Requerida", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub


    Private Sub btnEliminarTratamiento_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        If ClaseGlobal.g_tipoUsuario <> "Administrador" AndAlso ClaseGlobal.g_tipoUsuario <> "Recepcionista" Then
            MessageBox.Show("No tiene permisos para eliminar tratamientos.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Return
        End If


        If dgvTratamientos.CurrentRow IsNot Nothing AndAlso Not dgvTratamientos.CurrentRow.IsNewRow Then
            Dim idTratamientoAEliminar As Integer = Convert.ToInt32(dgvTratamientos.CurrentRow.Cells("id").Value)
            Dim descripcionDelTratamiento As String = dgvTratamientos.CurrentRow.Cells("descripcion").Value.ToString()

            Dim resultadoConfirmacion As DialogResult = MessageBox.Show(
                $"¿Está seguro de que desea eliminar el tratamiento con descripción: '{descripcionDelTratamiento}'?",
                "Confirmar Eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            )

            If resultadoConfirmacion = DialogResult.Yes Then
                If gestorTratamientosDAO.EliminarTratamiento(idTratamientoAEliminar) Then
                    MessageBox.Show("Tratamiento eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    CargarDatosTratamientosEnDataGridView()
                Else
                    MessageBox.Show("No se pudo eliminar el tratamiento. Revise los errores.", "Error al Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End If
        Else
            MessageBox.Show("Por favor, seleccione un tratamiento de la lista para eliminar.", "Selección Requerida", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub


    Private Sub AplicarEstiloADataGridView()
        dgvTratamientos.ReadOnly = True
        dgvTratamientos.AllowUserToAddRows = False
        dgvTratamientos.AllowUserToDeleteRows = False
        dgvTratamientos.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvTratamientos.BackgroundColor = Color.White
        dgvTratamientos.BorderStyle = BorderStyle.None

        dgvTratamientos.EnableHeadersVisualStyles = False
        dgvTratamientos.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        dgvTratamientos.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#2C3E50")
        dgvTratamientos.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvTratamientos.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        dgvTratamientos.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#2C3E50")

        dgvTratamientos.RowsDefaultCellStyle.BackColor = Color.White
        dgvTratamientos.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F2F3F4")
        dgvTratamientos.RowsDefaultCellStyle.Font = New Font("Segoe UI", 9)
        dgvTratamientos.RowsDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#3498DB")
        dgvTratamientos.RowsDefaultCellStyle.SelectionForeColor = Color.White
        dgvTratamientos.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal


        dgvTratamientos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells


        If dgvTratamientos.Columns.Contains("descripcion") Then
            dgvTratamientos.Columns("descripcion").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        End If

    End Sub

End Class
