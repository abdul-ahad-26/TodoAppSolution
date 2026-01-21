<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.dgvTodos = New System.Windows.Forms.DataGridView()
        Me.grpTodoDetails = New System.Windows.Forms.GroupBox()
        Me.chkCompleted = New System.Windows.Forms.CheckBox()
        Me.dtpDueDate = New System.Windows.Forms.DateTimePicker()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.cmbPriority = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtDescription = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtTitle = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnLoad = New System.Windows.Forms.Button()
        Me.btnNew = New System.Windows.Forms.Button()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnMarkComplete = New System.Windows.Forms.Button()
        CType(Me.dgvTodos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpTodoDetails.SuspendLayout()
        Me.SuspendLayout()
        '
        'dgvTodos
        '
        Me.dgvTodos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvTodos.Dock = System.Windows.Forms.DockStyle.Top
        Me.dgvTodos.Location = New System.Drawing.Point(0, 0)
        Me.dgvTodos.Name = "dgvTodos"
        Me.dgvTodos.Size = New System.Drawing.Size(800, 150)
        Me.dgvTodos.TabIndex = 0
        '
        'grpTodoDetails
        '
        Me.grpTodoDetails.Controls.Add(Me.chkCompleted)
        Me.grpTodoDetails.Controls.Add(Me.dtpDueDate)
        Me.grpTodoDetails.Controls.Add(Me.Label4)
        Me.grpTodoDetails.Controls.Add(Me.cmbPriority)
        Me.grpTodoDetails.Controls.Add(Me.Label3)
        Me.grpTodoDetails.Controls.Add(Me.txtDescription)
        Me.grpTodoDetails.Controls.Add(Me.Label2)
        Me.grpTodoDetails.Controls.Add(Me.txtTitle)
        Me.grpTodoDetails.Controls.Add(Me.Label1)
        Me.grpTodoDetails.Location = New System.Drawing.Point(92, 226)
        Me.grpTodoDetails.Name = "grpTodoDetails"
        Me.grpTodoDetails.Size = New System.Drawing.Size(562, 160)
        Me.grpTodoDetails.TabIndex = 1
        Me.grpTodoDetails.TabStop = False
        Me.grpTodoDetails.Text = "Todo Details"
        '
        'chkCompleted
        '
        Me.chkCompleted.AutoSize = True
        Me.chkCompleted.Location = New System.Drawing.Point(205, 135)
        Me.chkCompleted.Name = "chkCompleted"
        Me.chkCompleted.Size = New System.Drawing.Size(76, 17)
        Me.chkCompleted.TabIndex = 8
        Me.chkCompleted.Text = "Completed"
        Me.chkCompleted.UseVisualStyleBackColor = True
        '
        'dtpDueDate
        '
        Me.dtpDueDate.Location = New System.Drawing.Point(205, 92)
        Me.dtpDueDate.Name = "dtpDueDate"
        Me.dtpDueDate.Size = New System.Drawing.Size(200, 20)
        Me.dtpDueDate.TabIndex = 7
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(202, 76)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(56, 13)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "Due Date:"
        '
        'cmbPriority
        '
        Me.cmbPriority.FormattingEnabled = True
        Me.cmbPriority.Location = New System.Drawing.Point(205, 42)
        Me.cmbPriority.Name = "cmbPriority"
        Me.cmbPriority.Size = New System.Drawing.Size(121, 21)
        Me.cmbPriority.TabIndex = 5
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(202, 20)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(41, 13)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Priority:"
        '
        'txtDescription
        '
        Me.txtDescription.Location = New System.Drawing.Point(10, 92)
        Me.txtDescription.Multiline = True
        Me.txtDescription.Name = "txtDescription"
        Me.txtDescription.Size = New System.Drawing.Size(100, 60)
        Me.txtDescription.TabIndex = 3
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(7, 76)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(63, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Description:"
        '
        'txtTitle
        '
        Me.txtTitle.Location = New System.Drawing.Point(10, 42)
        Me.txtTitle.MaxLength = 200
        Me.txtTitle.Name = "txtTitle"
        Me.txtTitle.Size = New System.Drawing.Size(100, 20)
        Me.txtTitle.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(7, 20)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(27, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Title"
        '
        'btnLoad
        '
        Me.btnLoad.Location = New System.Drawing.Point(98, 408)
        Me.btnLoad.Name = "btnLoad"
        Me.btnLoad.Size = New System.Drawing.Size(75, 23)
        Me.btnLoad.TabIndex = 2
        Me.btnLoad.Text = "Load Todos"
        Me.btnLoad.UseVisualStyleBackColor = True
        '
        'btnNew
        '
        Me.btnNew.Location = New System.Drawing.Point(179, 408)
        Me.btnNew.Name = "btnNew"
        Me.btnNew.Size = New System.Drawing.Size(75, 23)
        Me.btnNew.TabIndex = 3
        Me.btnNew.Text = "New"
        Me.btnNew.UseVisualStyleBackColor = True
        '
        'btnSave
        '
        Me.btnSave.Location = New System.Drawing.Point(260, 408)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(75, 23)
        Me.btnSave.TabIndex = 4
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'btnDelete
        '
        Me.btnDelete.Location = New System.Drawing.Point(343, 408)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(75, 23)
        Me.btnDelete.TabIndex = 5
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'btnMarkComplete
        '
        Me.btnMarkComplete.Location = New System.Drawing.Point(425, 408)
        Me.btnMarkComplete.Name = "btnMarkComplete"
        Me.btnMarkComplete.Size = New System.Drawing.Size(75, 23)
        Me.btnMarkComplete.TabIndex = 6
        Me.btnMarkComplete.Text = "Mark Complete"
        Me.btnMarkComplete.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btnMarkComplete)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.btnNew)
        Me.Controls.Add(Me.btnLoad)
        Me.Controls.Add(Me.grpTodoDetails)
        Me.Controls.Add(Me.dgvTodos)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.dgvTodos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpTodoDetails.ResumeLayout(False)
        Me.grpTodoDetails.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents dgvTodos As DataGridView
    Friend WithEvents grpTodoDetails As GroupBox
    Friend WithEvents Label4 As Label
    Friend WithEvents cmbPriority As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtDescription As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtTitle As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents chkCompleted As CheckBox
    Friend WithEvents dtpDueDate As DateTimePicker
    Friend WithEvents btnLoad As Button
    Friend WithEvents btnNew As Button
    Friend WithEvents btnSave As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnMarkComplete As Button
End Class
