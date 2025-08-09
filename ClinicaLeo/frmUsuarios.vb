
Imports System.Drawing
Imports System.Windows.Forms
Imports System.Data


Public Class FrmUsuarios


    Private gestorUsuariosBD As New UsuarioDAO()


    Public Sub New()

        InitializeComponent()
    End Sub

    Private Sub FrmUsuarios_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Configuración inicial del formulario
        Me.BackColor = ColorTranslator.FromHtml("#ECF0F1")
        Me.FormBorderStyle = FormBorderStyle.None ' Elimina la barra de título del formulario interno

        ' Configuración del panel de título
        If PanelTitulo IsNot Nothing Then PanelTitulo.BackColor = ColorTranslator.FromHtml("#7F8C8D") ' Color de fondo gris
        If lblTitulo IsNot Nothing Then
            lblTitulo.Text = "Gestión de Usuarios"
            lblTitulo.Font = New Font("Segoe UI", 16, FontStyle.Bold)
            lblTitulo.ForeColor = Color.White
            lblTitulo.Dock = DockStyle.Fill ' Ancla el label para que llene el panel de título
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter
        End If

        ' Configuración del panel de botones
        If PanelBotones IsNot Nothing Then
            PanelBotones.BackColor = ColorTranslator.FromHtml("#ECF0F1")
            PanelBotones.Dock = DockStyle.Top ' Ancla el panel de botones a la parte superior, debajo del panel de título
            PanelBotones.Height = 50
        End If

        ' Llamamos a un subproceso para configurar la visibilidad de los botones
        ConfigurarVisibilidadBotonesPorTipoDeUsuario()

        ' --- Estilos para los botones de la barra de acciones (iguales a los de frmPersonas) ---
        If btnNuevo IsNot Nothing Then
            btnNuevo.Font = New Font("Segoe UI", 12, FontStyle.Bold)
            btnNuevo.BackColor = ColorTranslator.FromHtml("#27AE60") ' Verde para "Nuevo"
            btnNuevo.ForeColor = Color.White
            btnNuevo.FlatStyle = FlatStyle.Flat
            btnNuevo.FlatAppearance.BorderSize = 0
            btnNuevo.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml("#229954")
            btnNuevo.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#229954")
        End If

        If btnEditar IsNot Nothing Then
            btnEditar.Font = New Font("Segoe UI", 12, FontStyle.Bold)
            btnEditar.BackColor = ColorTranslator.FromHtml("#3498DB") ' Azul para "Editar"
            btnEditar.ForeColor = Color.White
            btnEditar.FlatStyle = FlatStyle.Flat
            btnEditar.FlatAppearance.BorderSize = 0
            btnEditar.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml("#2980B9")
            btnEditar.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#2980B9")
        End If

        If btnEliminar IsNot Nothing Then
            btnEliminar.Font = New Font("Segoe UI", 12, FontStyle.Bold)
            btnEliminar.BackColor = ColorTranslator.FromHtml("#E74C3C") ' Rojo para "Eliminar"
            btnEliminar.ForeColor = Color.White
            btnEliminar.FlatStyle = FlatStyle.Flat
            btnEliminar.FlatAppearance.BorderSize = 0
            btnEliminar.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml("#C0392B")
            btnEliminar.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#C0392B")
        End If


        ' Configuración del panel de datos. Corregido el nombre a PanelDato según tu referencia.
        If PanelDato IsNot Nothing Then
            PanelDato.BackColor = ColorTranslator.FromHtml("#ECF0F1")
            PanelDato.Dock = DockStyle.Fill ' Ancla el panel de datos para que llene el espacio restante
        End If

        ' Llamamos al método para cargar los usuarios
        CargarListadoDeUsuarios()
    End Sub


    Private Sub ConfigurarVisibilidadBotonesPorTipoDeUsuario()

        If ClaseGlobal.g_tipoUsuario = "Administrador" Then
            If btnNuevo IsNot Nothing Then btnNuevo.Visible = True
            If btnEditar IsNot Nothing Then btnEditar.Visible = True
            If btnEliminar IsNot Nothing Then btnEliminar.Visible = True
        Else
            If btnNuevo IsNot Nothing Then btnNuevo.Visible = False
            If btnEditar IsNot Nothing Then btnEditar.Visible = False
            If btnEliminar IsNot Nothing Then btnEliminar.Visible = False
        End If
    End Sub


    Private Sub btnNuevo_Click(sender As Object, e As EventArgs) Handles btnNuevo.Click
        If ClaseGlobal.g_tipoUsuario <> "Administrador" Then
            MessageBox.Show("No tiene permisos para crear nuevos usuarios.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Return
        End If


        Dim formularioMantenimiento As New FrmUsuariosMantenimiento()


        Dim resultadoDialogo As DialogResult = formularioMantenimiento.ShowDialog()


        If resultadoDialogo = DialogResult.OK Then
            CargarListadoDeUsuarios()
        End If
    End Sub


    Private Sub btnEditar_Click(sender As Object, e As EventArgs) Handles btnEditar.Click
        If ClaseGlobal.g_tipoUsuario <> "Administrador" Then
            MessageBox.Show("No tiene permisos para editar usuarios.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Return
        End If

        ' Verificamos si hay una fila seleccionada en el DataGridView
        If dgvUsuarios.SelectedRows.Count > 0 Then
            ' Obtenemos el ID del usuario de la fila seleccionada
            Dim idDelUsuario As Integer = CInt(dgvUsuarios.SelectedRows(0).Cells("id").Value)

            ' Creamos una instancia del formulario de mantenimiento, pasando el ID del usuario
            Dim formularioMantenimiento As New FrmUsuariosMantenimiento(idDelUsuario)

            ' Abrimos el formulario como un diálogo modal
            Dim resultadoDialogo As DialogResult = formularioMantenimiento.ShowDialog()

            ' Si la operación de edición fue exitosa, recargamos la lista.
            If resultadoDialogo = DialogResult.OK Then
                CargarListadoDeUsuarios()
            End If
        Else
            MessageBox.Show("Por favor, seleccione un usuario de la lista para editar.", "Selección requerida", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub


    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        If ClaseGlobal.g_tipoUsuario <> "Administrador" Then
            MessageBox.Show("No tiene permisos para eliminar usuarios.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Return
        End If

        ' Verificamos si hay una fila seleccionada
        If dgvUsuarios.SelectedRows.Count > 0 Then
            ' Obtenemos el ID y nombre del usuario a eliminar
            Dim idDelUsuario As Integer = CInt(dgvUsuarios.SelectedRows(0).Cells("id").Value)
            Dim nombreDelUsuario As String = dgvUsuarios.SelectedRows(0).Cells("nombre").Value.ToString()

            ' Mostramos un mensaje de confirmación
            Dim confirmacionDeEliminacion As DialogResult = MessageBox.Show(
                $"¿Está seguro de que desea eliminar al usuario '{nombreDelUsuario}'?",
                "Confirmar Eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            )

            If confirmacionDeEliminacion = DialogResult.Yes Then
                ' *** USANDO EL DAO PARA ELIMINAR ***
                If gestorUsuariosBD.EliminarUsuario(idDelUsuario) Then
                    MessageBox.Show("Usuario eliminado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    CargarListadoDeUsuarios() ' Recargamos la lista para reflejar el cambio
                Else
                    MessageBox.Show("No se pudo eliminar el usuario. Revise los errores anteriores.", "Error al Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End If
        Else
            MessageBox.Show("Por favor, seleccione un usuario para eliminar.", "Selección requerida", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    ' Método para cargar los usuarios desde la base de datos y mostrarlos en el DataGridView
    Public Sub CargarListadoDeUsuarios()
        Try
            ' *** USANDO EL DAO PARA OBTENER LOS USUARIOS ***
            dgvUsuarios.DataSource = gestorUsuariosBD.ObtenerTodosLosUsuarios()

            ' Personalizamos el estilo del DataGridView
            AplicarEstiloADataGridView()

            ' Asegurarse de ocultar la columna ID si existe y no quieres mostrarla
            If dgvUsuarios.Columns.Contains("id") Then
                dgvUsuarios.Columns("id").Visible = False
            End If

        Catch ex As Exception
            MessageBox.Show("Error al cargar los usuarios: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Método para aplicar un estilo visual al DataGridView (igual que en frmPersonas)
    Private Sub AplicarEstiloADataGridView()
        ' Propiedades básicas
        dgvUsuarios.ReadOnly = True
        dgvUsuarios.AllowUserToAddRows = False
        dgvUsuarios.AllowUserToDeleteRows = False
        dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvUsuarios.BackgroundColor = Color.White
        dgvUsuarios.BorderStyle = BorderStyle.None

        ' Estilo de las cabeceras de las columnas
        dgvUsuarios.EnableHeadersVisualStyles = False
        dgvUsuarios.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        dgvUsuarios.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#2C3E50")
        dgvUsuarios.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvUsuarios.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        dgvUsuarios.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#2C3E50")

        ' Estilo de las filas
        dgvUsuarios.RowsDefaultCellStyle.BackColor = Color.White
        dgvUsuarios.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F2F3F4")
        dgvUsuarios.RowsDefaultCellStyle.Font = New Font("Segoe UI", 9)
        dgvUsuarios.RowsDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#3498DB")
        dgvUsuarios.RowsDefaultCellStyle.SelectionForeColor = Color.White
        dgvUsuarios.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal

        ' Ajustar automáticamente el ancho de las columnas
        dgvUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    End Sub

    Private Sub PanelDato_Paint(sender As Object, e As PaintEventArgs) Handles PanelDato.Paint

    End Sub
End Class
