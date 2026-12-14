<%@ Page Title="Iniciar sesión - ExamenUH" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Banco.Login" %>

<asp:Content ID="Contenido" ContentPlaceHolderID="cphContenido" runat="server">
    <div class="login-contenedor">
        <div class="tarjeta">
            <h1>Iniciar sesión</h1>
            <p class="subtitulo">Sistema de exámenes ExamenUH</p>

            <asp:Panel ID="pnlLogin" runat="server" DefaultButton="btnIngresar">
                <div class="campo">
                    <asp:Label runat="server" AssociatedControlID="txtCorreo" Text="Correo electrónico" />
                    <asp:TextBox ID="txtCorreo" runat="server" TextMode="Email" MaxLength="120" autocomplete="username" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtCorreo" ValidationGroup="Login"
                        ErrorMessage="Escriba su correo." CssClass="validador" Display="Dynamic" />
                </div>

                <div class="campo">
                    <asp:Label runat="server" AssociatedControlID="txtClave" Text="Contraseña" />
                    <asp:TextBox ID="txtClave" runat="server" TextMode="Password" MaxLength="100" autocomplete="current-password" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtClave" ValidationGroup="Login"
                        ErrorMessage="Escriba su contraseña." CssClass="validador" Display="Dynamic" />
                </div>

                <div class="fila-botones">
                    <asp:Button ID="btnIngresar" runat="server" Text="Ingresar" CssClass="btn btn-primario"
                        ValidationGroup="Login" OnClick="btnIngresar_Click" />
                </div>
            </asp:Panel>
        </div>

        <p class="datos-prueba">
            Usuarios de prueba: <strong>admin@examenuh.edu</strong> / Admin123! &middot;
            <strong>ana.lopez@examenuh.edu</strong> / Estudiante123!
        </p>
    </div>
</asp:Content>
