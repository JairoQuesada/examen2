Imports System.Data.SqlClient

Public Class ClienteRepository
    Private ReadOnly dbHelper As New DatabaseHelper()

    'obtner todos los clientes
    Public Function ObtenerTodos() As DataTable
        Dim sql As String = "SELECT ClienteId, Nombre, Apellidos, Email, Telefono FROM Clientes"
        Return dbHelper.ExecuteQuery(sql)
    End Function

    'Crear
    Public Function Crear(cliente As Cliente) As String
        Try
            Dim sql As String = "INSERT INTO Clientes (Nombre, Apellidos, Email, Telefono) VALUES (@Nombre, @Apellidos, @Email, @Telefono)"
            Dim parametros As New List(Of SqlParameter) From {
                dbHelper.CreateParameter("@Nombre", cliente.Nombre),
                dbHelper.CreateParameter("@Apellidos", cliente.Apellidos),
                dbHelper.CreateParameter("@Email", cliente.Email),
                dbHelper.CreateParameter("@Telefono", cliente.Telefono)
            }
            If dbHelper.ExecuteNonQuery(sql, parametros) Then
                Return "Cliente creado correctamente."
            Else
                Return "Error al crear el cliente."
            End If
        Catch ex As Exception
            Return "Error al crear el cliente: " & ex.Message
        End Try
    End Function

    'actualzar 
    Public Function Actualizar(id As Integer, cliente As Cliente) As String
        Try
            Dim sql As String = "UPDATE Clientes SET Nombre=@Nombre, Apellidos=@Apellidos, Email=@Email, Telefono=@Telefono WHERE ClienteId=@ClienteId"
            Dim parametros As New List(Of SqlParameter) From {
                dbHelper.CreateParameter("@Nombre", cliente.Nombre),
                dbHelper.CreateParameter("@Apellidos", cliente.Apellidos),
                dbHelper.CreateParameter("@Email", cliente.Email),
                dbHelper.CreateParameter("@Telefono", cliente.Telefono),
                dbHelper.CreateParameter("@ClienteId", id)
            }
            If dbHelper.ExecuteNonQuery(sql, parametros) Then
                Return "Cliente actualizado correctamente."
            Else
                Return "Error al actualizar el cliente."
            End If
        Catch ex As Exception
            Return "Error al actualizar el cliente: " & ex.Message
        End Try
    End Function

    'Eliminar
    Public Function Eliminar(id As Integer) As String
        Try
            Dim sql As String = "DELETE FROM Clientes WHERE ClienteId=@ClienteId"
            Dim parametros As New List(Of SqlParameter) From {
                dbHelper.CreateParameter("@ClienteId", id)
            }
            If dbHelper.ExecuteNonQuery(sql, parametros) Then
                Return "Cliente eliminado correctamente."
            Else
                Return "Error al eliminar el cliente."
            End If
        Catch ex As Exception
            Return "Excepción al eliminar el cliente: " & ex.Message
        End Try
    End Function
End Class
