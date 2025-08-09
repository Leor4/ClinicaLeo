Imports System.Drawing
Imports System.Windows.Forms
Imports System.Data
Imports MySql.Data.MySqlClient

Public Class frmDoctores

    Private gestorDoctoresDAO As New DoctorDAO()
    Private idDoctorActualSeleccionado As Integer = -1

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub frmDoctores_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Configuración estética
        Me.BackColor = ColorTranslator.FromHtml("#ECF0F1")
        Me.FormBorderStyle = FormBorderStyle.None

        If PanelTitulo IsNot Nothing Then PanelTitulo.BackColor = ColorTranslator.FromHtml("#7F8C8D")
        If lblTitulo IsNot Nothing Then
            lblTitulo.Text = "Gestión de Doctores"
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

        CargarDatosDoctoresEnDataGridView()
        ConfigurarAccionesSegunRolDeUsuario()
    End Sub


    Private Sub ConfigurarAccionesSegunRolDeUsuario()
        If ClaseGlobal.g_tipoUsuario = "Administrador" OrElse ClaseGlobal.g_tipoUsuario = "Recepcionista" Then
            btnNuevoDoctor.Visible = True
            btnEditarDoctor.Visible = True
            btnEliminarDoctor.Visible = True
            btnNuevoDoctor.Enabled = True
            btnEditarDoctor.Enabled = True
            btnEditarDoctor.Enabled = True
        ElseIf ClaseGlobal.g_tipoUsuario = "Doctor" Then
            ' Un doctor solo puede ver la lista de doctores, no puede modificarla.
            btnNuevoDoctor.Visible = False
            btnEditarDoctor.Visible = False
            btnEliminarDoctor.Visible = False
        Else
            ' Cualquier otro rol o rol no definido no tiene acceso a CRUD.
            btnNuevoDoctor.Visible = False
            btnEditarDoctor.Visible = False
            btnEliminarDoctor.Visible = False
        End If
    End Sub


    ' Carga los datos de los doctores desde la base de datos al DataGridView.

    Public Sub CargarDatosDoctoresEnDataGridView()
        Try
            dgvDoctores.DataSource = gestorDoctoresDAO.ObtenerTodosLosDoctores()

            If dgvDoctores.Columns.Contains("id") Then
                dgvDoctores.Columns("id").Visible = False
            End If

            AplicarEstiloADataGridView()
        Catch ex As Exception
            MessageBox.Show("Error al cargar doctores: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Maneja el evento de clic en una celda del DataGridView para obtener el ID del doctor seleccionado.

    Private Sub dgvDoctores_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvDoctores.CellClick
        idDoctorActualSeleccionado = -1

        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
            If dgvDoctores.Rows.Count > 0 AndAlso Not dgvDoctores.Rows(e.RowIndex).IsNewRow Then
                Dim filaSeleccionada As DataGridViewRow = dgvDoctores.Rows(e.RowIndex)

                Dim indiceColumnaId As Integer = -1
                If dgvDoctores.Columns.Contains("id") Then
                    indiceColumnaId = dgvDoctores.Columns("id").Index
                End If

                If indiceColumnaId <> -1 Then
                    Dim celdaId As DataGridViewCell = filaSeleccionada.Cells(indiceColumnaId)
                    If celdaId IsNot Nothing AndAlso celdaId.Value IsNot Nothing AndAlso Not Convert.IsDBNull(celdaId.Value) Then
                        idDoctorActualSeleccionado = Convert.ToInt32(celdaId.Value)
                    End If
                End If
            End If
        End If
    End Sub


    Private Sub btnNuevoDoctor_Click(sender As Object, e As EventArgs) Handles btnNuevoDoctor.Click
        If ClaseGlobal.g_tipoUsuario <> "Administrador" AndAlso ClaseGlobal.g_tipoUsuario <> "Recepcionista" Then
            MessageBox.Show("No tiene permisos para crear nuevos doctores.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Return
        End If

        Dim formularioMantenimiento As New frmDoctoresMantenimiento()

        If formularioMantenimiento.ShowDialog() = DialogResult.OK Then
            CargarDatosDoctoresEnDataGridView()
        End If
    End Sub


    Private Sub btnEditarDoctor_Click(sender As Object, e As EventArgs) Handles btnEditarDoctor.Click
        If ClaseGlobal.g_tipoUsuario <> "Administrador" AndAlso ClaseGlobal.g_tipoUsuario <> "Recepcionista" Then
            MessageBox.Show("No tiene permisos para editar doctores.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Return
        End If

        If idDoctorActualSeleccionado <> -1 Then
            Dim formularioMantenimiento As New frmDoctoresMantenimiento(idDoctorActualSeleccionado)
            If formularioMantenimiento.ShowDialog() = DialogResult.OK Then
                CargarDatosDoctoresEnDataGridView()
            End If
        Else
            MessageBox.Show("Por favor, seleccione un doctor de la lista para editar.", "Selección Requerida", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub


    Private Sub btnEliminarDoctor_Click(sender As Object, e As EventArgs) Handles btnEliminarDoctor.Click
        If ClaseGlobal.g_tipoUsuario <> "Administrador" AndAlso ClaseGlobal.g_tipoUsuario <> "Recepcionista" Then
            MessageBox.Show("No tiene permisos para eliminar doctores.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Return
        End If

        If idDoctorActualSeleccionado <> -1 Then
            Dim nombreDelDoctor As String = String.Empty

            Dim indiceColumnaNombreCompleto As Integer = -1
            If dgvDoctores.Columns.Contains("nombre_completo") Then
                indiceColumnaNombreCompleto = dgvDoctores.Columns("nombre_completo").Index
            End If

            If dgvDoctores.SelectedRows.Count > 0 AndAlso indiceColumnaNombreCompleto <> -1 Then
                Dim filaSeleccionada As DataGridViewRow = dgvDoctores.SelectedRows(0)
                Dim celdaNombre As DataGridViewCell = filaSeleccionada.Cells(indiceColumnaNombreCompleto)

                If celdaNombre IsNot Nothing AndAlso celdaNombre.Value IsNot Nothing AndAlso Not Convert.IsDBNull(celdaNombre.Value) Then
                    nombreDelDoctor = celdaNombre.Value.ToString()
                End If
            End If

            Dim resultadoConfirmacion As DialogResult = MessageBox.Show(
                $"¿Está seguro de que desea eliminar a '{nombreDelDoctor}'?",
                "Confirmar Eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            )

            If resultadoConfirmacion = DialogResult.Yes Then
                If gestorDoctoresDAO.EliminarDoctor(idDoctorActualSeleccionado) Then
                    MessageBox.Show("Doctor eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    idDoctorActualSeleccionado = -1
                    CargarDatosDoctoresEnDataGridView()
                Else
                    MessageBox.Show("No se pudo eliminar el doctor. Revise los errores.", "Error al Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End If
        Else
            MessageBox.Show("Por favor, seleccione un doctor de la lista para eliminar.", "Selección Requerida", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub


    Private Sub AplicarEstiloADataGridView()
        dgvDoctores.ReadOnly = True
        dgvDoctores.AllowUserToAddRows = False
        dgvDoctores.AllowUserToDeleteRows = False
        dgvDoctores.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvDoctores.BackgroundColor = Color.White
        dgvDoctores.BorderStyle = BorderStyle.None

        dgvDoctores.EnableHeadersVisualStyles = False
        dgvDoctores.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        dgvDoctores.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#2C3E50")
        dgvDoctores.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvDoctores.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        dgvDoctores.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#2C3E50")

        dgvDoctores.RowsDefaultCellStyle.BackColor = Color.White
        dgvDoctores.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F2F3F4")
        dgvDoctores.RowsDefaultCellStyle.Font = New Font("Segoe UI", 9)
        dgvDoctores.RowsDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#3498DB")
        dgvDoctores.RowsDefaultCellStyle.SelectionForeColor = Color.White
        dgvDoctores.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal


        dgvDoctores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells


        If dgvDoctores.Columns.Contains("direccion") Then
            dgvDoctores.Columns("direccion").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        End If
        If dgvDoctores.Columns.Contains("correo") Then
            dgvDoctores.Columns("correo").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        End If
        If dgvDoctores.Columns.Contains("especialidad") Then
            dgvDoctores.Columns("especialidad").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        End If
    End Sub

End Class