Public Class Persona
    Public Property Nombre As String
    Public Property Apellidos As String
    Public Property Email As String
    Public Property Telefono As String

    'Constructor vacio
    Public Sub New()
    End Sub

    Public Sub New(nombre As String, apellido As String, correo As String, telefono As String)
        Me.Nombre = nombre
        Me.Apellidos = apellido
        Me.Email = correo
        Me.Telefono = telefono
    End Sub
End Class
