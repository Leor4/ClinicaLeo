<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDashboard
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.PanelMenu = New System.Windows.Forms.Panel()
        Me.btnReporte = New System.Windows.Forms.Button()
        Me.btnCerrarSesion = New System.Windows.Forms.Button()
        Me.PanelHeaderMenu = New System.Windows.Forms.Panel()
        Me.lblTituloMenu = New System.Windows.Forms.Label()
        Me.btnConsultas = New System.Windows.Forms.Button()
        Me.btnTratamientos = New System.Windows.Forms.Button()
        Me.btnEspecialidades = New System.Windows.Forms.Button()
        Me.btnDoctores = New System.Windows.Forms.Button()
        Me.btnPersonas = New System.Windows.Forms.Button()
        Me.btnUsuarios = New System.Windows.Forms.Button()
        Me.PanelContenido = New System.Windows.Forms.Panel()
        Me.PanelMenu.SuspendLayout()
        Me.PanelHeaderMenu.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(21, 10)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(75, 16)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Dashboard"
        '
        'PanelMenu
        '
        Me.PanelMenu.Controls.Add(Me.btnReporte)
        Me.PanelMenu.Controls.Add(Me.btnCerrarSesion)
        Me.PanelMenu.Controls.Add(Me.PanelHeaderMenu)
        Me.PanelMenu.Controls.Add(Me.btnConsultas)
        Me.PanelMenu.Controls.Add(Me.btnTratamientos)
        Me.PanelMenu.Controls.Add(Me.btnEspecialidades)
        Me.PanelMenu.Controls.Add(Me.btnDoctores)
        Me.PanelMenu.Controls.Add(Me.btnPersonas)
        Me.PanelMenu.Controls.Add(Me.btnUsuarios)
        Me.PanelMenu.Location = New System.Drawing.Point(1, 25)
        Me.PanelMenu.Name = "PanelMenu"
        Me.PanelMenu.Size = New System.Drawing.Size(397, 498)
        Me.PanelMenu.TabIndex = 1
        '
        'btnReporte
        '
        Me.btnReporte.Location = New System.Drawing.Point(23, 408)
        Me.btnReporte.Name = "btnReporte"
        Me.btnReporte.Size = New System.Drawing.Size(104, 23)
        Me.btnReporte.TabIndex = 9
        Me.btnReporte.Text = "Abrir Reporte"
        Me.btnReporte.UseVisualStyleBackColor = True
        '
        'btnCerrarSesion
        '
        Me.btnCerrarSesion.Location = New System.Drawing.Point(23, 449)
        Me.btnCerrarSesion.Name = "btnCerrarSesion"
        Me.btnCerrarSesion.Size = New System.Drawing.Size(104, 23)
        Me.btnCerrarSesion.TabIndex = 8
        Me.btnCerrarSesion.Text = "Cerrar Sesion"
        Me.btnCerrarSesion.UseVisualStyleBackColor = True
        '
        'PanelHeaderMenu
        '
        Me.PanelHeaderMenu.Controls.Add(Me.lblTituloMenu)
        Me.PanelHeaderMenu.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelHeaderMenu.Location = New System.Drawing.Point(0, 0)
        Me.PanelHeaderMenu.Name = "PanelHeaderMenu"
        Me.PanelHeaderMenu.Size = New System.Drawing.Size(397, 100)
        Me.PanelHeaderMenu.TabIndex = 7
        '
        'lblTituloMenu
        '
        Me.lblTituloMenu.AutoSize = True
        Me.lblTituloMenu.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblTituloMenu.Location = New System.Drawing.Point(0, 0)
        Me.lblTituloMenu.Name = "lblTituloMenu"
        Me.lblTituloMenu.Size = New System.Drawing.Size(76, 16)
        Me.lblTituloMenu.TabIndex = 0
        Me.lblTituloMenu.Text = "Clinica LEO"
        '
        'btnConsultas
        '
        Me.btnConsultas.Location = New System.Drawing.Point(23, 365)
        Me.btnConsultas.Name = "btnConsultas"
        Me.btnConsultas.Size = New System.Drawing.Size(75, 23)
        Me.btnConsultas.TabIndex = 6
        Me.btnConsultas.Text = "Consultas"
        Me.btnConsultas.UseVisualStyleBackColor = True
        '
        'btnTratamientos
        '
        Me.btnTratamientos.Location = New System.Drawing.Point(23, 310)
        Me.btnTratamientos.Name = "btnTratamientos"
        Me.btnTratamientos.Size = New System.Drawing.Size(75, 23)
        Me.btnTratamientos.TabIndex = 5
        Me.btnTratamientos.Text = "Tratamientos"
        Me.btnTratamientos.UseVisualStyleBackColor = True
        '
        'btnEspecialidades
        '
        Me.btnEspecialidades.Location = New System.Drawing.Point(23, 256)
        Me.btnEspecialidades.Name = "btnEspecialidades"
        Me.btnEspecialidades.Size = New System.Drawing.Size(75, 23)
        Me.btnEspecialidades.TabIndex = 4
        Me.btnEspecialidades.Text = "Especialidades"
        Me.btnEspecialidades.UseVisualStyleBackColor = True
        '
        'btnDoctores
        '
        Me.btnDoctores.Location = New System.Drawing.Point(23, 204)
        Me.btnDoctores.Name = "btnDoctores"
        Me.btnDoctores.Size = New System.Drawing.Size(75, 23)
        Me.btnDoctores.TabIndex = 3
        Me.btnDoctores.Text = "Doctores"
        Me.btnDoctores.UseVisualStyleBackColor = True
        '
        'btnPersonas
        '
        Me.btnPersonas.Location = New System.Drawing.Point(23, 151)
        Me.btnPersonas.Name = "btnPersonas"
        Me.btnPersonas.Size = New System.Drawing.Size(75, 23)
        Me.btnPersonas.TabIndex = 2
        Me.btnPersonas.Text = "Personas"
        Me.btnPersonas.UseVisualStyleBackColor = True
        '
        'btnUsuarios
        '
        Me.btnUsuarios.Location = New System.Drawing.Point(23, 106)
        Me.btnUsuarios.Name = "btnUsuarios"
        Me.btnUsuarios.Size = New System.Drawing.Size(75, 23)
        Me.btnUsuarios.TabIndex = 1
        Me.btnUsuarios.Text = "Usuarios"
        Me.btnUsuarios.UseVisualStyleBackColor = True
        '
        'PanelContenido
        '
        Me.PanelContenido.Location = New System.Drawing.Point(396, 25)
        Me.PanelContenido.Name = "PanelContenido"
        Me.PanelContenido.Size = New System.Drawing.Size(401, 498)
        Me.PanelContenido.TabIndex = 2
        '
        'frmDashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 588)
        Me.Controls.Add(Me.PanelContenido)
        Me.Controls.Add(Me.PanelMenu)
        Me.Controls.Add(Me.Label1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "frmDashboard"
        Me.Text = "frmDashboard"
        Me.PanelMenu.ResumeLayout(False)
        Me.PanelHeaderMenu.ResumeLayout(False)
        Me.PanelHeaderMenu.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents PanelMenu As Panel
    Friend WithEvents btnConsultas As Button
    Friend WithEvents btnTratamientos As Button
    Friend WithEvents btnEspecialidades As Button
    Friend WithEvents btnDoctores As Button
    Friend WithEvents btnPersonas As Button
    Friend WithEvents btnUsuarios As Button
    Friend WithEvents PanelContenido As Panel
    Friend WithEvents PanelHeaderMenu As Panel
    Friend WithEvents lblTituloMenu As Label
    Friend WithEvents btnCerrarSesion As Button
    Friend WithEvents btnReporte As Button
End Class
