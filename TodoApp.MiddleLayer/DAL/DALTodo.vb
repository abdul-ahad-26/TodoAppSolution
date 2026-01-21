Imports System.Data.SqlClient
Imports System.Configuration
Imports TodoApp.DataSets

Namespace DAL

    Public Class DALTodo
        Implements IDisposable

        Private DA As SqlDataAdapter
        Private loadCommand As SqlCommand
        Private insertCommand As SqlCommand
        Private updateCommand As SqlCommand
        Private deleteCommand As SqlCommand

        ' Transaction support
        Private objTransaction As SqlTransaction = Nothing
        Private objConnection As SqlConnection = Nothing

        ' Parameter names
        Private Const PARM_TODOID As String = "@TodoId"
        Private Const PARM_TITLE As String = "@Title"
        Private Const PARM_DESCRIPTION As String = "@Description"
        Private Const PARM_ISCOMPLETED As String = "@IsCompleted"
        Private Const PARM_PRIORITY As String = "@Priority"
        Private Const PARM_DUEDATE As String = "@DueDate"
        Private Const PARM_USERID As String = "@UserId"

        ' Get connection string from config
        Private Function GetConnectionString() As String
            Return ConfigurationManager.ConnectionStrings("TodoConnectionString").ConnectionString
        End Function

        ' Constructor for normal operations
        Public Sub New()
            MyBase.New()
            DA = New SqlDataAdapter()
            DA.TableMappings.Add("Table", DSTodo.TABLE_TODO)
        End Sub

        ' Constructor for transaction support
        Public Sub New(ByRef objTransaction As SqlTransaction, ByRef objConnection As SqlConnection)
            MyBase.New()
            DA = New SqlDataAdapter()
            DA.TableMappings.Add("Table", DSTodo.TABLE_TODO)
            Me.objTransaction = objTransaction
            Me.objConnection = objConnection
        End Sub

        ' Load all todos for a user
        Public Function LoadAllTodos(ByVal userId As Integer) As DSTodo
            Dim objDSTodo As New DSTodo()

            DA.SelectCommand = GetLoadAllCommand()
            DA.SelectCommand.Parameters(PARM_USERID).Value = userId
            DA.Fill(objDSTodo)

            Return objDSTodo
        End Function

        Private Function GetLoadAllCommand() As SqlCommand
            If loadCommand Is Nothing Then
                loadCommand = New SqlCommand("TodoGetAll", New SqlConnection(GetConnectionString()))
                loadCommand.CommandType = CommandType.StoredProcedure

                With loadCommand.Parameters
                    .Add(New SqlParameter(PARM_USERID, SqlDbType.Int))
                End With
            End If
            Return loadCommand
        End Function

        ' Load single todo by ID
        Public Function LoadTodoById(ByVal todoId As Integer) As DSTodo
            Dim objDSTodo As New DSTodo()
            Dim cmd As New SqlCommand("TodoGetById", New SqlConnection(GetConnectionString()))
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.Add(New SqlParameter(PARM_TODOID, SqlDbType.Int)).Value = todoId

            Dim adapter As New SqlDataAdapter(cmd)
            adapter.TableMappings.Add("Table", DSTodo.TABLE_TODO)
            adapter.Fill(objDSTodo)

            Return objDSTodo
        End Function

        ' Insert new todo
        Public Function InsertTodo(ByRef objDSTodo As DSTodo) As Boolean
            DA.InsertCommand = GetInsertCommand()

            Dim row As DataRow = objDSTodo.Tables(DSTodo.TABLE_TODO).Rows(0)

            ' Map parameters
            DA.InsertCommand.Parameters(PARM_TITLE).Value = row(DSTodo.FIELD_TITLE)
            DA.InsertCommand.Parameters(PARM_DESCRIPTION).Value =
                If(IsDBNull(row(DSTodo.FIELD_DESCRIPTION)), DBNull.Value, row(DSTodo.FIELD_DESCRIPTION))
            DA.InsertCommand.Parameters(PARM_ISCOMPLETED).Value = row(DSTodo.FIELD_ISCOMPLETED)
            DA.InsertCommand.Parameters(PARM_PRIORITY).Value = row(DSTodo.FIELD_PRIORITY)
            DA.InsertCommand.Parameters(PARM_DUEDATE).Value =
                If(IsDBNull(row(DSTodo.FIELD_DUEDATE)), DBNull.Value, row(DSTodo.FIELD_DUEDATE))
            DA.InsertCommand.Parameters(PARM_USERID).Value = row(DSTodo.FIELD_USERID)

            ' Use transaction if available
            If Not objTransaction Is Nothing Then
                DA.InsertCommand.Connection = objConnection
                DA.InsertCommand.Transaction = objTransaction
            End If

            DA.Update(objDSTodo)

            ' Get generated ID
            row(DSTodo.FIELD_TODOID) = DA.InsertCommand.Parameters(PARM_TODOID).Value

            Return True
        End Function

        Private Function GetInsertCommand() As SqlCommand
            If insertCommand Is Nothing Then
                insertCommand = New SqlCommand("TodoInsert", New SqlConnection(GetConnectionString()))
                insertCommand.CommandType = CommandType.StoredProcedure

                With insertCommand.Parameters
                    .Add(New SqlParameter(PARM_TODOID, SqlDbType.Int))
                    .Item(PARM_TODOID).Direction = ParameterDirection.Output

                    .Add(New SqlParameter(PARM_TITLE, SqlDbType.NVarChar, 200))
                    .Item(PARM_TITLE).SourceColumn = DSTodo.FIELD_TITLE

                    .Add(New SqlParameter(PARM_DESCRIPTION, SqlDbType.NVarChar))
                    .Item(PARM_DESCRIPTION).SourceColumn = DSTodo.FIELD_DESCRIPTION

                    .Add(New SqlParameter(PARM_ISCOMPLETED, SqlDbType.Bit))
                    .Item(PARM_ISCOMPLETED).SourceColumn = DSTodo.FIELD_ISCOMPLETED

                    .Add(New SqlParameter(PARM_PRIORITY, SqlDbType.Int))
                    .Item(PARM_PRIORITY).SourceColumn = DSTodo.FIELD_PRIORITY

                    .Add(New SqlParameter(PARM_DUEDATE, SqlDbType.DateTime))
                    .Item(PARM_DUEDATE).SourceColumn = DSTodo.FIELD_DUEDATE

                    .Add(New SqlParameter(PARM_USERID, SqlDbType.Int))
                    .Item(PARM_USERID).SourceColumn = DSTodo.FIELD_USERID
                End With
            End If
            Return insertCommand
        End Function

        ' Update existing todo
        ' Update existing todo
        Public Function UpdateTodo(ByRef objDSTodo As DSTodo) As Boolean
            If objDSTodo.Tables(DSTodo.TABLE_TODO).Rows.Count = 0 Then
                Throw New Exception("No data to update")
            End If

            Dim row As DataRow = objDSTodo.Tables(DSTodo.TABLE_TODO).Rows(0)

            ' Create command
            Dim cmd As SqlCommand = GetUpdateCommand()

            ' Set parameters
            cmd.Parameters(PARM_TODOID).Value = row(DSTodo.FIELD_TODOID)
            cmd.Parameters(PARM_TITLE).Value = row(DSTodo.FIELD_TITLE)
            cmd.Parameters(PARM_DESCRIPTION).Value =
          If(IsDBNull(row(DSTodo.FIELD_DESCRIPTION)), DBNull.Value, row(DSTodo.FIELD_DESCRIPTION))
            cmd.Parameters(PARM_ISCOMPLETED).Value = row(DSTodo.FIELD_ISCOMPLETED)
            cmd.Parameters(PARM_PRIORITY).Value = row(DSTodo.FIELD_PRIORITY)
            cmd.Parameters(PARM_DUEDATE).Value =
          If(IsDBNull(row(DSTodo.FIELD_DUEDATE)), DBNull.Value, row(DSTodo.FIELD_DUEDATE))

            ' Execute
            If Not objTransaction Is Nothing Then
                cmd.Connection = objConnection
                cmd.Transaction = objTransaction
                cmd.ExecuteNonQuery()
            Else
                cmd.Connection.Open()
                cmd.ExecuteNonQuery()
                cmd.Connection.Close()
            End If

            Return True
        End Function
        Private Function GetUpdateCommand() As SqlCommand
            ' Always create a new command (don't cache it)
            Dim cmd As New SqlCommand("TodoUpdate", New SqlConnection(GetConnectionString()))
            cmd.CommandType = CommandType.StoredProcedure

            With cmd.Parameters
                .Add(New SqlParameter(PARM_TODOID, SqlDbType.Int))
                .Add(New SqlParameter(PARM_TITLE, SqlDbType.NVarChar, 200))
                .Add(New SqlParameter(PARM_DESCRIPTION, SqlDbType.NVarChar))
                .Add(New SqlParameter(PARM_ISCOMPLETED, SqlDbType.Bit))
                .Add(New SqlParameter(PARM_PRIORITY, SqlDbType.Int))
                .Add(New SqlParameter(PARM_DUEDATE, SqlDbType.DateTime))
            End With

            Return cmd
        End Function
        ' Delete todo
        Public Function DeleteTodo(ByVal todoId As Integer) As Boolean
            DA.DeleteCommand = GetDeleteCommand()
            DA.DeleteCommand.Parameters(PARM_TODOID).Value = todoId

            If Not objTransaction Is Nothing Then
                DA.DeleteCommand.Connection = objConnection
                DA.DeleteCommand.Transaction = objTransaction
            Else
                DA.DeleteCommand.Connection.Open()
            End If

            DA.DeleteCommand.ExecuteNonQuery()

            If objTransaction Is Nothing Then
                DA.DeleteCommand.Connection.Close()
            End If

            Return True
        End Function

        Private Function GetDeleteCommand() As SqlCommand
            If deleteCommand Is Nothing Then
                deleteCommand = New SqlCommand("TodoDelete", New SqlConnection(GetConnectionString()))
                deleteCommand.CommandType = CommandType.StoredProcedure

                With deleteCommand.Parameters
                    .Add(New SqlParameter(PARM_TODOID, SqlDbType.Int))
                End With
            End If
            Return deleteCommand
        End Function

        ' Mark as complete
        Public Function MarkAsComplete(ByVal todoId As Integer) As Boolean
            Dim cmd As New SqlCommand("TodoMarkComplete", New SqlConnection(GetConnectionString()))
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.Add(New SqlParameter(PARM_TODOID, SqlDbType.Int)).Value = todoId

            cmd.Connection.Open()
            cmd.ExecuteNonQuery()
            cmd.Connection.Close()

            Return True
        End Function

        Public Sub Dispose() Implements IDisposable.Dispose
            If DA IsNot Nothing Then DA.Dispose()
            If loadCommand IsNot Nothing Then loadCommand.Dispose()
            If insertCommand IsNot Nothing Then insertCommand.Dispose()
            If updateCommand IsNot Nothing Then updateCommand.Dispose()
            If deleteCommand IsNot Nothing Then deleteCommand.Dispose()
        End Sub
    End Class

End Namespace