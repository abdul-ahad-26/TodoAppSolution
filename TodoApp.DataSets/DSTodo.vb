Imports System.Data

Public Class DSTodo
    Inherits DataSet

    ' Table name constant
    Public Const TABLE_TODO As String = "Todo"

    ' Field name constants
    Public Const FIELD_TODOID As String = "TodoId"
    Public Const FIELD_TITLE As String = "Title"
    Public Const FIELD_DESCRIPTION As String = "Description"
    Public Const FIELD_ISCOMPLETED As String = "IsCompleted"
    Public Const FIELD_PRIORITY As String = "Priority"
    Public Const FIELD_DUEDATE As String = "DueDate"
    Public Const FIELD_CREATEDDATE As String = "CreatedDate"
    Public Const FIELD_MODIFIEDDATE As String = "ModifiedDate"
    Public Const FIELD_USERID As String = "UserId"

    Public Sub New()
        MyBase.New()
        BuildDataTables()
    End Sub

    Private Sub BuildDataTables()
        Dim table As New DataTable(TABLE_TODO)

        With table.Columns
            ' TodoId - Auto-increment column
            Dim colTodoId As DataColumn = .Add(FIELD_TODOID, GetType(System.Int32))
            colTodoId.AutoIncrement = True
            colTodoId.AutoIncrementSeed = -1
            colTodoId.AutoIncrementStep = -1
            colTodoId.ReadOnly = False

            .Add(FIELD_TITLE, GetType(System.String))
            .Add(FIELD_DESCRIPTION, GetType(System.String))
            .Add(FIELD_ISCOMPLETED, GetType(System.Boolean))
            .Add(FIELD_PRIORITY, GetType(System.Int32))
            .Add(FIELD_DUEDATE, GetType(System.DateTime))
            .Add(FIELD_CREATEDDATE, GetType(System.DateTime))
            .Add(FIELD_MODIFIEDDATE, GetType(System.DateTime))
            .Add(FIELD_USERID, GetType(System.Int32))
        End With

        ' Set primary key
        table.PrimaryKey = New DataColumn() {table.Columns(FIELD_TODOID)}

        ' Allow nulls for optional fields
        table.Columns(FIELD_DESCRIPTION).AllowDBNull = True
        table.Columns(FIELD_DUEDATE).AllowDBNull = True
        table.Columns(FIELD_CREATEDDATE).AllowDBNull = True
        table.Columns(FIELD_MODIFIEDDATE).AllowDBNull = True

        Me.Tables.Add(table)
    End Sub

End Class