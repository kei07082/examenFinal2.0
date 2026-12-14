<%@ Page Title="Usuarios - ExamenUH" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Usuarios.aspx.cs" Inherits="Banco.CapaPresentacion.Admin.Usuarios" %>

<asp:Content ID="Contenido" ContentPlaceHolderID="cphContenido" runat="server">
    <h1 class="titulo-pagina">Usuarios</h1>
    <p class="subtitulo">Cada usuario pertenece a una persona. La contraseña se guarda protegida (hash PBKDF2), nunca en texto.</p>

    <div class="dos-columnas">
        <section class="tarjeta">
            <h2><asp:Literal ID="litTituloFormulario" runat="server" Text="Nuevo usuario" /></h2>
            <asp:HiddenField ID="hfIdUsuario" runat="server" Value="0" />

            <asp:PlaceHolder ID="phPersonaNueva" runat="server">
                <div class="campo">
                    <asp:Label runat="server" AssociatedControlID="ddlPersona" Text="Persona *" />
                    <asp:DropDownList ID="ddlPersona" runat="server" />
                    <asp:RequiredFieldValidator ID="rfvPersona" runat="server" ControlToValidate="ddlPersona" InitialValue="0"
                        ValidationGroup="Usuario" ErrorMessage="Seleccione la persona." CssClass="validador" Display="Dynamic" />
                    <span class="ayuda">Solo aparecen personas que todavía no tienen usuario.</span>
                </div>
            </asp:PlaceHolder>

            <asp:PlaceHolder ID="phPersonaExistente" runat="server" Visible="false">
                <div class="campo">
                    <span class="etiqueta">Persona</span>
                    <asp:Literal ID="litPersona" runat="server" Mode="Encode" />
                </div>
            </asp:PlaceHolder>

            <div class="campo">
                <asp:Label runat="server" AssociatedControlID="ddlRol" Text="Rol *" />
                <asp:DropDownList ID="ddlRol" runat="server" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlRol" InitialValue="0" ValidationGroup="Usuario"
                    ErrorMessage="Seleccione el rol." CssClass="validador" Display="Dynamic" />
            </div>

            <asp:PlaceHolder ID="phActivo" runat="server" Visible="false">
                <div class="casilla">
                    <asp:CheckBox ID="chkActivo" runat="server" Checked="true" Text="Usuario activo" />
                </div>
            </asp:PlaceHolder>

            <div class="campo">
                <asp:Label ID="lblClave" runat="server" AssociatedControlID="txtClave" Text="Contraseña *" />
                <asp:TextBox ID="txtClave" runat="server" TextMode="Password" MaxLength="100" autocomplete="new-password" />
                <asp:RequiredFieldValidator ID="rfvClave" runat="server" ControlToValidate="txtClave" ValidationGroup="Usuario"
                    ErrorMessage="Escriba la contraseña." CssClass="validador" Display="Dynamic" />
                <span class="ayuda"><asp:Literal ID="litAyudaClave" runat="server"
                    Text="Mínimo 8 caracteres, con al menos una letra y un número." /></span>
            </div>
            <div class="campo">
                <asp:Label runat="server" AssociatedControlID="txtConfirmar" Text="Confirmar contraseña" />
                <asp:TextBox ID="txtConfirmar" runat="server" TextMode="Password" MaxLength="100" autocomplete="new-password" />
                <asp:CompareValidator runat="server" ControlToValidate="txtConfirmar" ControlToCompare="txtClave"
                    ValidationGroup="Usuario" ErrorMessage="Las contraseñas no coinciden." CssClass="validador" Display="Dynamic" />
            </div>

            <div class="fila-botones">
                <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="btn btn-primario"
                    ValidationGroup="Usuario" OnClick="btnGuardar_Click" />
                <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="btn btn-secundario"
                    CausesValidation="false" OnClick="btnCancelar_Click" />
            </div>
        </section>

        <section class="tarjeta">
            <h2>Lista de usuarios</h2>
            <div class="tabla-contenedor">
                <asp:GridView ID="gvUsuarios" runat="server" AutoGenerateColumns="false" CssClass="tabla" GridLines="None"
                    OnRowCommand="gvUsuarios_RowCommand" EmptyDataText="No hay usuarios registrados.">
                    <Columns>
                        <asp:BoundField DataField="NombreCompleto" HeaderText="Nombre" />
                        <asp:BoundField DataField="Correo" HeaderText="Correo" />
                        <asp:BoundField DataField="NombreRol" HeaderText="Rol" />
                        <asp:TemplateField HeaderText="Estado">
                            <ItemTemplate>
                                <span class='<%# (bool)Eval("Activo") ? "insignia insignia-ok" : "insignia insignia-mal" %>'>
                                    <%# (bool)Eval("Activo") ? "Activo" : "Inactivo" %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Acciones">
                            <ItemTemplate>
                                <asp:LinkButton runat="server" CommandName="Editar" CommandArgument='<%# Eval("IdUsuario") %>'
                                    Text="Editar" CssClass="enlace-accion" CausesValidation="false" />
                                <asp:LinkButton runat="server" CommandName="Eliminar" CommandArgument='<%# Eval("IdUsuario") %>'
                                    Text="Eliminar" CssClass="enlace-accion peligro" CausesValidation="false"
                                    OnClientClick="return confirm('¿Seguro que desea eliminar este usuario?');" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </section>
    </div>
</asp:Content>
