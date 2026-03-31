<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        PictureBox2 = New PictureBox()
        Label6 = New Label()
        TabPage2 = New TabPage()
        PictureBox1 = New PictureBox()
        Button2 = New Button()
        Button3 = New Button()
        NumericUpDown1 = New NumericUpDown()
        Label1 = New Label()
        NumericUpDown2 = New NumericUpDown()
        Label2 = New Label()
        Label3 = New Label()
        Button4 = New Button()
        Label4 = New Label()
        Label5 = New Label()
        DataGridView1 = New DataGridView()
        position = New DataGridViewTextBoxColumn()
        point = New DataGridViewTextBoxColumn()
        PictureBox3 = New PictureBox()
        TabControl1 = New TabControl()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        TabPage2.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(NumericUpDown1, ComponentModel.ISupportInitialize).BeginInit()
        CType(NumericUpDown2, ComponentModel.ISupportInitialize).BeginInit()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        TabControl1.SuspendLayout()
        SuspendLayout()
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.InitialImage = CType(resources.GetObject("PictureBox2.InitialImage"), Image)
        PictureBox2.Location = New Point(16, 12)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(148, 50)
        PictureBox2.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox2.TabIndex = 1
        PictureBox2.TabStop = False
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 18.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(179, 22)
        Label6.Name = "Label6"
        Label6.Size = New Size(216, 32)
        Label6.TabIndex = 2
        Label6.Text = "Service toolkit 1.01"
        ' 
        ' TabPage2
        ' 
        TabPage2.Controls.Add(PictureBox3)
        TabPage2.Controls.Add(DataGridView1)
        TabPage2.Controls.Add(Label5)
        TabPage2.Controls.Add(Label4)
        TabPage2.Controls.Add(Button4)
        TabPage2.Controls.Add(Label3)
        TabPage2.Controls.Add(Label2)
        TabPage2.Controls.Add(NumericUpDown2)
        TabPage2.Controls.Add(Label1)
        TabPage2.Controls.Add(NumericUpDown1)
        TabPage2.Controls.Add(Button3)
        TabPage2.Controls.Add(Button2)
        TabPage2.Controls.Add(PictureBox1)
        TabPage2.Location = New Point(4, 24)
        TabPage2.Name = "TabPage2"
        TabPage2.Padding = New Padding(3)
        TabPage2.Size = New Size(967, 653)
        TabPage2.TabIndex = 1
        TabPage2.Text = "Ball doctor"
        TabPage2.UseVisualStyleBackColor = True
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = My.Resources.Resources.doctor_crystal_ball_isolated_whi1
        PictureBox1.InitialImage = My.Resources.Resources.doctor_crystal_ball_isolated_whi1
        PictureBox1.Location = New Point(782, 33)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(165, 115)
        PictureBox1.TabIndex = 0
        PictureBox1.TabStop = False
        ' 
        ' Button2
        ' 
        Button2.Font = New Font("Segoe UI", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Button2.Location = New Point(20, 47)
        Button2.Name = "Button2"
        Button2.Size = New Size(196, 53)
        Button2.TabIndex = 1
        Button2.Text = "Load Measurement file"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Button3
        ' 
        Button3.Font = New Font("Segoe UI", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Button3.Location = New Point(20, 133)
        Button3.Name = "Button3"
        Button3.Size = New Size(196, 53)
        Button3.TabIndex = 2
        Button3.Text = "Load etalon file"
        Button3.UseVisualStyleBackColor = True
        ' 
        ' NumericUpDown1
        ' 
        NumericUpDown1.Location = New Point(233, 77)
        NumericUpDown1.Name = "NumericUpDown1"
        NumericUpDown1.Size = New Size(33, 23)
        NumericUpDown1.TabIndex = 3
        NumericUpDown1.Value = New Decimal(New Integer() {3, 0, 0, 0})
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(233, 25)
        Label1.Name = "Label1"
        Label1.Size = New Size(69, 15)
        Label1.TabIndex = 4
        Label1.Text = "Parameters:"
        ' 
        ' NumericUpDown2
        ' 
        NumericUpDown2.Location = New Point(233, 163)
        NumericUpDown2.Name = "NumericUpDown2"
        NumericUpDown2.Size = New Size(33, 23)
        NumericUpDown2.TabIndex = 5
        NumericUpDown2.Value = New Decimal(New Integer() {6, 0, 0, 0})
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(233, 47)
        Label2.Name = "Label2"
        Label2.Size = New Size(77, 15)
        Label2.TabIndex = 6
        Label2.Text = "Spread in μm"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(233, 133)
        Label3.Name = "Label3"
        Label3.Size = New Size(121, 15)
        Label3.TabIndex = 7
        Label3.Text = "# of measurement 1+"
        ' 
        ' Button4
        ' 
        Button4.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button4.Location = New Point(396, 62)
        Button4.Name = "Button4"
        Button4.Size = New Size(167, 124)
        Button4.TabIndex = 8
        Button4.Text = "Generate!"
        Button4.UseVisualStyleBackColor = True
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(20, 100)
        Label4.Name = "Label4"
        Label4.Size = New Size(41, 15)
        Label4.TabIndex = 9
        Label4.Text = "Label4"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(20, 189)
        Label5.Name = "Label5"
        Label5.Size = New Size(41, 15)
        Label5.TabIndex = 10
        Label5.Text = "Label5"
        ' 
        ' DataGridView1
        ' 
        DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Columns.AddRange(New DataGridViewColumn() {point, position})
        DataGridView1.Location = New Point(20, 222)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.Size = New Size(247, 425)
        DataGridView1.TabIndex = 11
        ' 
        ' position
        ' 
        position.HeaderText = "position"
        position.Name = "position"
        ' 
        ' point
        ' 
        point.HeaderText = "point"
        point.Name = "point"
        point.Resizable = DataGridViewTriState.False
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Location = New Point(289, 222)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(658, 425)
        PictureBox3.TabIndex = 12
        PictureBox3.TabStop = False
        ' 
        ' TabControl1
        ' 
        TabControl1.Controls.Add(TabPage2)
        TabControl1.Location = New Point(12, 68)
        TabControl1.Name = "TabControl1"
        TabControl1.SelectedIndex = 0
        TabControl1.Size = New Size(975, 681)
        TabControl1.TabIndex = 0
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(999, 761)
        Controls.Add(Label6)
        Controls.Add(PictureBox2)
        Controls.Add(TabControl1)
        MaximizeBox = False
        Name = "Form1"
        Text = "Form1"
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        TabPage2.ResumeLayout(False)
        TabPage2.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(NumericUpDown1, ComponentModel.ISupportInitialize).EndInit()
        CType(NumericUpDown2, ComponentModel.ISupportInitialize).EndInit()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        TabControl1.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label6 As Label
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents point As DataGridViewTextBoxColumn
    Friend WithEvents position As DataGridViewTextBoxColumn
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Button4 As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents NumericUpDown2 As NumericUpDown
    Friend WithEvents Label1 As Label
    Friend WithEvents NumericUpDown1 As NumericUpDown
    Friend WithEvents Button3 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents TabControl1 As TabControl

End Class
