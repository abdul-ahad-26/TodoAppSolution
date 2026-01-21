Imports System.Data.SqlClient
Imports TodoApp.DataSets
Imports TodoApp.MiddleLayer.DAL

Namespace BLL

    Public Class BLLTodo

        ' Get all todos for a user
        Public Function GetAllTodos(ByVal userId As Integer) As DSTodo
            Try
                Dim objDSTodo As DSTodo

                Using dal As New DALTodo()
                    objDSTodo = dal.LoadAllTodos(userId)
                End Using

                Return objDSTodo
            Catch ex As Exception
                Throw ex
            End Try
        End Function

        ' Get single todo
        Public Function GetTodoById(ByVal todoId As Integer) As DSTodo
            Try
                Using dal As New DALTodo()
                    Return dal.LoadTodoById(todoId)
                End Using
            Catch ex As Exception
                Throw ex
            End Try
        End Function

        ' Create new todo
        Public Function CreateTodo(ByRef objDSTodo As DSTodo) As Boolean
            Try
                ' Validation
                ValidateTodo(objDSTodo)

                ' Set default values
                Dim row As DataRow = objDSTodo.Tables(DSTodo.TABLE_TODO).Rows(0)
                If IsDBNull(row(DSTodo.FIELD_ISCOMPLETED)) Then
                    row(DSTodo.FIELD_ISCOMPLETED) = False
                End If
                If IsDBNull(row(DSTodo.FIELD_PRIORITY)) Then
                    row(DSTodo.FIELD_PRIORITY) = 0
                End If

                ' Insert via DAL
                Using dal As New DALTodo()
                    Return dal.InsertTodo(objDSTodo)
                End Using
            Catch ex As Exception
                Throw ex
            End Try
        End Function

        ' Update existing todo
        Public Function UpdateTodo(ByRef objDSTodo As DSTodo) As Boolean
            Try
                ValidateTodo(objDSTodo)

                Using dal As New DALTodo()
                    Return dal.UpdateTodo(objDSTodo)
                End Using
            Catch ex As Exception
                Throw ex
            End Try
        End Function

        ' Delete todo
        Public Function DeleteTodo(ByVal todoId As Integer) As Boolean
            Try
                Using dal As New DALTodo()
                    Return dal.DeleteTodo(todoId)
                End Using
            Catch ex As Exception
                Throw ex
            End Try
        End Function

        ' Mark todo as complete
        Public Function MarkAsComplete(ByVal todoId As Integer) As Boolean
            Try
                Using dal As New DALTodo()
                    Return dal.MarkAsComplete(todoId)
                End Using
            Catch ex As Exception
                Throw ex
            End Try
        End Function

        ' Validation logic
        Private Sub ValidateTodo(ByRef objDSTodo As DSTodo)
            If objDSTodo.Tables(DSTodo.TABLE_TODO).Rows.Count = 0 Then
                Throw New Exception("No todo data provided")
            End If

            Dim row As DataRow = objDSTodo.Tables(DSTodo.TABLE_TODO).Rows(0)

            ' Validate title
            If IsDBNull(row(DSTodo.FIELD_TITLE)) OrElse String.IsNullOrWhiteSpace(row(DSTodo.FIELD_TITLE).ToString()) Then
                Throw New Exception("Title is required")
            End If

            If row(DSTodo.FIELD_TITLE).ToString().Length > 200 Then
                Throw New Exception("Title cannot exceed 200 characters")
            End If

            ' Validate user ID
            If IsDBNull(row(DSTodo.FIELD_USERID)) OrElse CInt(row(DSTodo.FIELD_USERID)) <= 0 Then
                Throw New Exception("Valid User ID is required")
            End If

            ' Validate priority
            If Not IsDBNull(row(DSTodo.FIELD_PRIORITY)) Then
                Dim priority As Integer = CInt(row(DSTodo.FIELD_PRIORITY))
                If priority < 0 Or priority > 2 Then
                    Throw New Exception("Priority must be 0 (Low), 1 (Medium), or 2 (High)")
                End If
            End If
        End Sub
    End Class

End Namespace