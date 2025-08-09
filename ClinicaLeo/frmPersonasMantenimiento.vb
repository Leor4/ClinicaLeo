
Imports System.Drawing
Imports System.Windows.Forms
Imports System.Data

Public Class frmPersonasMantenimiento

    Private idPersonaAEditar As Integer = 0
    Private gestorPersonasDAO As New PersonaDAO()
    Private gestorUsuariosDAO As New UsuarioDAO()
    Private errorProvider1 As New ErrorProvider()
    Private toolTip1 As New ToolTip()

    Public Sub New()
        InitializeComponent()
    End Sub

    Public Sub New(ByVal idDeLaPersona As Integer)
        InitializeComponent()
        Me.idPersonaAEditar = idDeLaPersona
    End Sub

    Private Sub frmPersonasMantenimiento_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.BackColor = ColorTranslator.FromHtml("#ECF0F1")
        Me.Size = New Size(800, 550)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False

        errorProvider1.Clear()

        ' Configuración y tooltips de los controles
        toolTip1.SetToolTip(txtIdentificacion, "Ingrese el número de identificación.")
        toolTip1.SetToolTip(txtNombreCompleto, "Ingrese el nombre completo de la persona.")
        toolTip1.SetToolTip(txtApellidos, "Ingrese los apellidos de la persona.")
        toolTip1.SetToolTip(txtDireccion, "Ingrese la dirección completa.")
        toolTip1.SetToolTip(txtTelefono, "Ingrese el número de teléfono.")
        toolTip1.SetToolTip(txtCorreo, "Ingrese un correo electrónico válido.")
        toolTip1.SetToolTip(dtpFechaNacimiento, "Seleccione la fecha de nacimiento.")
        toolTip1.SetToolTip(cmbSexo, "Seleccione el sexo.")
        toolTip1.SetToolTip(txtTipoDeSangre, "Ingrese el tipo de sangre de la persona.")
        toolTip1.SetToolTip(txtContactoEmergencia, "Ingrese el nombre y teléfono de un contacto de emergencia.")
        toolTip1.SetToolTip(cmbTipoUsuario, "Asocie esta persona a un tipo de usuario del sistema.") ' Nombre de control actualizado

        CargarSexoEnComboBox()
        CargarTiposDeUsuarioParaComboBox() ' Función para cargar tipos fijos

        If idPersonaAEditar > 0 Then
            Me.Text = "Editar Persona"
            CargarDatosPersona()
        Else
            Me.Text = "Nueva Persona"
            dtpFechaNacimiento.Value = New Date(1990, 1, 1)

            lblEdad.Text = "Edad: N/A"
        End If
    End Sub

    Private Sub CargarSexoEnComboBox()
        cmbSexo.Items.Clear()
        cmbSexo.Items.Add("Masculino")
        cmbSexo.Items.Add("Femenino")
        cmbSexo.SelectedIndex = 0
    End Sub

    Private Sub CargarTiposDeUsuarioParaComboBox()
        cmbTipoUsuario.Items.Clear()
        cmbTipoUsuario.Items.Add("Administrador")
        cmbTipoUsuario.Items.Add("Doctor")
        cmbTipoUsuario.Items.Add("Paciente")
        cmbTipoUsuario.SelectedIndex = 0
    End Sub

    Private Sub CargarDatosPersona()
        Try
            Dim personaCargada As Persona = gestorPersonasDAO.ObtenerPersonaPorId(idPersonaAEditar)

            If personaCargada IsNot Nothing Then
                txtIdentificacion.Text = personaCargada.Identificacion
                txtNombreCompleto.Text = personaCargada.NombreCompleto
                txtApellidos.Text = personaCargada.Apellidos
                txtDireccion.Text = personaCargada.Direccion
                txtTelefono.Text = personaCargada.Telefono
                txtCorreo.Text = personaCargada.Correo
                dtpFechaNacimiento.Value = personaCargada.FechaNacimiento
                cmbSexo.SelectedItem = personaCargada.Sexo
                txtTipoDeSangre.Text = personaCargada.TipoSangre
                txtContactoEmergencia.Text = personaCargada.ContactoEmergencia


                If Not String.IsNullOrEmpty(personaCargada.TipoUsuario) Then
                    cmbTipoUsuario.SelectedItem = personaCargada.TipoUsuario
                End If

                CalcularEdad()
            Else
                MessageBox.Show("No se encontró la persona con el ID especificado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.Close()
            End If
        Catch ex As Exception
            MessageBox.Show("Ocurrió un error al cargar los datos de la persona: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.Close()
        End Try
    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        errorProvider1.Clear()

        'Lógica de validación de campos 
        Dim isValid As Boolean = True

        ' Validaciones de campos obligatorios
        If String.IsNullOrWhiteSpace(txtIdentificacion.Text) OrElse
           String.IsNullOrWhiteSpace(txtNombreCompleto.Text) OrElse
           String.IsNullOrWhiteSpace(txtApellidos.Text) OrElse
           String.IsNullOrWhiteSpace(txtDireccion.Text) OrElse
           String.IsNullOrWhiteSpace(txtTelefono.Text) OrElse
           String.IsNullOrWhiteSpace(txtCorreo.Text) OrElse
           String.IsNullOrWhiteSpace(txtTipoDeSangre.Text) OrElse
           String.IsNullOrWhiteSpace(txtContactoEmergencia.Text) Then

            MessageBox.Show("Faltan campos obligatorios por llenar. Por favor, complete la información necesaria.", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Error)
            isValid = False
        End If

        ' Validaciones de formato (números y letras)
        If Not EsSoloNumeros(txtIdentificacion.Text) Then
            errorProvider1.SetError(txtIdentificacion, "La identificación debe contener solo números.")
            isValid = False
        End If

        If Not EsSoloNumeros(txtTelefono.Text) Then
            errorProvider1.SetError(txtTelefono, "El teléfono debe contener solo números.")
            isValid = False
        End If

        If Not EsSoloTexto(txtNombreCompleto.Text) Then
            errorProvider1.SetError(txtNombreCompleto, "El nombre debe contener solo letras.")
            isValid = False
        End If

        If Not EsSoloTexto(txtApellidos.Text) Then
            errorProvider1.SetError(txtApellidos, "Los apellidos deben contener solo letras.")
            isValid = False
        End If

        If Not String.IsNullOrWhiteSpace(txtCorreo.Text) AndAlso Not IsValidEmail(txtCorreo.Text) Then
            errorProvider1.SetError(txtCorreo, "El formato del correo electrónico no es válido.")
            isValid = False
        End If

        If Not isValid Then
            Return
        End If
        'Fin de la lógica de validación 

        ' Crear el objeto Persona
        Dim personaAGuardar As New Persona()
        With personaAGuardar
            If idPersonaAEditar > 0 Then .Id = idPersonaAEditar
            .Identificacion = txtIdentificacion.Text.Trim()
            .NombreCompleto = txtNombreCompleto.Text.Trim()
            .Apellidos = txtApellidos.Text.Trim()
            .Direccion = txtDireccion.Text.Trim()
            .Telefono = txtTelefono.Text.Trim()
            .Correo = txtCorreo.Text.Trim()
            .Edad = CInt(lblEdad.Text.Replace("Edad: ", ""))
            .Sexo = cmbSexo.SelectedItem.ToString()
            .FechaNacimiento = dtpFechaNacimiento.Value
            .TipoSangre = txtTipoDeSangre.Text.Trim()
            .ContactoEmergencia = txtContactoEmergencia.Text.Trim()

            ' Se asigna el valor seleccionado del ComboBox directamente a la propiedad TipoUsuario
            .TipoUsuario = cmbTipoUsuario.SelectedItem.ToString()
        End With

        ' Llamar al método del DAO
        Dim resultado As Boolean
        If idPersonaAEditar > 0 Then
            resultado = gestorPersonasDAO.ActualizarPersona(personaAGuardar)
        Else
            Dim newId As Integer = gestorPersonasDAO.AgregarPersona(personaAGuardar)
            resultado = (newId > 0)
        End If

        If resultado Then
            MessageBox.Show("Persona guardada exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Else
            MessageBox.Show("No se pudo guardar la persona. Revise los errores.", "Error al Guardar", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.DialogResult = DialogResult.Cancel
        End If
    End Sub

    Private Sub btnCancelar_Click(sender As Object, e As EventArgs) Handles btnCancelar.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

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

    'Funciones de validación

    Private Function IsValidEmail(email As String) As Boolean
        Try
            Dim addr As New System.Net.Mail.MailAddress(email)
            Return addr.Address = email
        Catch
            Return False
        End Try
    End Function

    Private Function EsSoloNumeros(texto As String) As Boolean
        Return System.Text.RegularExpressions.Regex.IsMatch(texto, "^\d+$")
    End Function

    Private Function EsSoloTexto(texto As String) As Boolean
        Return System.Text.RegularExpressions.Regex.IsMatch(texto, "^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$")
    End Function

End Class