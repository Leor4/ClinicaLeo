
Imports System.Drawing
Imports System.Windows.Forms
Imports System.Data
Imports MySql.Data.MySqlClient
Imports System.ComponentModel

Public Class frmTratamientoMantenimiento

    ' Propiedades de la clase
    Private idTratamientoAEditar As Integer = 0
    Private gestorTratamientosDAO As New TratamientoDAO()
    Private errorProvider1 As New ErrorProvider()
    Private toolTip1 As New ToolTip()


    Public Sub New()
        InitializeComponent()
    End Sub

    ' Constructor 
    Public Sub New(ByVal idDelTratamiento As Integer)
        InitializeComponent()
        Me.idTratamientoAEditar = idDelTratamiento
    End Sub


    Private Sub frmTratamientoMantenimiento_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Configuración básica del formulario
        Me.BackColor = ColorTranslator.FromHtml("#ECF0F1")
        Me.Size = New Size(600, 350)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False

        errorProvider1.Clear()

        ' Configuración de tooltips para los controles
        toolTip1.SetToolTip(txtDescripcion, "Detalle del tratamiento realizado al paciente.")
        toolTip1.SetToolTip(txtNumero_tratamiento, "Ingrese el número único del tratamiento.")

        If idTratamientoAEditar > 0 Then
            Me.Text = "Editar Tratamiento"
            CargarDatosTratamiento()
        Else
            Me.Text = "Nuevo Tratamiento"
        End If
    End Sub


    Private Sub CargarDatosTratamiento()
        Try
            Dim tratamientoCargado As Tratamiento = gestorTratamientosDAO.ObtenerTratamientoPorId(idTratamientoAEditar)

            If tratamientoCargado IsNot Nothing Then
                txtDescripcion.Text = tratamientoCargado.Descripcion
                ' Cargar el nuevo campo NumeroTratamiento
                txtNumero_tratamiento.Text = tratamientoCargado.NumeroTratamiento.ToString()
            Else
                MessageBox.Show("No se encontró el tratamiento con el ID especificado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.Close()
            End If
        Catch ex As Exception
            MessageBox.Show("Ocurrió un error al cargar los datos del tratamiento: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.Close()
        End Try
    End Sub


    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        errorProvider1.Clear()

        'Lógica de validación de campos 
        Dim isValid As Boolean = True

        If String.IsNullOrWhiteSpace(txtDescripcion.Text) Then
            errorProvider1.SetError(txtDescripcion, "La descripción del tratamiento es obligatoria.")
            isValid = False
        End If

        Dim numeroTratamiento As Integer
        If String.IsNullOrWhiteSpace(txtNumero_tratamiento.Text) Then
            errorProvider1.SetError(txtNumero_tratamiento, "El número de tratamiento es obligatorio.")
            isValid = False
        ElseIf Not Integer.TryParse(txtNumero_tratamiento.Text.Trim(), numeroTratamiento) Then
            errorProvider1.SetError(txtNumero_tratamiento, "Debe ingresar un valor numérico para el número de tratamiento.")
            isValid = False
        End If

        If Not isValid Then
            Return
        End If
        'Fin de la lógica de validación


        Dim tratamientoAGuardar As New Tratamiento()
        With tratamientoAGuardar
            If idTratamientoAEditar > 0 Then .Id = idTratamientoAEditar
            .Descripcion = txtDescripcion.Text.Trim()

            .NumeroTratamiento = numeroTratamiento
        End With

        ' Llamar al método del DAO
        Dim resultado As Boolean
        If idTratamientoAEditar > 0 Then
            resultado = gestorTratamientosDAO.ActualizarTratamiento(tratamientoAGuardar)
        Else
            Dim newId As Integer = gestorTratamientosDAO.AgregarTratamiento(tratamientoAGuardar)
            resultado = (newId > 0)
        End If

        If resultado Then
            MessageBox.Show("Tratamiento guardado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Else
            MessageBox.Show("No se pudo guardar el tratamiento. Revise los errores.", "Error al Guardar", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.DialogResult = DialogResult.Cancel
        End If
    End Sub

    ' Maneja el clic en el botón "Cancelar"
    Private Sub btnCancelar_Click(sender As Object, e As EventArgs) Handles btnCancelar.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

End Class
