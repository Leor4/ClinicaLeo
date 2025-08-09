Imports MySql.Data.MySqlClient
Imports System.Windows.Forms
Imports System.Drawing

Public Class FrmLogin

    Private gestorUsuarioDAO As New UsuarioDAO()
    Private WithEvents sugerenciaHerramientas As New ToolTip() ' Para los mensajes de ayuda al pasar el mouse

    ' constructor 
    Public Sub New()

        InitializeComponent()


        sugerenciaHerramientas.AutoPopDelay = 5000 ' Duración del mensaje (5 segundos)
        sugerenciaHerramientas.InitialDelay = 500  ' Retraso antes de que aparezca (0.5 segundos)
        sugerenciaHerramientas.ReshowDelay = 500    ' Retraso para reaparecer
        sugerenciaHerramientas.IsBalloon = True     ' Estilo de globo para el sugerenciaHerramientas
        sugerenciaHerramientas.ShowAlways = True    ' Mostrar siempre el sugerenciaHerramientas
    End Sub

    Private Sub FrmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Configuración inicial del formulario y los controles
        Me.StartPosition = FormStartPosition.CenterScreen ' Centrar el formulario al cargar
        Me.BackColor = ColorTranslator.FromHtml("#ECF0F1") ' Gris muy claro para el fondo

        ' Configuración del Panel principal
        If Panel1 IsNot Nothing Then ' Se mantiene 'Panel1' (nombre del control)
            Panel1.BackColor = Color.White
            Panel1.BorderStyle = BorderStyle.FixedSingle
            Panel1.Size = New Size(450, 400)
            ' Centramos el panel en el formulario
            Panel1.Location = New Point((Me.Width - Panel1.Width) / 2, (Me.Height - Panel1.Height) / 2)
        End If

        ' Estilos para el título de bienvenida
        If lblTitulo IsNot Nothing Then
            lblTitulo.Text = "Bienvenido"
            lblTitulo.Font = New Font("Segoe UI", 24, FontStyle.Bold)
            lblTitulo.ForeColor = ColorTranslator.FromHtml("#2C3E50") ' Azul marino oscuro
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter
        End If

        ' Estilos para las etiquetas de usuario y contraseña
        If lblUsuario IsNot Nothing Then
            lblUsuario.Text = "Usuario:"
            lblUsuario.Font = New Font("Segoe UI", 12, FontStyle.Regular)
            lblUsuario.ForeColor = ColorTranslator.FromHtml("#2C3E50")
        End If

        If lblPassword IsNot Nothing Then
            lblPassword.Text = "Contraseña:"
            lblPassword.Font = New Font("Segoe UI", 12, FontStyle.Regular)
            lblPassword.ForeColor = ColorTranslator.FromHtml("#2C3E50")
        End If

        ' Estilos para los campos de texto
        If txtUsuario IsNot Nothing Then
            txtUsuario.Font = New Font("Segoe UI", 12, FontStyle.Regular)
            txtUsuario.BorderStyle = BorderStyle.FixedSingle
            txtUsuario.CharacterCasing = CharacterCasing.Lower
            sugerenciaHerramientas.SetToolTip(txtUsuario, "Ingrese su nombre de usuario registrado.")
        End If

        If txtPassword IsNot Nothing Then
            txtPassword.Font = New Font("Segoe UI", 12, FontStyle.Regular)
            txtPassword.BorderStyle = BorderStyle.FixedSingle
            txtPassword.PasswordChar = "*"c ' Oculta la contraseña con asteriscos
            sugerenciaHerramientas.SetToolTip(txtPassword, "Ingrese su contraseña.")
        End If

        ' Estilos para el botón de Ingresar
        If btnIngresar IsNot Nothing Then
            btnIngresar.Text = "Ingresar"
            btnIngresar.Font = New Font("Segoe UI", 14, FontStyle.Bold)
            btnIngresar.BackColor = ColorTranslator.FromHtml("#3498DB") ' Azul claro
            btnIngresar.ForeColor = Color.White
            btnIngresar.FlatStyle = FlatStyle.Flat
            btnIngresar.FlatAppearance.BorderSize = 0
            btnIngresar.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml("#2980B9") ' Oscurece el color al presionar
            btnIngresar.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#2980B9") ' Oscurece el color al pasar el mouse
            btnIngresar.Enabled = False ' Deshabilitar al inicio hasta que los campos tengan contenido
        End If

        ' Estilos para el botón de Salir (añadido para que coincida con el formato)
        If btnSalir IsNot Nothing Then
            btnSalir.Text = "Salir"
            btnSalir.Font = New Font("Segoe UI", 14, FontStyle.Bold)
            btnSalir.BackColor = ColorTranslator.FromHtml("#E74C3C") ' Rojo para indicar salir
            btnSalir.ForeColor = Color.White
            btnSalir.FlatStyle = FlatStyle.Flat
            btnSalir.FlatAppearance.BorderSize = 0
            btnSalir.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml("#C0392B") ' Oscurece el color al presionar
            btnSalir.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#C0392B") ' Oscurece el color al pasar el mouse
        End If

    End Sub

    ' Método para actualizar el estado del botón "Ingresar"
    Private Sub ActualizarEstadoBotonIngresar()
        ' El botón se habilita solo si ambos campos tienen contenido
        btnIngresar.Enabled = Not String.IsNullOrWhiteSpace(txtUsuario.Text) AndAlso Not String.IsNullOrWhiteSpace(txtPassword.Text)
    End Sub

    ' Evento para habilitar/deshabilitar el botón de Ingresar
    Private Sub CamposTexto_TextChanged(sender As Object, e As EventArgs) Handles txtUsuario.TextChanged, txtPassword.TextChanged
        ActualizarEstadoBotonIngresar() ' Llamar a la función de estado del botón
    End Sub


    Private Sub btnIngresar_Click(sender As Object, e As EventArgs) Handles btnIngresar.Click
        Dim nombreDeUsuario As String = txtUsuario.Text.Trim()
        Dim contrasenaDeUsuario As String = txtPassword.Text.Trim()

        ' Validación básica de campos vacíos
        If String.IsNullOrWhiteSpace(nombreDeUsuario) OrElse String.IsNullOrWhiteSpace(contrasenaDeUsuario) Then
            MessageBox.Show("Por favor, ingrese su nombre de usuario y contraseña.", "Campos Vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            ' Delega la validación y obtención del tipo de usuario al DAO
            Dim tipoDeUsuarioObtenido As String = gestorUsuarioDAO.ValidarCredencialesYObtenerTipoUsuario(nombreDeUsuario, contrasenaDeUsuario) ' Renombrado: variable local

            If Not String.IsNullOrEmpty(tipoDeUsuarioObtenido) Then

                ClaseGlobal.g_tipoUsuario = tipoDeUsuarioObtenido

                MessageBox.Show($"¡Bienvenido, {nombreDeUsuario}! Has iniciado sesión como {ClaseGlobal.g_tipoUsuario}.", "Inicio de Sesión Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information)

                Me.Hide()
                Dim panelControl As New frmDashboard(Me)
                panelControl.Show()
            Else
                ' Autenticación fallida
                MessageBox.Show("Usuario o contraseña incorrectos.", "Error de Autenticación", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtPassword.Clear()
                txtUsuario.Focus()
            End If

        Catch ex As Exception

            MessageBox.Show("Ocurrió un error inesperado al intentar iniciar sesión: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click

        Dim resultado As DialogResult = MessageBox.Show("¿Desea salir del programa?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If resultado = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub
End Class
