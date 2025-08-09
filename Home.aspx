<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Home.aspx.vb" Inherits="examen2.Home" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Bienvenido</h1>
    <asp:Label ID="lblNombre" runat="server" Text=""></asp:Label>
    <asp:Label ID="lblEmail" runat="server" Text=""></asp:Label>


    <a href="Clientes.aspx">Gestionar Clientes</a>
</asp:Content>
