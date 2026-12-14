<%@ Page Title="Inicio - ExamenUH" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Inicio.aspx.cs" Inherits="Banco.CapaPresentacion.Inicio" %>

<asp:Content ID="Contenido" ContentPlaceHolderID="cphContenido" runat="server">
    <h1 class="titulo-pagina">Bienvenido, <asp:Literal ID="litNombre" runat="server" Mode="Encode" /></h1>
    <p class="subtitulo">¿Qué desea hacer hoy?</p>

    <asp:PlaceHolder ID="phEstudiante" runat="server" Visible="false">
        <div class="rejilla-tarjetas">
            <a class="tarjeta tarjeta-enlace" runat="server" href="~/CapaPresentacion/Preguntas.aspx">
                <h2>Realizar examen</h2>
                <p>Inicie el examen o continúe el que dejó pendiente.</p>
            </a>
            <a class="tarjeta tarjeta-enlace" runat="server" href="~/CapaPresentacion/MisIntentos.aspx">
                <h2>Mis intentos</h2>
                <p>Consulte sus notas y el detalle de cada examen.</p>
            </a>
        </div>
    </asp:PlaceHolder>

    <asp:PlaceHolder ID="phAdmin" runat="server" Visible="false">
        <div class="rejilla-tarjetas">
            <a class="tarjeta tarjeta-enlace" runat="server" href="~/CapaPresentacion/Admin/BancoPreguntas.aspx">
                <h2>Preguntas y respuestas</h2>
                <p>Cree preguntas, sus opciones y la respuesta correcta.</p>
            </a>
            <a class="tarjeta tarjeta-enlace" runat="server" href="~/CapaPresentacion/Admin/Intentos.aspx">
                <h2>Intentos</h2>
                <p>Revise las notas de todos los estudiantes.</p>
            </a>
            <a class="tarjeta tarjeta-enlace" runat="server" href="~/CapaPresentacion/Admin/Personas.aspx">
                <h2>Personas</h2>
                <p>Datos personales y correo de cada persona.</p>
            </a>
            <a class="tarjeta tarjeta-enlace" runat="server" href="~/CapaPresentacion/Admin/Usuarios.aspx">
                <h2>Usuarios</h2>
                <p>Cuentas de acceso, roles y contraseñas.</p>
            </a>
            <a class="tarjeta tarjeta-enlace" runat="server" href="~/CapaPresentacion/Admin/Roles.aspx">
                <h2>Roles</h2>
                <p>Roles del sistema.</p>
            </a>
            <a class="tarjeta tarjeta-enlace" runat="server" href="~/CapaPresentacion/Admin/Tipos.aspx">
                <h2>Tipos de persona</h2>
                <p>Estudiante, docente, administrativo…</p>
            </a>
        </div>
    </asp:PlaceHolder>
</asp:Content>
