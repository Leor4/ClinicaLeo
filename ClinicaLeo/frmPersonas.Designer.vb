<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPersonas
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
        Me.btnEliminarPersona = New System.Windows.Forms.Button()
        Me.btnEditarPersona = New System.Windows.Forms.Button()
        Me.btnNuevaPersona = New System.Windows.Forms.Button()
        Me.PanelDatos = New System.Windows.Forms.Panel()
        Me.dgvPersonas = New System.Windows.Forms.DataGridView()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelBotones.SuspendLayout()
        Me.PanelDatos.SuspendLayout()
        CType(Me.dgvPersonas, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PanelTitulo
        '
        Me.PanelTitulo.Controls.Add(Me.lblTitulo)
        Me.PanelTitulo.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelTitulo.Location = New System.Drawing.Point(0, 0)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Size = New System.Drawing.Size(800, 66)
        Me.PanelTitulo.TabIndex = 0
        '
        'lblTitulo
        '
        Me.lblTitulo.AutoSize = True
        Me.lblTitulo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblTitulo.Font = New System.Drawing.Font("Segoe UI", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitulo.ForeColor = System.Drawing.Color.White
        Me.lblTitulo.Location = New System.Drawing.Point(0, 0)
        Me.lblTitulo.Name = "lblTitulo"
        Me.lblTitulo.Size = New System.Drawing.Size(280, 38)
        Me.lblTitulo.TabIndex = 0
        Me.lblTitulo.Text = "Gestion de Personas"
        Me.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'PanelBotones
        '
        Me.PanelBotones.Controls.Add(Me.btnEliminarPersona)
        Me.PanelBotones.Controls.Add(Me.btnEditarPersona)
        Me.PanelBotones.Controls.Add(Me.btnNuevaPersona)
        Me.PanelBotones.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelBotones.Location = New System.Drawing.Point(0, 66)
        Me.PanelBotones.Name = "PanelBotones"
        Me.PanelBotones.Size = New System.Drawing.Size(800, 105)
        Me.PanelBotones.TabIndex = 1
        '
        'btnEliminarPersona
        '
        Me.btnEliminarPersona.BackColor = System.Drawing.Color.Red
        Me.btnEliminarPersona.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEliminarPersona.ForeColor = System.Drawing.Color.White
        Me.btnEliminarPersona.Location = New System.Drawing.Point(359, 6)
        Me.btnEliminarPersona.Name = "btnEliminarPersona"
        Me.btnEliminarPersona.Size = New System.Drawing.Size(130, 53)
        Me.btnEliminarPersona.TabIndex = 2
        Me.btnEliminarPersona.Text = "Eliminar"
        Me.btnEliminarPersona.UseVisualStyleBackColor = False
        '
        'btnEditarPersona
        '
        Me.btnEditarPersona.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnEditarPersona.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEditarPersona.ForeColor = System.Drawing.Color.White
        Me.btnEditarPersona.Location = New System.Drawing.Point(195, 6)
        Me.btnEditarPersona.Name = "btnEditarPersona"
        Me.btnEditarPersona.Size = New System.Drawing.Size(130, 53)
        Me.btnEditarPersona.TabIndex = 1
        Me.btnEditarPersona.Text = "Editar"
        Me.btnEditarPersona.UseVisualStyleBackColor = False
        '
        'btnNuevaPersona
        '
        Me.btnNuevaPersona.BackColor = System.Drawing.Color.Lime
        Me.btnNuevaPersona.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnNuevaPersona.ForeColor = System.Drawing.Color.White
        Me.btnNuevaPersona.Location = New System.Drawing.Point(31, 6)
        Me.btnNuevaPersona.Name = "btnNuevaPersona"
        Me.btnNuevaPersona.Size = New System.Drawing.Size(130, 53)
        Me.btnNuevaPersona.TabIndex = 0
        Me.btnNuevaPersona.Text = "Nueva"
        Me.btnNuevaPersona.UseVisualStyleBackColor = False
        '
        'PanelDatos
        '
        Me.PanelDatos.Controls.Add(Me.dgvPersonas)
        Me.PanelDatos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelDatos.Location = New System.Drawing.Point(0, 171)
        Me.PanelDatos.Name = "PanelDatos"
        Me.PanelDatos.Size = New System.Drawing.Size(800, 279)
        Me.PanelDatos.TabIndex = 2
        '
        'dgvPersonas
        '
        Me.dgvPersonas.AllowUserToDeleteRows = False
        Me.dgvPersonas.AllowUserToResizeRows = False
        Me.dgvPersonas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvPersonas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvPersonas.Location = New System.Drawing.Point(0, 0)
        Me.dgvPersonas.Name = "dgvPersonas"
        Me.dgvPersonas.RowHeadersWidth = 51
        Me.dgvPersonas.RowTemplate.Height = 24
        Me.dgvPersonas.Size = New System.Drawing.Size(800, 279)
        Me.dgvPersonas.TabIndex = 0
        '
        'frmPersonas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.PanelDatos)
        Me.Controls.Add(Me.PanelBotones)
        Me.Controls.Add(Me.PanelTitulo)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "frmPersonas"
        Me.Text = "frmPersonas"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelBotones.ResumeLayout(False)
        Me.PanelDatos.ResumeLayout(False)
        CType(Me.dgvPersonas, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents PanelTitulo As Panel
    Friend WithEvents lblTitulo As Label
    Friend WithEvents PanelBotones As Panel
    Friend WithEvents btnEliminarPersona As Button
    Friend WithEvents btnEditarPersona As Button
    Friend WithEvents btnNuevaPersona As Button
    Friend WithEvents PanelDatos As Panel
    Friend WithEvents dgvPersonas As DataGridView
End Class
