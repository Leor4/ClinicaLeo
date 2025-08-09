

Imports System.Drawing
Imports System.Windows.Forms

Public Class frmDashboard

	' Variable para guardar la referencia al formulario de login
	Private _parentForm As FrmLogin

	' Constructor que recibe el formulario de login como parámetro
	Public Sub New(ByVal parentForm As FrmLogin)

		InitializeComponent()
		' Guarda la referencia al formulario de login
		_parentForm = parentForm
	End Sub

	Private Sub frmDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load

		' Configuración inicial del formulario
		Me.WindowState = FormWindowState.Maximized
		Me.BackColor = ColorTranslator.FromHtml("#ECF0F1") ' Color de fondo claro
		Me.FormBorderStyle = FormBorderStyle.None ' Elimina la barra de título

		' Configuración del Panel de menú lateral
		PanelMenu.BackColor = ColorTranslator.FromHtml("#2C3E50") ' Azul marino oscuro
		PanelMenu.Width = 250 ' Ancho fijo del menú
		PanelMenu.Dock = DockStyle.Left ' Ancla el panel a la izquierda

		' Configuración del Panel de contenido principal
		PanelContenido.BackColor = ColorTranslator.FromHtml("#ECF0F1") ' Color de fondo claro
		PanelContenido.Dock = DockStyle.Fill ' Llena el espacio restante

		' Configuración del título del menú
		If lblTituloMenu IsNot Nothing Then
			lblTituloMenu.Text = "Dashboard Clínica LEO"
			lblTituloMenu.Font = New Font("Segoe UI", 16, FontStyle.Bold)
			lblTituloMenu.ForeColor = Color.White
			lblTituloMenu.TextAlign = ContentAlignment.MiddleCenter
			lblTituloMenu.Dock = DockStyle.Bottom
			lblTituloMenu.Height = 60
		End If


		Dim listaBotones As Button() = {btnUsuarios, btnPersonas, btnDoctores, btnEspecialidades, btnTratamientos, btnConsultas, btnReporte, btnCerrarSesion}
		Dim colorBase As Color = ColorTranslator.FromHtml("#2C3E50")
		Dim colorAlPasarMouse As Color = ColorTranslator.FromHtml("#34495E")

		For Each boton As Button In listaBotones
			If boton IsNot Nothing Then
				boton.BackColor = colorBase
				boton.ForeColor = Color.White
				boton.Font = New Font("Segoe UI", 12, FontStyle.Bold)
				boton.FlatStyle = FlatStyle.Flat
				boton.FlatAppearance.BorderSize = 0
				boton.Dock = DockStyle.Top
				boton.Height = 50


				AddHandler boton.MouseEnter, Sub(objetoSender, eventoArgs)
												 CType(objetoSender, Button).BackColor = colorAlPasarMouse
											 End Sub
				AddHandler boton.MouseLeave, Sub(objetoSender, eventoArgs)
												 CType(objetoSender, Button).BackColor = colorBase
											 End Sub
			End If
		Next


		If lblTituloMenu IsNot Nothing Then lblTituloMenu.BringToFront()
		If btnUsuarios IsNot Nothing Then btnUsuarios.BringToFront()
		If btnPersonas IsNot Nothing Then btnPersonas.BringToFront()
		If btnDoctores IsNot Nothing Then btnDoctores.BringToFront()
		If btnEspecialidades IsNot Nothing Then btnEspecialidades.BringToFront()
		If btnTratamientos IsNot Nothing Then btnTratamientos.BringToFront()
		If btnConsultas IsNot Nothing Then btnConsultas.BringToFront()
		If btnReporte IsNot Nothing Then btnReporte.BringToFront()
		If btnCerrarSesion IsNot Nothing Then btnCerrarSesion.BringToFront()
	End Sub


	' Muestra un formulario hijo dentro del PanelContenido y lo configura.
	' Cierra cualquier formulario previo en el panel.

	Private Sub MostrarFormularioEnPanel(ByVal formularioHijo As Form)
		' Disponer del formulario anterior si existe
		If PanelContenido IsNot Nothing AndAlso PanelContenido.Controls.Count > 0 Then
			Dim formularioActual As Form = TryCast(PanelContenido.Controls(0), Form)
			If formularioActual IsNot Nothing Then
				formularioActual.Close()
				formularioActual.Dispose()
			End If
			PanelContenido.Controls.Clear()
		End If

		If PanelContenido IsNot Nothing Then
			formularioHijo.TopLevel = False
			formularioHijo.Dock = DockStyle.Fill
			PanelContenido.Controls.Add(formularioHijo)
			formularioHijo.Show()
		Else

			formularioHijo.Show()
		End If
	End Sub


	Private Sub btnUsuarios_Click(sender As Object, e As EventArgs) Handles btnUsuarios.Click
		If ClaseGlobal.g_tipoUsuario = "Administrador" Then
			MostrarFormularioEnPanel(New FrmUsuarios())
		Else
			MessageBox.Show("No tiene permisos para acceder a la gestión de usuarios.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Stop)
		End If
	End Sub

	Private Sub btnPersonas_Click(sender As Object, e As EventArgs) Handles btnPersonas.Click
		If ClaseGlobal.g_tipoUsuario = "Administrador" OrElse ClaseGlobal.g_tipoUsuario = "Recepcionista" OrElse ClaseGlobal.g_tipoUsuario = "Doctor" Then
			MostrarFormularioEnPanel(New frmPersonas())
		Else
			MessageBox.Show("No tiene permisos para acceder a la gestión de personas.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Stop)
		End If
	End Sub

	Private Sub btnDoctores_Click(sender As Object, e As EventArgs) Handles btnDoctores.Click
		If ClaseGlobal.g_tipoUsuario = "Administrador" OrElse ClaseGlobal.g_tipoUsuario = "Recepcionista" OrElse ClaseGlobal.g_tipoUsuario = "Doctor" Then
			MostrarFormularioEnPanel(New frmDoctores())
		Else
			MessageBox.Show("No tiene permisos para acceder a la gestión de doctores.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Stop)
		End If
	End Sub

	Private Sub btnEspecialidades_Click(sender As Object, e As EventArgs) Handles btnEspecialidades.Click

		If ClaseGlobal.g_tipoUsuario = "Administrador" OrElse ClaseGlobal.g_tipoUsuario = "Recepcionista" OrElse ClaseGlobal.g_tipoUsuario = "Doctor" Then

			MostrarFormularioEnPanel(New frmEspecialidades())
		Else
			MessageBox.Show("No tiene permisos para acceder a la gestión de especialidades.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Stop)
		End If
	End Sub


	Private Sub btnTratamientos_Click(sender As Object, e As EventArgs) Handles btnTratamientos.Click
		If ClaseGlobal.g_tipoUsuario = "Administrador" OrElse ClaseGlobal.g_tipoUsuario = "Recepcionista" OrElse ClaseGlobal.g_tipoUsuario = "Doctor" Then

			MostrarFormularioEnPanel(New frmTratamiento())
		Else
			MessageBox.Show("No tiene permisos para acceder a la gestión de tratamientos.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Stop)
		End If
	End Sub


	Private Sub btnConsultas_Click(sender As Object, e As EventArgs) Handles btnConsultas.Click
		If ClaseGlobal.g_tipoUsuario = "Administrador" OrElse ClaseGlobal.g_tipoUsuario = "Recepcionista" OrElse ClaseGlobal.g_tipoUsuario = "Doctor" Then

			MostrarFormularioEnPanel(New frmConsultas())
		Else
			MessageBox.Show("No tiene permisos para acceder a la gestión de consultas.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Stop)
		End If
	End Sub


	Private Sub btnReporte_Click(sender As Object, e As EventArgs) Handles btnReporte.Click

		Dim reporteForm As New frmReporteConsultas()
		reporteForm.ShowDialog()
	End Sub


	Private Sub btnCerrarSesion_Click(sender As Object, e As EventArgs) Handles btnCerrarSesion.Click
		Dim resultado As DialogResult = MessageBox.Show("¿Desea cerrar la sesión y volver a la pantalla de inicio?", "Cerrar Sesión", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

		If resultado = DialogResult.Yes Then

			_parentForm.Show()

			_parentForm.txtUsuario.Clear()
			_parentForm.txtPassword.Clear()
			_parentForm.txtUsuario.Focus()


			Me.Close()
		End If
	End Sub
End Class
