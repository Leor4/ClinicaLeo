<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDoctores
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
        Me.FlowLayoutPanel1 = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnNuevoDoctor = New System.Windows.Forms.Button()
        Me.btnEditarDoctor = New System.Windows.Forms.Button()
        Me.btnEliminarDoctor = New System.Windows.Forms.Button()
        Me.PanelDatos = New System.Windows.Forms.Panel()
        Me.dgvDoctores = New System.Windows.Forms.DataGridView()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelBotones.SuspendLayout()
        Me.FlowLayoutPanel1.SuspendLayout()
        Me.PanelDatos.SuspendLayout()
        CType(Me.dgvDoctores, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PanelTitulo
        '
        Me.PanelTitulo.Controls.Add(Me.lblTitulo)
        Me.PanelTitulo.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelTitulo.Location = New System.Drawing.Point(0, 0)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Size = New System.Drawing.Size(800, 82)
        Me.PanelTitulo.TabIndex = 0
        '
        'lblTitulo
        '
        Me.lblTitulo.AutoSize = True
        Me.lblTitulo.Location = New System.Drawing.Point(21, 18)
        Me.lblTitulo.Name = "lblTitulo"
        Me.lblTitulo.Size = New System.Drawing.Size(130, 16)
        Me.lblTitulo.TabIndex = 0
        Me.lblTitulo.Text = "Gestion de Doctores"
        '
        'PanelBotones
        '
        Me.PanelBotones.Controls.Add(Me.FlowLayoutPanel1)
        Me.PanelBotones.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelBotones.Location = New System.Drawing.Point(0, 82)
        Me.PanelBotones.Name = "PanelBotones"
        Me.PanelBotones.Size = New System.Drawing.Size(800, 87)
        Me.PanelBotones.TabIndex = 1
        '
        'FlowLayoutPanel1
        '
        Me.FlowLayoutPanel1.Controls.Add(Me.btnNuevoDoctor)
        Me.FlowLayoutPanel1.Controls.Add(Me.btnEditarDoctor)
        Me.FlowLayoutPanel1.Controls.Add(Me.btnEliminarDoctor)
        Me.FlowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.FlowLayoutPanel1.Location = New System.Drawing.Point(0, 0)
        Me.FlowLayoutPanel1.Name = "FlowLayoutPanel1"
        Me.FlowLayoutPanel1.Size = New System.Drawing.Size(800, 87)
        Me.FlowLayoutPanel1.TabIndex = 0
        '
        'btnNuevoDoctor
        '
        Me.btnNuevoDoctor.BackColor = System.Drawing.Color.Lime
        Me.btnNuevoDoctor.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnNuevoDoctor.ForeColor = System.Drawing.Color.White
        Me.btnNuevoDoctor.Location = New System.Drawing.Point(3, 3)
        Me.btnNuevoDoctor.Name = "btnNuevoDoctor"
        Me.btnNuevoDoctor.Size = New System.Drawing.Size(157, 57)
        Me.btnNuevoDoctor.TabIndex = 0
        Me.btnNuevoDoctor.Text = "Agregar"
        Me.btnNuevoDoctor.UseVisualStyleBackColor = False
        '
        'btnEditarDoctor
        '
        Me.btnEditarDoctor.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnEditarDoctor.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEditarDoctor.ForeColor = System.Drawing.Color.White
        Me.btnEditarDoctor.Location = New System.Drawing.Point(166, 3)
        Me.btnEditarDoctor.Name = "btnEditarDoctor"
        Me.btnEditarDoctor.Size = New System.Drawing.Size(157, 57)
        Me.btnEditarDoctor.TabIndex = 1
        Me.btnEditarDoctor.Text = "Editar"
        Me.btnEditarDoctor.UseVisualStyleBackColor = False
        '
        'btnEliminarDoctor
        '
        Me.btnEliminarDoctor.BackColor = System.Drawing.Color.Red
        Me.btnEliminarDoctor.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEliminarDoctor.ForeColor = System.Drawing.Color.White
        Me.btnEliminarDoctor.Location = New System.Drawing.Point(329, 3)
        Me.btnEliminarDoctor.Name = "btnEliminarDoctor"
        Me.btnEliminarDoctor.Size = New System.Drawing.Size(157, 57)
        Me.btnEliminarDoctor.TabIndex = 2
        Me.btnEliminarDoctor.Text = "Eliminar"
        Me.btnEliminarDoctor.UseVisualStyleBackColor = False
        '
        'PanelDatos
        '
        Me.PanelDatos.Controls.Add(Me.dgvDoctores)
        Me.PanelDatos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelDatos.Location = New System.Drawing.Point(0, 169)
        Me.PanelDatos.Name = "PanelDatos"
        Me.PanelDatos.Size = New System.Drawing.Size(800, 287)
        Me.PanelDatos.TabIndex = 2
        '
        'dgvDoctores
        '
        Me.dgvDoctores.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvDoctores.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvDoctores.Location = New System.Drawing.Point(0, 0)
        Me.dgvDoctores.Name = "dgvDoctores"
        Me.dgvDoctores.RowHeadersWidth = 51
        Me.dgvDoctores.RowTemplate.Height = 24
        Me.dgvDoctores.Size = New System.Drawing.Size(800, 287)
        Me.dgvDoctores.TabIndex = 0
        '
        'frmDoctores
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(800, 456)
        Me.Controls.Add(Me.PanelDatos)
        Me.Controls.Add(Me.PanelBotones)
        Me.Controls.Add(Me.PanelTitulo)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "frmDoctores"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmDoctores"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelBotones.ResumeLayout(False)
        Me.FlowLayoutPanel1.ResumeLayout(False)
        Me.PanelDatos.ResumeLayout(False)
        CType(Me.dgvDoctores, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents PanelTitulo As Panel
    Friend WithEvents lblTitulo As Label
    Friend WithEvents PanelBotones As Panel
    Friend WithEvents PanelDatos As Panel
    Friend WithEvents FlowLayoutPanel1 As FlowLayoutPanel
    Friend WithEvents btnNuevoDoctor As Button
    Friend WithEvents btnEditarDoctor As Button
    Friend WithEvents btnEliminarDoctor As Button
    Friend WithEvents dgvDoctores As DataGridView
End Class
