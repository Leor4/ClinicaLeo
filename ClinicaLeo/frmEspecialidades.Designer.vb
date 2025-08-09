<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmEspecialidades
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
        Me.PanelTitulo = New System.Windows.Forms.Panel()
        Me.lblTitulo = New System.Windows.Forms.Label()
        Me.PanelBotones = New System.Windows.Forms.Panel()
        Me.btnNuevaEspecialidad = New System.Windows.Forms.Button()
        Me.btnEditarEspecialidad = New System.Windows.Forms.Button()
        Me.btnEliminarEspecialidad = New System.Windows.Forms.Button()
        Me.PanelDatos = New System.Windows.Forms.Panel()
        Me.dgvEspecialidades = New System.Windows.Forms.DataGridView()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelBotones.SuspendLayout()
        Me.PanelDatos.SuspendLayout()
        CType(Me.dgvEspecialidades, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PanelTitulo
        '
        Me.PanelTitulo.Controls.Add(Me.lblTitulo)
        Me.PanelTitulo.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelTitulo.Location = New System.Drawing.Point(0, 0)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Size = New System.Drawing.Size(800, 72)
        Me.PanelTitulo.TabIndex = 0
        '
        'lblTitulo
        '
        Me.lblTitulo.AutoSize = True
        Me.lblTitulo.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblTitulo.Font = New System.Drawing.Font("Segoe UI", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitulo.ForeColor = System.Drawing.Color.White
        Me.lblTitulo.Location = New System.Drawing.Point(0, 0)
        Me.lblTitulo.Name = "lblTitulo"
        Me.lblTitulo.Size = New System.Drawing.Size(352, 38)
        Me.lblTitulo.TabIndex = 0
        Me.lblTitulo.Text = "Gestion de Especialidades"
        Me.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'PanelBotones
        '
        Me.PanelBotones.Controls.Add(Me.btnNuevaEspecialidad)
        Me.PanelBotones.Controls.Add(Me.btnEditarEspecialidad)
        Me.PanelBotones.Controls.Add(Me.btnEliminarEspecialidad)
        Me.PanelBotones.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelBotones.Location = New System.Drawing.Point(0, 72)
        Me.PanelBotones.Name = "PanelBotones"
        Me.PanelBotones.Size = New System.Drawing.Size(800, 378)
        Me.PanelBotones.TabIndex = 1
        '
        'btnNuevaEspecialidad
        '
        Me.btnNuevaEspecialidad.BackColor = System.Drawing.Color.Lime
        Me.btnNuevaEspecialidad.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnNuevaEspecialidad.ForeColor = System.Drawing.Color.White
        Me.btnNuevaEspecialidad.Location = New System.Drawing.Point(7, 3)
        Me.btnNuevaEspecialidad.Name = "btnNuevaEspecialidad"
        Me.btnNuevaEspecialidad.Size = New System.Drawing.Size(157, 57)
        Me.btnNuevaEspecialidad.TabIndex = 3
        Me.btnNuevaEspecialidad.Text = "Agregar"
        Me.btnNuevaEspecialidad.UseVisualStyleBackColor = False
        '
        'btnEditarEspecialidad
        '
        Me.btnEditarEspecialidad.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnEditarEspecialidad.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEditarEspecialidad.ForeColor = System.Drawing.Color.White
        Me.btnEditarEspecialidad.Location = New System.Drawing.Point(170, 3)
        Me.btnEditarEspecialidad.Name = "btnEditarEspecialidad"
        Me.btnEditarEspecialidad.Size = New System.Drawing.Size(157, 57)
        Me.btnEditarEspecialidad.TabIndex = 2
        Me.btnEditarEspecialidad.Text = "Editar"
        Me.btnEditarEspecialidad.UseVisualStyleBackColor = False
        '
        'btnEliminarEspecialidad
        '
        Me.btnEliminarEspecialidad.BackColor = System.Drawing.Color.Red
        Me.btnEliminarEspecialidad.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEliminarEspecialidad.ForeColor = System.Drawing.Color.White
        Me.btnEliminarEspecialidad.Location = New System.Drawing.Point(333, 3)
        Me.btnEliminarEspecialidad.Name = "btnEliminarEspecialidad"
        Me.btnEliminarEspecialidad.Size = New System.Drawing.Size(157, 57)
        Me.btnEliminarEspecialidad.TabIndex = 1
        Me.btnEliminarEspecialidad.Text = "Eliminar"
        Me.btnEliminarEspecialidad.UseVisualStyleBackColor = False
        '
        'PanelDatos
        '
        Me.PanelDatos.Controls.Add(Me.dgvEspecialidades)
        Me.PanelDatos.Location = New System.Drawing.Point(4, 207)
        Me.PanelDatos.Name = "PanelDatos"
        Me.PanelDatos.Size = New System.Drawing.Size(796, 244)
        Me.PanelDatos.TabIndex = 2
        '
        'dgvEspecialidades
        '
        Me.dgvEspecialidades.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvEspecialidades.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvEspecialidades.Location = New System.Drawing.Point(0, 0)
        Me.dgvEspecialidades.Name = "dgvEspecialidades"
        Me.dgvEspecialidades.RowHeadersWidth = 51
        Me.dgvEspecialidades.RowTemplate.Height = 24
        Me.dgvEspecialidades.Size = New System.Drawing.Size(796, 244)
        Me.dgvEspecialidades.TabIndex = 0
        '
        'frmEspecialidades
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.PanelDatos)
        Me.Controls.Add(Me.PanelBotones)
        Me.Controls.Add(Me.PanelTitulo)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "frmEspecialidades"
        Me.Text = "frmEspecialidades"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelBotones.ResumeLayout(False)
        Me.PanelDatos.ResumeLayout(False)
        CType(Me.dgvEspecialidades, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents PanelTitulo As Panel
    Friend WithEvents PanelBotones As Panel
    Friend WithEvents PanelDatos As Panel
    Friend WithEvents lblTitulo As Label
    Friend WithEvents btnNuevaEspecialidad As Button
    Friend WithEvents btnEditarEspecialidad As Button
    Friend WithEvents btnEliminarEspecialidad As Button
    Friend WithEvents dgvEspecialidades As DataGridView
End Class
