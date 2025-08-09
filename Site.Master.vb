Public Class SiteMaster
    Inherits MasterPage
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If Session("UsuarioId") Is Nothing Then
            phLogin.Visible = True
            phLogout.Visible = False
            phRegistro.Visible = False
        Else
            ' Usuario logeado
            phLogin.Visible = False
            phLogout.Visible = True
            phRegistro.Visible = True
        End If
    End Sub

    Protected Sub btnCerrarSesion_Click(sender As Object, e As EventArgs)
        'se limpian las session
        Session.Clear()
        Session.Abandon()

        'se va al login
        Response.Redirect("Login.aspx")
    End Sub
End Class