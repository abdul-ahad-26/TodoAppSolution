Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.ComponentModel
Imports System.Xml
Imports TodoApp.DataSets
Imports TodoApp.MiddleLayer.BLL

<System.Web.Services.WebService(Namespace:="http://todoapp.com/webservices/")>
<System.Web.Services.WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)>
<ToolboxItem(False)>
Public Class wsTodo
    Inherits System.Web.Services.WebService

    ' Test method to verify web service is working
    <WebMethod()>
    Public Function HelloWorld() As String
        Return "Todo Web Service is running!"
    End Function

    ' Get all todos for a user (returns encrypted XML)
    <WebMethod()>
    Public Function GetAllTodos(ByVal userId As Integer) As String
        Try
            Dim dsTodo As DSTodo

            ' Call BLL
            Dim bllTodo As New BLLTodo()
            dsTodo = bllTodo.GetAllTodos(userId)

            ' Serialize to XML
            Dim xmlString As New System.Text.StringBuilder
            Dim xmlWriter As New XmlTextWriter(New IO.StringWriter(xmlString))
            dsTodo.WriteXml(xmlWriter, XmlWriteMode.DiffGram)

            ' Encrypt and return
            Return EncDec.Encrypt(xmlString.ToString())

        Catch ex As Exception
            Throw New SoapException("Error getting todos: " & ex.Message, SoapException.ServerFaultCode, ex)
        End Try
    End Function

    ' Get single todo by ID (returns encrypted XML)
    <WebMethod()>
    Public Function GetTodoById(ByVal todoId As Integer) As String
        Try
            Dim dsTodo As DSTodo

            Dim bllTodo As New BLLTodo()
            dsTodo = bllTodo.GetTodoById(todoId)

            Dim xmlString As New System.Text.StringBuilder
            Dim xmlWriter As New XmlTextWriter(New IO.StringWriter(xmlString))
            dsTodo.WriteXml(xmlWriter, XmlWriteMode.DiffGram)

            Return EncDec.Encrypt(xmlString.ToString())

        Catch ex As Exception
            Throw New SoapException("Error getting todo: " & ex.Message, SoapException.ServerFaultCode, ex)
        End Try
    End Function

    ' Create new todo (accepts encrypted XML, returns TodoId)
    <WebMethod()>
    Public Function CreateTodo(ByVal encryptedTodoData As String) As String
        Try
            ' Decrypt incoming data
            Dim decryptedXml As String = EncDec.Decrypt(encryptedTodoData)

            ' Deserialize to DataSet
            Dim dsTodo As New DSTodo()
            dsTodo.ReadXml(New IO.StringReader(decryptedXml))

            ' Call BLL to create
            Dim bllTodo As New BLLTodo()
            Dim success As Boolean = bllTodo.CreateTodo(dsTodo)

            If success Then
                ' Return the generated TodoId
                Return dsTodo.Tables(dsTodo.TABLE_TODO).Rows(0)(dsTodo.FIELD_TODOID).ToString()
            Else
                Return ""
            End If

        Catch ex As Exception
            Throw New SoapException("Error creating todo: " & ex.Message, SoapException.ServerFaultCode, ex)
        End Try
    End Function

    ' Update existing todo (accepts encrypted XML)
    <WebMethod()>
    Public Function UpdateTodo(ByVal encryptedTodoData As String) As Boolean
        Try
            Dim decryptedXml As String = EncDec.Decrypt(encryptedTodoData)

            Dim dsTodo As New DSTodo()
            dsTodo.ReadXml(New IO.StringReader(decryptedXml))

            Dim bllTodo As New BLLTodo()
            Return bllTodo.UpdateTodo(dsTodo)

        Catch ex As Exception
            Throw New SoapException("Error updating todo: " & ex.Message, SoapException.ServerFaultCode, ex)
        End Try
    End Function

    ' Delete todo
    <WebMethod()>
    Public Function DeleteTodo(ByVal todoId As Integer) As Boolean
        Try
            Dim bllTodo As New BLLTodo()
            Return bllTodo.DeleteTodo(todoId)

        Catch ex As Exception
            Throw New SoapException("Error deleting todo: " & ex.Message, SoapException.ServerFaultCode, ex)
        End Try
    End Function

    ' Mark todo as complete
    <WebMethod()>
    Public Function MarkAsComplete(ByVal todoId As Integer) As Boolean
        Try
            Dim bllTodo As New BLLTodo()
            Return bllTodo.MarkAsComplete(todoId)

        Catch ex As Exception
            Throw New SoapException("Error marking todo complete: " & ex.Message, SoapException.ServerFaultCode, ex)
        End Try
    End Function

End Class