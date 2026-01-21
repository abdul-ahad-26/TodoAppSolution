Imports System.Configuration
Imports System.Xml
Imports TodoApp.DataSets

Public Class Form1

    ' Current user ID (hardcoded for demo - in real app, get from login)
    Private Const CURRENT_USER_ID As Integer = 1

    ' Current dataset
    Private dsTodo As DSTodo
    Private currentTodoId As Integer = 0
    Private isEditMode As Boolean = False

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Initialize form
        Me.Text = "Todo Application"

        ' Setup DataGridView
        SetupDataGridView()

        ' Setup Priority ComboBox
        cmbPriority.Items.Clear()
        cmbPriority.Items.Add("Low")
        cmbPriority.Items.Add("Medium")
        cmbPriority.Items.Add("High")
        cmbPriority.SelectedIndex = 0

        ' Load todos on startup
        LoadTodos()

        ' Clear form
        ClearForm()
    End Sub

    Private Sub SetupDataGridView()
        dgvTodos.AutoGenerateColumns = False
        dgvTodos.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvTodos.MultiSelect = False
        dgvTodos.AllowUserToAddRows = False
        dgvTodos.ReadOnly = True

        ' Clear existing columns
        dgvTodos.Columns.Clear()

        ' Add columns
        dgvTodos.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "TodoId",
            .HeaderText = "ID",
            .DataPropertyName = DSTodo.FIELD_TODOID,
            .Width = 50
        })

        dgvTodos.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "Title",
            .HeaderText = "Title",
            .DataPropertyName = DSTodo.FIELD_TITLE,
            .Width = 200
        })

        dgvTodos.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "Description",
            .HeaderText = "Description",
            .DataPropertyName = DSTodo.FIELD_DESCRIPTION,
            .Width = 250
        })

        dgvTodos.Columns.Add(New DataGridViewCheckBoxColumn With {
            .Name = "IsCompleted",
            .HeaderText = "Completed",
            .DataPropertyName = DSTodo.FIELD_ISCOMPLETED,
            .Width = 80
        })

        dgvTodos.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "Priority",
            .HeaderText = "Priority",
            .DataPropertyName = DSTodo.FIELD_PRIORITY,
            .Width = 80
        })

        dgvTodos.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "DueDate",
            .HeaderText = "Due Date",
            .DataPropertyName = DSTodo.FIELD_DUEDATE,
            .Width = 100,
            .DefaultCellStyle = New DataGridViewCellStyle With {.Format = "MM/dd/yyyy"}
        })
    End Sub

    ' Load all todos from web service
    Private Sub btnLoad_Click(sender As Object, e As EventArgs) Handles btnLoad.Click
        LoadTodos()
    End Sub

    Private Sub LoadTodos()
        Try
            Me.Cursor = Cursors.WaitCursor

            ' Create web service proxy
            Dim ws As New WSTodoService.wsTodo()
            ws.Url = ConfigurationManager.AppSettings("WebServiceURL")

            ' Call web service
            Dim encryptedData As String = ws.GetAllTodos(CURRENT_USER_ID)

            ' Decrypt response
            Dim decryptedXml As String = EncDec.Decrypt(encryptedData)

            ' Deserialize to DataSet
            dsTodo = New DSTodo()
            dsTodo.ReadXml(New IO.StringReader(decryptedXml))

            ' Bind to grid
            dgvTodos.DataSource = dsTodo.Tables(DSTodo.TABLE_TODO)

            MessageBox.Show("Loaded " & dsTodo.Tables(DSTodo.TABLE_TODO).Rows.Count & " todos", "Success")

        Catch ex As Exception
            MessageBox.Show("Error loading todos: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Me.Cursor = Cursors.Default
        End Try
    End Sub

    ' New button - Clear form for new entry
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        ClearForm()
        isEditMode = False
        currentTodoId = 0
        txtTitle.Focus()
    End Sub

    ' Save button - Create or Update todo
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        ' Validate input
        If String.IsNullOrWhiteSpace(txtTitle.Text) Then
            MessageBox.Show("Please enter a title", "Validation Error")
            txtTitle.Focus()
            Return
        End If

        If isEditMode Then
            UpdateTodo()
        Else
            CreateTodo()
        End If
    End Sub

    Private Sub CreateTodo()
        Try
            Me.Cursor = Cursors.WaitCursor

            ' Create new todo dataset
            Dim dsNewTodo As New DSTodo()
            Dim row As DataRow = dsNewTodo.Tables(DSTodo.TABLE_TODO).NewRow()

            row(DSTodo.FIELD_TITLE) = txtTitle.Text.Trim()
            row(DSTodo.FIELD_DESCRIPTION) = If(String.IsNullOrWhiteSpace(txtDescription.Text), DBNull.Value, txtDescription.Text.Trim())
            row(DSTodo.FIELD_ISCOMPLETED) = chkCompleted.Checked
            row(DSTodo.FIELD_PRIORITY) = cmbPriority.SelectedIndex
            row(DSTodo.FIELD_DUEDATE) = dtpDueDate.Value
            row(DSTodo.FIELD_USERID) = CURRENT_USER_ID

            dsNewTodo.Tables(DSTodo.TABLE_TODO).Rows.Add(row)

            ' Serialize to XML
            Dim xmlString As New System.Text.StringBuilder
            Dim xmlWriter As New XmlTextWriter(New IO.StringWriter(xmlString))
            dsNewTodo.WriteXml(xmlWriter, XmlWriteMode.DiffGram)

            ' Encrypt
            Dim encryptedData As String = EncDec.Encrypt(xmlString.ToString())

            ' Call web service
            Dim ws As New WSTodoService.wsTodo()
            ws.Url = ConfigurationManager.AppSettings("WebServiceURL")
            Dim newTodoId As String = ws.CreateTodo(encryptedData)

            If Not String.IsNullOrEmpty(newTodoId) Then
                MessageBox.Show("Todo created successfully! ID: " & newTodoId, "Success")
                LoadTodos() ' Refresh list
                ClearForm()
            Else
                MessageBox.Show("Failed to create todo", "Error")
            End If

        Catch ex As Exception
            MessageBox.Show("Error creating todo: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Me.Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub UpdateTodo()
        Try
            Me.Cursor = Cursors.WaitCursor

            ' Create todo dataset with updated values
            Dim dsUpdateTodo As New DSTodo()
            Dim row As DataRow = dsUpdateTodo.Tables(DSTodo.TABLE_TODO).NewRow()

            row(DSTodo.FIELD_TODOID) = currentTodoId
            row(DSTodo.FIELD_TITLE) = txtTitle.Text.Trim()
            row(DSTodo.FIELD_DESCRIPTION) = If(String.IsNullOrWhiteSpace(txtDescription.Text), DBNull.Value, txtDescription.Text.Trim())
            row(DSTodo.FIELD_ISCOMPLETED) = chkCompleted.Checked
            row(DSTodo.FIELD_PRIORITY) = cmbPriority.SelectedIndex
            row(DSTodo.FIELD_DUEDATE) = dtpDueDate.Value
            row(DSTodo.FIELD_USERID) = CURRENT_USER_ID

            dsUpdateTodo.Tables(DSTodo.TABLE_TODO).Rows.Add(row)

            ' Serialize to XML
            Dim xmlString As New System.Text.StringBuilder
            Dim xmlWriter As New XmlTextWriter(New IO.StringWriter(xmlString))
            dsUpdateTodo.WriteXml(xmlWriter, XmlWriteMode.DiffGram)

            ' Encrypt
            Dim encryptedData As String = EncDec.Encrypt(xmlString.ToString())

            ' Call web service
            Dim ws As New WSTodoService.wsTodo()
            ws.Url = ConfigurationManager.AppSettings("WebServiceURL")
            Dim success As Boolean = ws.UpdateTodo(encryptedData)

            If success Then
                MessageBox.Show("Todo updated successfully!", "Success")
                LoadTodos() ' Refresh list
                ClearForm()
                isEditMode = False
                currentTodoId = 0
            Else
                MessageBox.Show("Failed to update todo", "Error")
            End If

        Catch ex As Exception
            MessageBox.Show("Error updating todo: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Me.Cursor = Cursors.Default
        End Try
    End Sub

    ' When user clicks on a row in DataGridView, load it into the form
    Private Sub dgvTodos_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTodos.CellClick
        If e.RowIndex >= 0 Then
            LoadTodoToForm(e.RowIndex)
        End If
    End Sub

    Private Sub LoadTodoToForm(rowIndex As Integer)
        Try
            Dim row As DataGridViewRow = dgvTodos.Rows(rowIndex)

            currentTodoId = CInt(row.Cells("TodoId").Value)
            txtTitle.Text = row.Cells("Title").Value.ToString()
            txtDescription.Text = If(IsDBNull(row.Cells("Description").Value), "", row.Cells("Description").Value.ToString())
            chkCompleted.Checked = CBool(row.Cells("IsCompleted").Value)
            cmbPriority.SelectedIndex = CInt(row.Cells("Priority").Value)

            If Not IsDBNull(row.Cells("DueDate").Value) Then
                dtpDueDate.Value = CDate(row.Cells("DueDate").Value)
            Else
                dtpDueDate.Value = DateTime.Now
            End If

            isEditMode = True

        Catch ex As Exception
            MessageBox.Show("Error loading todo: " & ex.Message, "Error")
        End Try
    End Sub

    ' Mark selected todo as complete
    Private Sub btnMarkComplete_Click(sender As Object, e As EventArgs) Handles btnMarkComplete.Click
        Try
            If dgvTodos.SelectedRows.Count = 0 Then
                MessageBox.Show("Please select a todo to mark as complete", "Info")
                Return
            End If

            Dim selectedRow As DataGridViewRow = dgvTodos.SelectedRows(0)
            Dim todoId As Integer = CInt(selectedRow.Cells("TodoId").Value)

            Me.Cursor = Cursors.WaitCursor

            ' Call web service
            Dim ws As New WSTodoService.wsTodo()
            ws.Url = ConfigurationManager.AppSettings("WebServiceURL")
            Dim success As Boolean = ws.MarkAsComplete(todoId)

            If success Then
                MessageBox.Show("Todo marked as complete!", "Success")
                LoadTodos() ' Refresh list
                ClearForm()
            Else
                MessageBox.Show("Failed to mark todo as complete", "Error")
            End If

        Catch ex As Exception
            MessageBox.Show("Error marking todo complete: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Me.Cursor = Cursors.Default
        End Try
    End Sub

    ' Delete selected todo
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            If dgvTodos.SelectedRows.Count = 0 Then
                MessageBox.Show("Please select a todo to delete", "Info")
                Return
            End If

            Dim selectedRow As DataGridViewRow = dgvTodos.SelectedRows(0)
            Dim todoId As Integer = CInt(selectedRow.Cells("TodoId").Value)
            Dim title As String = selectedRow.Cells("Title").Value.ToString()

            Dim result As DialogResult = MessageBox.Show(
                "Are you sure you want to delete: " & title & "?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question)

            If result = DialogResult.No Then
                Return
            End If

            Me.Cursor = Cursors.WaitCursor

            ' Call web service
            Dim ws As New WSTodoService.wsTodo()
            ws.Url = ConfigurationManager.AppSettings("WebServiceURL")
            Dim success As Boolean = ws.DeleteTodo(todoId)

            If success Then
                MessageBox.Show("Todo deleted successfully!", "Success")
                LoadTodos() ' Refresh list
                ClearForm()
            Else
                MessageBox.Show("Failed to delete todo", "Error")
            End If

        Catch ex As Exception
            MessageBox.Show("Error deleting todo: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Me.Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub ClearForm()
        txtTitle.Clear()
        txtDescription.Clear()
        chkCompleted.Checked = False
        cmbPriority.SelectedIndex = 0
        dtpDueDate.Value = DateTime.Now
        currentTodoId = 0
        isEditMode = False
    End Sub

End Class