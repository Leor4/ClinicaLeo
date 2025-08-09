
Imports System.Drawing
Imports System.Windows.Forms
Imports System.Data
Imports System.Text.RegularExpressions

Public Class frmDoctoresMantenimiento

    Private idDoctorAEditar As Integer = 0
    Private gestorDoctoresDAO As New DoctorDAO()
    Private gestorEspecialidadesDAO As New EspecialidadDAO()
    Private gestorUsuariosDAO As New UsuarioDAO()
    Private errorProvider1 As New ErrorProvider()
    Private toolTip1 As New ToolTip()

    ' Constructor 
    Public Sub New()
        InitializeComponent()
    End Sub

    ' Constructor 
    Public Sub New(ByVal idDelDoctor As Integer)
        InitializeComponent()
        Me.idDoctorAEditar = idDelDoctor
    End Sub

    Private Sub frmDoctoresMantenimiento_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.BackColor = ColorTranslator.FromHtml("#ECF0F1")
        Me.Size = New Size(800, 550)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False

        errorProvider1.Clear()

        ' Configuración y tooltips de los controles
        toolTip1.SetToolTip(txtIdentificacion, "Ingrese el número de identificación del doctor.")
        toolTip1.SetToolTip(txtNombreCompleto, "Ingrese el nombre completo del doctor.")
        toolTip1.SetToolTip(txtApellidos, "Ingrese los apellidos del doctor.")
        toolTip1.SetToolTip(txtDireccion, "Ingrese la dirección de residencia.")
        toolTip1.SetToolTip(txtTelefono, "Ingrese el número de teléfono.")
        toolTip1.SetToolTip(txtCorreo, "Ingrese un correo electrónico válido.")
        toolTip1.SetToolTip(dtpFechaNacimiento, "Seleccione la fecha de nacimiento del doctor.")
        toolTip1.SetToolTip(cmbSexo, "Seleccione el sexo del doctor.")
        toolTip1.SetToolTip(cmbEspecialidad, "Asocie una especialidad a este doctor.")
        toolTip1.SetToolTip(cmbUsuarioAsociado, "Asocie este doctor a un usuario del sistema (opcional).")

        CargarSexoEnComboBox()
        CargarEspecialidadesParaComboBox()
        CargarUsuariosParaComboBox()

        If idDoctorAEditar > 0 Then
            Me.Text = "Editar Doctor"
            CargarDatosDoctor()
        Else
            Me.Text = "Nuevo Doctor"
            dtpFechaNacimiento.Value = New Date(1990, 1, 1) ' Valor por defecto
            cmbUsuarioAsociado.SelectedValue = 0
            lblEdad.Text = "Edad: N/A"
        End If
    End Sub

    Private Sub CargarSexoEnComboBox()
        cmbSexo.Items.Clear()
        cmbSexo.Items.Add("Masculino")
        cmbSexo.Items.Add("Femenino")
        cmbSexo.SelectedIndex = 0
    End Sub

    Private Sub CargarEspecialidadesParaComboBox()
        Try
            Dim dtEspecialidades As DataTable = gestorEspecialidadesDAO.ObtenerTodasLasEspecialidades()

            Dim filaNula As DataRow = dtEspecialidades.NewRow()
            filaNula("id") = 0
            filaNula("descripcion") = "(Sin Especialidad)"
            dtEspecialidades.Rows.InsertAt(filaNula, 0)

            cmbEspecialidad.DataSource = dtEspecialidades
            cmbEspecialidad.DisplayMember = "descripcion"
            cmbEspecialidad.ValueMember = "id"
            cmbEspecialidad.SelectedValue = 0
        Catch ex As Exception
            MessageBox.Show("Error al cargar las especialidades: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            cmbEspecialidad.Items.Clear()
            cmbEspecialidad.Items.Add("(Error al Cargar)")
            cmbEspecialidad.SelectedIndex = 0
            cmbEspecialidad.Enabled = False
        End Try
    End Sub

    Private Sub CargarUsuariosParaComboBox()
        Try
            Dim dtUsuarios As DataTable = gestorUsuariosDAO.ObtenerTodosLosUsuarios()

            Dim filaNula As DataRow = dtUsuarios.NewRow()
            filaNula("id") = 0
            filaNula("nombre") = "(Ningún Usuario Asociado)"
            dtUsuarios.Rows.InsertAt(filaNula, 0)

            cmbUsuarioAsociado.DataSource = dtUsuarios
            cmbUsuarioAsociado.DisplayMember = "nombre"
            cmbUsuarioAsociado.ValueMember = "id"
            cmbUsuarioAsociado.SelectedValue = 0
        Catch ex As Exception
            MessageBox.Show("Error al cargar usuarios para asociación: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            cmbUsuarioAsociado.Items.Clear()
            cmbUsuarioAsociado.Items.Add("(Error al Cargar Usuarios)")
            cmbUsuarioAsociado.SelectedIndex = 0
            cmbUsuarioAsociado.Enabled = False
        End Try
    End Sub

    Private Sub CargarDatosDoctor()
        Try
            Dim doctorCargado As Doctor = gestorDoctoresDAO.ObtenerDoctorPorId(idDoctorAEditar)

            If doctorCargado IsNot Nothing Then
                txtIdentificacion.Text = doctorCargado.identificacion
                txtNombreCompleto.Text = doctorCargado.nombre_completo
                txtApellidos.Text = doctorCargado.apellidos
                txtDireccion.Text = doctorCargado.direccion
                txtTelefono.Text = doctorCargado.telefono
                txtCorreo.Text = doctorCargado.correo
                dtpFechaNacimiento.Value = doctorCargado.FechaNacimiento
                cmbSexo.SelectedItem = doctorCargado.sexo

                If doctorCargado.especialidad_id.HasValue Then
                    cmbEspecialidad.SelectedValue = doctorCargado.especialidad_id.Value
                Else
                    cmbEspecialidad.SelectedValue = 0
                End If

                If doctorCargado.usuarios_id.HasValue Then
                    cmbUsuarioAsociado.SelectedValue = doctorCargado.usuarios_id.Value
                Else
                    cmbUsuarioAsociado.SelectedValue = 0
                End If
            Else
                MessageBox.Show("No se encontró el doctor con el ID especificado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.Close()
            End If
        Catch ex As Exception
            MessageBox.Show("Ocurrió un error al cargar los datos del doctor: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.Close()
        End Try
    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        errorProvider1.Clear()

        If Not ValidarCampos() Then
            MessageBox.Show("Por favor, corrija los errores de validación antes de guardar.", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If


        Dim doctorAGuardar As New Doctor()
        With doctorAGuardar
            If idDoctorAEditar > 0 Then .Id = idDoctorAEditar
            .identificacion = txtIdentificacion.Text.Trim()
            .nombre_completo = txtNombreCompleto.Text.Trim()
            .apellidos = txtApellidos.Text.Trim()
            .direccion = txtDireccion.Text.Trim()
            .telefono = txtTelefono.Text.Trim()
            .correo = txtCorreo.Text.Trim()
            .edad = CInt(lblEdad.Text.Replace("Edad: ", ""))
            .sexo = cmbSexo.SelectedItem.ToString()
            .FechaNacimiento = dtpFechaNacimiento.Value

            If cmbEspecialidad.SelectedValue IsNot Nothing AndAlso CInt(cmbEspecialidad.SelectedValue) > 0 Then
                .especialidad_id = CInt(cmbEspecialidad.SelectedValue)
            Else
                .especialidad_id = Nothing
            End If

            If cmbUsuarioAsociado.SelectedValue IsNot Nothing AndAlso CInt(cmbUsuarioAsociado.SelectedValue) > 0 Then
                .usuarios_id = CInt(cmbUsuarioAsociado.SelectedValue)
            Else
                .usuarios_id = Nothing
            End If
        End With

        ' Llamar al método del DAO
        Dim resultado As Boolean
        If idDoctorAEditar > 0 Then
            resultado = gestorDoctoresDAO.ActualizarDoctor(doctorAGuardar)
        Else
            Dim newId As Integer = gestorDoctoresDAO.AgregarDoctor(doctorAGuardar)
            resultado = (newId > 0)
        End If

        If resultado Then
            MessageBox.Show("Doctor guardado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Else
            MessageBox.Show("No se pudo guardar el doctor. Revise los errores.", "Error al Guardar", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.DialogResult = DialogResult.Cancel
        End If
    End Sub

    Private Sub btnCancelar_Click(sender As Object, e As EventArgs) Handles btnCancelar.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub


    Private Function ValidarCampos() As Boolean
        Dim isValid As Boolean = True
        errorProvider1.Clear()

        ' Validación de campos de texto
        If String.IsNullOrWhiteSpace(txtIdentificacion.Text) Then
            errorProvider1.SetError(txtIdentificacion, "Este campo es obligatorio.")
            isValid = False
        ElseIf Not Regex.IsMatch(txtIdentificacion.Text, "^\d+$") Then
            errorProvider1.SetError(txtIdentificacion, "La identificación debe contener solo números.")
            isValid = False
        End If

        If String.IsNullOrWhiteSpace(txtNombreCompleto.Text) Then
            errorProvider1.SetError(txtNombreCompleto, "Este campo es obligatorio.")
            isValid = False
        ElseIf Not Regex.IsMatch(txtNombreCompleto.Text, "^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$") Then
            errorProvider1.SetError(txtNombreCompleto, "El nombre debe contener solo letras.")
            isValid = False
        End If

        If String.IsNullOrWhiteSpace(txtApellidos.Text) Then
            errorProvider1.SetError(txtApellidos, "Este campo es obligatorio.")
            isValid = False
        ElseIf Not Regex.IsMatch(txtApellidos.Text, "^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$") Then
            errorProvider1.SetError(txtApellidos, "Los apellidos deben contener solo letras.")
            isValid = False
        End If

        If String.IsNullOrWhiteSpace(txtDireccion.Text) Then
            errorProvider1.SetError(txtDireccion, "Este campo es obligatorio.")
            isValid = False
        End If

        If String.IsNullOrWhiteSpace(txtTelefono.Text) Then
            errorProvider1.SetError(txtTelefono, "Este campo es obligatorio.")
            isValid = False
        ElseIf Not Regex.IsMatch(txtTelefono.Text, "^\d+$") Then
            errorProvider1.SetError(txtTelefono, "El teléfono debe contener solo números.")
            isValid = False
        End If

        If String.IsNullOrWhiteSpace(txtCorreo.Text) Then
            errorProvider1.SetError(txtCorreo, "Este campo es obligatorio.")
            isValid = False
        ElseIf Not IsValidEmail(txtCorreo.Text) Then
            errorProvider1.SetError(txtCorreo, "El formato del correo electrónico no es válido.")
            isValid = False
        End If

        ' Validación de ComboBox
        If cmbSexo.SelectedIndex = -1 Then
            errorProvider1.SetError(cmbSexo, "Debe seleccionar un sexo.")
            isValid = False
        End If

        If cmbEspecialidad.SelectedValue Is Nothing OrElse CInt(cmbEspecialidad.SelectedValue) <= 0 Then
            errorProvider1.SetError(cmbEspecialidad, "Debe seleccionar una especialidad para el doctor.")
            isValid = False
        End If

        ' Validación de la edad
        Dim edadCalculada As Integer = Date.Today.Year - dtpFechaNacimiento.Value.Year
        If edadCalculada < 18 OrElse edadCalculada > 100 Then
            errorProvider1.SetError(dtpFechaNacimiento, "La edad del doctor debe ser entre 18 y 100 años.")
            isValid = False
        End If

        Return isValid
    End Function

    Private Sub dtpFechaNacimiento_ValueChanged(sender As Object, e As EventArgs) Handles dtpFechaNacimiento.ValueChanged
        CalcularEdad()
    End Sub

    Private Sub CalcularEdad()
        Dim fechaNacimiento As Date = dtpFechaNacimiento.Value
        Dim hoy As Date = Date.Today
        Dim edad As Integer = hoy.Year - fechaNacimiento.Year
        If fechaNacimiento > hoy.AddYears(-edad) Then
            edad -= 1
        End If
        lblEdad.Text = "Edad: " & edad.ToString()
    End Sub

    Private Function IsValidEmail(email As String) As Boolean
        Try
            Dim addr As New System.Net.Mail.MailAddress(email)
            Return addr.Address = email
        Catch
            Return False
        End Try
    End Function

End Class