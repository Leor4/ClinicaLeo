
Imports System.Drawing
Imports System.Windows.Forms
Imports System.Data
Imports System.Text.RegularExpressions
Imports System.ComponentModel

Public Class frmConsultaMantenimiento1



    Private idConsultaAEditar As Integer = 0
    Private gestorConsultasDAO As New ConsultaDAO()
    Private gestorPersonasDAO As New PersonaDAO()
    Private gestorDoctoresDAO As New DoctorDAO()
    Private gestorTratamientosDAO As New TratamientoDAO()
    Private toolTip1 As New ToolTip()

    ' Constructor 
    Public Sub New()
        InitializeComponent()
    End Sub

    ' Constructor 
    Public Sub New(ByVal idDeLaConsulta As Integer)
        InitializeComponent()
        Me.idConsultaAEditar = idDeLaConsulta
    End Sub

    Private Sub frmConsultasMantenimiento_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Configuración visual del formulario y los controles
        Me.Text = "Mantenimiento de Consultas"
        Me.BackColor = ColorTranslator.FromHtml("#ECF0F1") ' Gris muy claro para el fondo
        Me.Size = New Size(750, 650)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False


        Dim lblTituloModulo As Label = Me.Controls.OfType(Of Label)().FirstOrDefault(Function(lbl) lbl.Name = "lblTitulo")
        If lblTituloModulo IsNot Nothing Then
            lblTituloModulo.Text = "Módulo Consultas"
            lblTituloModulo.Font = New Font("Segoe UI", 24, FontStyle.Bold)
            lblTituloModulo.ForeColor = ColorTranslator.FromHtml("#2C3E50") ' Azul marino oscuro
            lblTituloModulo.TextAlign = ContentAlignment.MiddleCenter
        End If


        ' Estilos para las etiquetas
        For Each ctrl As Control In Me.Controls
            If TypeOf ctrl Is Label AndAlso ctrl.Name <> "lblTitulo" Then
                Dim lbl As Label = DirectCast(ctrl, Label)
                lbl.Font = New Font("Segoe UI", 12, FontStyle.Regular)
                lbl.ForeColor = ColorTranslator.FromHtml("#2C3E50")
            End If
        Next

        ' Estilos para los campos de texto (TextBox y RichTextBox)
        For Each ctrl As Control In Me.Controls
            If TypeOf ctrl Is TextBox OrElse TypeOf ctrl Is RichTextBox Then
                Dim txt As TextBox = TryCast(ctrl, TextBox)
                If txt IsNot Nothing Then
                    txt.Font = New Font("Segoe UI", 12, FontStyle.Regular)
                    txt.BorderStyle = BorderStyle.FixedSingle
                Else
                    Dim rtxt As RichTextBox = DirectCast(ctrl, RichTextBox)
                    rtxt.Font = New Font("Segoe UI", 12, FontStyle.Regular)
                    rtxt.BorderStyle = BorderStyle.FixedSingle
                End If
            End If
        Next

        ' Estilos para ComboBoxes
        For Each ctrl As Control In Me.Controls
            If TypeOf ctrl Is ComboBox Then
                Dim cmb As ComboBox = DirectCast(ctrl, ComboBox)
                cmb.Font = New Font("Segoe UI", 12, FontStyle.Regular)
                cmb.FlatStyle = FlatStyle.Flat
                cmb.BackColor = Color.White
            End If
        Next

        ' Estilos para el botón de Guardar
        If btnGuardar IsNot Nothing Then
            btnGuardar.Text = "Guardar"
            btnGuardar.Font = New Font("Segoe UI", 14, FontStyle.Bold)
            btnGuardar.BackColor = ColorTranslator.FromHtml("#3498DB") ' Azul claro
            btnGuardar.ForeColor = Color.White
            btnGuardar.FlatStyle = FlatStyle.Flat
            btnGuardar.FlatAppearance.BorderSize = 0
            btnGuardar.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml("#2980B9") ' Oscurece el color al presionar
            btnGuardar.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#2980B9") ' Oscurece el color al pasar el mouse
        End If

        ' Estilos para el botón de Cancelar (anteriormente Salir)
        If btnCancelar IsNot Nothing Then
            btnCancelar.Text = "Cancelar"
            btnCancelar.Font = New Font("Segoe UI", 14, FontStyle.Bold)
            btnCancelar.BackColor = ColorTranslator.FromHtml("#E74C3C") ' Rojo para indicar cancelar
            btnCancelar.ForeColor = Color.White
            btnCancelar.FlatStyle = FlatStyle.Flat
            btnCancelar.FlatAppearance.BorderSize = 0
            btnCancelar.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml("#C0392B") ' Oscurece el color al presionar
            btnCancelar.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#C0392B") ' Oscurece el color al pasar el mouse
        End If

        ' Configuración de tooltips para los controles existentes
        toolTip1.SetToolTip(txtNumero, "Ingrese el número único de la consulta.")
        toolTip1.SetToolTip(cmbPrioridad, "Seleccione la prioridad de la consulta (Alta, Media, Baja).")
        toolTip1.SetToolTip(txtFecha, "Ingrese la fecha de la consulta manualmente (ej: dd/MM/yyyy).")
        toolTip1.SetToolTip(txtPresion, "Ingrese la presión del paciente (ej: 120/80).")
        toolTip1.SetToolTip(txtTemperatura, "Ingrese la temperatura en grados Celsius.")
        toolTip1.SetToolTip(txtPeso, "Ingrese el peso del paciente en kg.")
        toolTip1.SetToolTip(txtEstatura, "Ingrese la estatura del paciente en cm.")
        toolTip1.SetToolTip(txtObservaciones, "Escriba las observaciones o el diagnóstico de la consulta.")
        toolTip1.SetToolTip(cmbPaciente, "Seleccione el paciente para la consulta.")
        toolTip1.SetToolTip(cmbDoctor, "Seleccione el doctor que atiende la consulta.")
        toolTip1.SetToolTip(cmbTratamiento, "Asocie un tratamiento a la consulta.")
        toolTip1.SetToolTip(btnGuardar, "Guarda la información de la consulta.")
        toolTip1.SetToolTip(btnCancelar, "Cancela los cambios y cierra el formulario.")


        ' Cargar datos en los ComboBoxes
        CargarPrioridades()
        CargarPacientesParaComboBox()
        CargarDoctoresParaComboBox()
        CargarTratamientosParaComboBox()

        If idConsultaAEditar > 0 Then
            Me.Text = "Editar Consulta"
            CargarDatosConsulta()
        Else
            Me.Text = "Nueva Consulta"
            ' Inicializar el TextBox con la fecha de hoy
            txtFecha.Text = Date.Today.ToString("dd/MM/yyyy")
        End If
    End Sub

    Private Sub CargarPrioridades()
        cmbPrioridad.Items.Clear()
        cmbPrioridad.Items.Add("Alta")
        cmbPrioridad.Items.Add("Media")
        cmbPrioridad.Items.Add("Baja")
        cmbPrioridad.SelectedIndex = 0
    End Sub

    Private Sub CargarPacientesParaComboBox()
        Try

            Dim dtPersonas As DataTable = gestorPersonasDAO.ObtenerTodasLasPersonas()
            Dim filaNula As DataRow = dtPersonas.NewRow()
            filaNula("id") = 0
            filaNula("nombre_completo") = "(Seleccione un paciente)"
            dtPersonas.Rows.InsertAt(filaNula, 0)

            cmbPaciente.DataSource = dtPersonas
            cmbPaciente.DisplayMember = "nombre_completo"
            cmbPaciente.ValueMember = "id"
            cmbPaciente.SelectedValue = 0
        Catch ex As Exception
            MessageBox.Show("Error al cargar los pacientes: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            cmbPaciente.DataSource = Nothing
            cmbPaciente.Items.Clear()
            cmbPaciente.Enabled = False
        End Try
    End Sub

    Private Sub CargarDoctoresParaComboBox()
        Try

            Dim dtDoctores As DataTable = gestorDoctoresDAO.ObtenerTodosLosDoctores()
            Dim filaNula As DataRow = dtDoctores.NewRow()
            filaNula("id") = 0
            filaNula("nombre_completo") = "(Seleccione un doctor)"
            dtDoctores.Rows.InsertAt(filaNula, 0)

            cmbDoctor.DataSource = dtDoctores
            cmbDoctor.DisplayMember = "nombre_completo"
            cmbDoctor.ValueMember = "id"
            cmbDoctor.SelectedValue = 0
        Catch ex As Exception
            MessageBox.Show("Error al cargar los doctores: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            cmbDoctor.DataSource = Nothing
            cmbDoctor.Items.Clear()
            cmbDoctor.Enabled = False
        End Try
    End Sub

    Private Sub CargarTratamientosParaComboBox()
        Try

            Dim dtTratamientos As DataTable = gestorTratamientosDAO.ObtenerTodosLosTratamientos()
            Dim filaNula As DataRow = dtTratamientos.NewRow()
            filaNula("id") = 0
            filaNula("descripcion") = "(Sin Tratamiento)"
            dtTratamientos.Rows.InsertAt(filaNula, 0)

            cmbTratamiento.DataSource = dtTratamientos
            cmbTratamiento.DisplayMember = "descripcion"
            cmbTratamiento.ValueMember = "id"

            cmbTratamiento.SelectedValue = 0
        Catch ex As Exception
            MessageBox.Show("Error al cargar los tratamientos: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            cmbTratamiento.DataSource = Nothing
            cmbTratamiento.Items.Clear()
            cmbTratamiento.Enabled = False
        End Try
    End Sub

    Private Sub CargarDatosConsulta()
        Try
            Dim consultaCargada As Consulta = gestorConsultasDAO.ObtenerPorId(idConsultaAEditar)

            If consultaCargada IsNot Nothing Then
                txtNumero.Text = consultaCargada.Numero

                If cmbPrioridad.Items.Contains(consultaCargada.Prioridad) Then
                    cmbPrioridad.SelectedItem = consultaCargada.Prioridad
                Else
                    cmbPrioridad.SelectedIndex = -1 ' O no se selecciona nada
                End If


                txtFecha.Text = consultaCargada.FechaConsulta.ToString("dd/MM/yyyy")
                txtPresion.Text = consultaCargada.Presion
                txtTemperatura.Text = consultaCargada.Temperatura.ToString()
                txtPeso.Text = consultaCargada.Peso.ToString()
                txtEstatura.Text = consultaCargada.Estatura.ToString()
                txtObservaciones.Text = consultaCargada.Observaciones

                cmbPaciente.SelectedValue = consultaCargada.IdPaciente
                cmbDoctor.SelectedValue = consultaCargada.IdDoctor
                cmbTratamiento.SelectedValue = consultaCargada.IdTratamiento
            Else
                MessageBox.Show("No se encontró la consulta con el ID especificado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.Close()
            End If
        Catch ex As Exception
            MessageBox.Show("Ocurrió un error al cargar los datos de la consulta: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.Close()
        End Try
    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click

        If Not ValidarFechaManual(txtFecha.Text) Then
            Return
        End If

        If Not ValidarCampos() Then
            Return
        End If

        Dim consultaAGuardar As New Consulta()
        With consultaAGuardar
            If idConsultaAEditar > 0 Then .Id = idConsultaAEditar
            .Numero = txtNumero.Text.Trim()


            .Prioridad = cmbPrioridad.SelectedItem.ToString()


            .FechaConsulta = Date.Parse(txtFecha.Text.Trim())
            .Presion = txtPresion.Text.Trim()
            .Temperatura = CDec(txtTemperatura.Text.Trim())
            .Peso = CDec(txtPeso.Text.Trim())
            .Estatura = CDec(txtEstatura.Text.Trim())
            .Observaciones = txtObservaciones.Text.Trim()
            .IdPaciente = CInt(cmbPaciente.SelectedValue)
            .IdDoctor = CInt(cmbDoctor.SelectedValue)
            .IdTratamiento = CInt(cmbTratamiento.SelectedValue)
        End With

        Dim resultado As Boolean
        If idConsultaAEditar > 0 Then
            resultado = gestorConsultasDAO.Modificar(consultaAGuardar)
        Else
            resultado = gestorConsultasDAO.Insertar(consultaAGuardar)
        End If

        If resultado Then
            MessageBox.Show("Consulta guardada exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Else
            MessageBox.Show("No se pudo guardar la consulta. Revise los errores.", "Error al Guardar", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.DialogResult = DialogResult.Cancel
        End If
    End Sub

    Private Sub btnCancelar_Click(sender As Object, e As EventArgs) Handles btnCancelar.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub


    Private Function ValidarCampos() As Boolean
        If String.IsNullOrWhiteSpace(txtNumero.Text) Then
            MessageBox.Show("El número de consulta es obligatorio.", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If

        If cmbPrioridad.SelectedIndex = -1 Then
            MessageBox.Show("Debe seleccionar una prioridad.", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtFecha.Text) Then
            MessageBox.Show("La fecha de la consulta es obligatoria.", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If

        If Not IsNumeric(txtTemperatura.Text) Then
            MessageBox.Show("Debe ingresar un valor numérico para la temperatura.", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If

        If Not IsNumeric(txtPeso.Text) Then
            MessageBox.Show("Debe ingresar un valor numérico para el peso.", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If

        If Not IsNumeric(txtEstatura.Text) Then
            MessageBox.Show("Debe ingresar un valor numérico para la estatura.", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtObservaciones.Text) Then
            MessageBox.Show("Las observaciones son obligatorias.", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If

        If cmbPaciente.SelectedValue Is Nothing OrElse CInt(cmbPaciente.SelectedValue) <= 0 Then
            MessageBox.Show("Debe seleccionar un paciente.", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If

        If cmbDoctor.SelectedValue Is Nothing OrElse CInt(cmbDoctor.SelectedValue) <= 0 Then
            MessageBox.Show("Debe seleccionar un doctor.", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If

        Return True
    End Function

    Private Function ValidarFechaManual(ByVal fechaTexto As String) As Boolean
        Dim fechaValida As Date
        If Date.TryParse(fechaTexto, fechaValida) Then
            If fechaValida > Date.Today Then
                MessageBox.Show("La fecha de la consulta no puede ser en el futuro.", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            End If
            Return True
        Else
            MessageBox.Show("El formato de la fecha es incorrecto. Por favor, use un formato como 'dd/MM/yyyy'.", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If
    End Function

End Class