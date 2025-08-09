
Imports System.Drawing
Imports System.Windows.Forms
Imports System.Data
Imports MySql.Data.MySqlClient

Public Class FrmUsuariosMantenimiento


    Private gestorUsuariosBD As New UsuarioDAO()

    Private _idDeUsuario As Integer = 0


    Private errorProvider1 As New ErrorProvider()
    Private toolTip1 As New ToolTip()


    Public Sub New()
        InitializeComponent()

    End Sub

    ' Constructor 
    Public Sub New(ByVal idDelUsuario As Integer)
        InitializeComponent()
        Me._idDeUsuario = idDelUsuario
    End Sub

    Private Sub FrmUsuariosMantenimiento_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.BackColor = ColorTranslator.FromHtml("#ECF0F1")
        Me.Size = New Size(400, 350)
        Me.StartPosition = FormStartPosition.CenterScreen

        ' Limpiar cualquier error previo del ErrorProvider
        errorProvider1.Clear()

        ' Configuración de ErrorProvider
        errorProvider1.BlinkStyle = ErrorBlinkStyle.NeverBlink

        ' Configuración de ToolTips para guiar al usuario
        toolTip1.SetToolTip(txtNombre, "Ingrese el nombre de usuario.")
        toolTip1.SetToolTip(txtCorreo, "Ingrese una dirección de correo electrónico válida.")
        toolTip1.SetToolTip(txtPassword, "Ingrese la contraseña. Es obligatoria para nuevos usuarios.")
        toolTip1.SetToolTip(cmbTipoUsuario, "Seleccione el tipo de usuario (rol).")


        LlenarTiposDeUsuarioEnCombo()


        txtPassword.PasswordChar = "*"


        If _idDeUsuario > 0 Then ' 
            Me.Text = "Editar Usuario"
            CargarDatosDeUsuario()
        Else
            Me.Text = "Nuevo Usuario"

            txtPassword.Clear()
        End If
    End Sub


    Private Sub LlenarTiposDeUsuarioEnCombo()
        cmbTipoUsuario.Items.Clear()
        cmbTipoUsuario.Items.Add("Administrador")
        cmbTipoUsuario.Items.Add("Doctor")
        cmbTipoUsuario.Items.Add("Recepcionista")
        cmbTipoUsuario.SelectedIndex = 0
    End Sub


    Private Sub CargarDatosDeUsuario()

        Dim filaDatosUsuario As DataRow = gestorUsuariosBD.ObtenerUsuarioPorId(_idDeUsuario)

        If filaDatosUsuario IsNot Nothing Then
            txtNombre.Text = filaDatosUsuario("nombre").ToString()
            txtCorreo.Text = filaDatosUsuario("correo").ToString()

            If cmbTipoUsuario.Items.Contains(filaDatosUsuario("tipo_usuario").ToString()) Then
                cmbTipoUsuario.SelectedItem = filaDatosUsuario("tipo_usuario").ToString()
            End If

            txtPassword.Clear()
        Else
            MessageBox.Show("No se encontraron los datos del usuario para editar.", "Error de Carga", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.Close()
        End If
    End Sub


    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click


        errorProvider1.Clear()


        Dim isValid As Boolean = True

        If String.IsNullOrWhiteSpace(txtNombre.Text) Then
            errorProvider1.SetError(txtNombre, "El Nombre de usuario es obligatorio.")
            isValid = False
        End If

        If String.IsNullOrWhiteSpace(txtCorreo.Text) Then
            errorProvider1.SetError(txtCorreo, "El Correo electrónico es obligatorio.")
            isValid = False
        ElseIf Not IsValidEmail(txtCorreo.Text.Trim()) Then
            errorProvider1.SetError(txtCorreo, "El formato del correo electrónico no es válido.")
            isValid = False
        End If

        If cmbTipoUsuario.SelectedItem Is Nothing Then
            errorProvider1.SetError(cmbTipoUsuario, "Debe seleccionar un tipo de usuario.")
            isValid = False
        End If


        If _idDeUsuario = 0 AndAlso String.IsNullOrWhiteSpace(txtPassword.Text) Then ' Uso de _idDeUsuario
            errorProvider1.SetError(txtPassword, "Para un nuevo usuario, la contraseña es obligatoria.")
            isValid = False
        End If


        If Not isValid Then
            Return
        End If


        Dim nombreDeUsuario As String = txtNombre.Text.Trim()
        Dim contrasenaEnTextoPlano As String = txtPassword.Text.Trim()
        Dim correoElectronico As String = txtCorreo.Text.Trim()
        Dim tipoDeUsuarioSeleccionado As String = cmbTipoUsuario.SelectedItem.ToString()

        Dim fueOperacionExitosa As Boolean = False

        If _idDeUsuario = 0 Then

            fueOperacionExitosa = gestorUsuariosBD.AgregarUsuario(nombreDeUsuario, contrasenaEnTextoPlano, correoElectronico, tipoDeUsuarioSeleccionado)
        Else

            fueOperacionExitosa = gestorUsuariosBD.ActualizarUsuario(_idDeUsuario, nombreDeUsuario, contrasenaEnTextoPlano, correoElectronico, tipoDeUsuarioSeleccionado)
        End If

        If fueOperacionExitosa Then
            MessageBox.Show("Usuario guardado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Else

            MessageBox.Show("No se pudo guardar el usuario. Revise los errores.", "Error de Guardado", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub


    Private Function IsValidEmail(email As String) As Boolean
        Try
            Dim addr As New System.Net.Mail.MailAddress(email)
            Return addr.Address = email
        Catch
            Return False
        End Try
    End Function


    Private Sub btnCancelar_Click(sender As Object, e As EventArgs) Handles btnCancelar.Click

        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

End Class
