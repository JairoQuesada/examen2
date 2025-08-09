Public Class Cliente
    Inherits Persona

    Public Property ClienteId As Integer

    Public Sub New()
    End Sub

    Public Sub New(clienteId As Integer, nombre As String, apellido As String, correo As String, telefono As String)
        MyBase.New(nombre, apellido, correo, telefono)
        Me.ClienteId = clienteId
    End Sub
End Class
