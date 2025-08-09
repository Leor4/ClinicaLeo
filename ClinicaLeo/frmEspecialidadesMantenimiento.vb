
Imports System.Drawing
Imports System.Windows.Forms
Imports System.Data

Public Class frmEspecialidadesMantenimiento

    Private idEspecialidadAEditar As Integer = 0
    Private gestorEspecialidadesDAO As New EspecialidadDAO()
    Private errorProvider1 As New ErrorProvider()
    Private toolTip1 As New ToolTip()

    ' Constructor 
    Public Sub New()
        InitializeComponent()
    End Sub

    ' Constructor 
    Public Sub New(ByVal idDeLaEspecialidad As Integer)
        InitializeComponent()
        Me.idEspecialidadAEditar = idDeLaEspecialidad
    End Sub

    Private Sub frmEspecialidadesMantenimiento_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Configuración estética del formulario
        Me.BackColor = ColorTranslator.FromHtml("#ECF0F1")
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False

        errorProvider1.Clear()

        ' Configuración y tooltips de los controles
        toolTip1.SetToolTip(txtDescripcion, "Ingrese el nombre de la especialidad (ej. Cardiología).")

        If idEspecialidadAEditar > 0 Then
            Me.Text = "Editar Especialidad"
            CargarDatosEspecialidad()
        Else
            Me.Text = "Nueva Especialidad"
        End If
    End Sub


    Private Sub CargarDatosEspecialidad()
        Try
            Dim especialidadCargada As Especialidad = gestorEspecialidadesDAO.ObtenerEspecialidadPorId(idEspecialidadAEditar)

            If especialidadCargada IsNot Nothing Then
                txtDescripcion.Text = especialidadCargada.Descripcion
            Else
                MessageBox.Show("No se encontró la especialidad con el ID especificado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.Close()
            End If
        Catch ex As Exception
            MessageBox.Show("Ocurrió un error al cargar los datos de la especialidad: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.Close()
        End Try
    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        errorProvider1.Clear()


        If Not ValidarCampos() Then
            MessageBox.Show("Por favor, corrija los errores de validación antes de guardar.", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If


        Dim especialidadAGuardar As New Especialidad()
        With especialidadAGuardar
            If idEspecialidadAEditar > 0 Then .Id = idEspecialidadAEditar
            .Descripcion = txtDescripcion.Text.Trim()
        End With

        ' Llamar al método del DAO
        Dim resultado As Boolean = False
        If idEspecialidadAEditar > 0 Then
            resultado = gestorEspecialidadesDAO.ActualizarEspecialidad(especialidadAGuardar)
        Else
            ' El método AgregarEspecialidad ya devuelve un booleano para indicar éxito o fracaso.
            resultado = gestorEspecialidadesDAO.AgregarEspecialidad(especialidadAGuardar)
        End If

        If resultado Then
            MessageBox.Show("Especialidad guardada exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Else
            MessageBox.Show("No se pudo guardar la especialidad. Revise los errores.", "Error al Guardar", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.DialogResult = DialogResult.Cancel
        End If
    End Sub

    Private Sub btnCancelar_Click(sender As Object, e As EventArgs) Handles btnCancelar.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub


    Private Function ValidarCampos() As Boolean
        Dim isValid As Boolean = True

        If String.IsNullOrWhiteSpace(txtDescripcion.Text) Then
            errorProvider1.SetError(txtDescripcion, "La descripción de la especialidad es obligatoria.")
            isValid = False
        Else
            errorProvider1.SetError(txtDescripcion, "") ' Limpiar el error si es válido
        End If

        Return isValid
    End Function

End Class