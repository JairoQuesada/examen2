<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Registro.aspx.vb" Inherits="examen2.Registro" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-5">
        <div class="row justify-content-center">
            <div class="col-md-5">
                <div class="card shadow-lg border-0 rounded-3">
                    <div class="card-header text-center bg-primary text-white">
                        <h3>Registro de Usuario</h3>
                    </div>
                    <div class="card-body p-4">
                        <div class="mb-3">
                            <label for="txtNombre" class="form-label">Nombre</label>
                            <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" placeholder="Ingrese su nombre"></asp:TextBox>
                            <asp:RequiredFieldValidator
                                ID="rfvNombre"
                                runat="server"
                                ControlToValidate="txtNombre"
                                ErrorMessage="El nombre es obligatorio."
                                CssClass="text-danger"
                                Display="Dynamic">
                            </asp:RequiredFieldValidator>
                        </div>

                        <div class="mb-3">
                            <label for="txtApellido" class="form-label">Apellido</label>
                            <asp:TextBox ID="txtApellido" runat="server" CssClass="form-control" placeholder="Ingrese su apellido"></asp:TextBox>
                            <asp:RequiredFieldValidator
                                ID="rfvApellido"
                                runat="server"
                                ControlToValidate="txtApellido"
                                ErrorMessage="El apellido es obligatorio."
                                CssClass="text-danger"
                                Display="Dynamic">
                            </asp:RequiredFieldValidator>
                        </div>

                        <div class="mb-3">
                            <label for="txtEmail" class="form-label">Email</label>
                            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="ejemplo@correo.com" TextMode="Email"></asp:TextBox>
                            <asp:RequiredFieldValidator
                                ID="rfvEmail"
                                runat="server"
                                ControlToValidate="txtEmail"
                                ErrorMessage="El email es obligatorio."
                                CssClass="text-danger"
                                Display="Dynamic">
                            </asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator
                                ID="revEmail"
                                runat="server"
                                ControlToValidate="txtEmail"
                                ErrorMessage="Formato de email inválido."
                                CssClass="text-danger"
                                Display="Dynamic"
                                ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$">
                            </asp:RegularExpressionValidator>
                        </div>

                        <div class="mb-3">
                            <label for="txtPass" class="form-label">Contraseña</label>
                            <asp:TextBox ID="txtPass" runat="server" CssClass="form-control" placeholder="Ingrese su contraseña" TextMode="Password"></asp:TextBox>
                            <asp:RequiredFieldValidator
                                ID="rfvPass"
                                runat="server"
                                ControlToValidate="txtPass"
                                ErrorMessage="La contraseña es obligatoria."
                                CssClass="text-danger"
                                Display="Dynamic">
                            </asp:RequiredFieldValidator>
                        </div>

                        <asp:Label ID="lblError" runat="server" CssClass="text-danger d-block mb-3" Visible="False"></asp:Label>
                        <div class="d-grid">
                            <asp:Button ID="btnRegistrar" runat="server" Text="Registrar" CssClass="btn btn-success" />
                        </div>
                    </div>

                    <div class="card-footer text-center">
                        <a href="Login.aspx" class="text-decoration-none">¿Ya tienes cuenta? Inicia sesión</a>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
