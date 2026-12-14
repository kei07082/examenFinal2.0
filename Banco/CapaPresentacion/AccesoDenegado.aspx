<%@ Page Title="Acceso denegado - ExamenUH" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AccesoDenegado.aspx.cs" Inherits="Banco.CapaPresentacion.AccesoDenegado" %>

<asp:Content ID="Contenido" ContentPlaceHolderID="cphContenido" runat="server">
    <div class="tarjeta">
        <h1>Acceso denegado</h1>
        <p>Su usuario no tiene permiso para abrir esa página.</p>
        <a class="btn btn-primario" runat="server" href="~/CapaPresentacion/Inicio.aspx">Volver al inicio</a>
    </div>
</asp:Content>
