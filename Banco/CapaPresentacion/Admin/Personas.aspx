<%@ Page Title="Personas - ExamenUH" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Personas.aspx.cs" Inherits="Banco.CapaPresentacion.Admin.Personas" %>

<asp:Content ID="Contenido" ContentPlaceHolderID="cphContenido" runat="server">
    <h1 class="titulo-pagina">Personas</h1>
    <p class="subtitulo">Datos personales. El correo electrónico no se puede repetir.</p>

    <div class="dos-columnas">
        <section class="tarjeta">
            <h2><asp:Literal ID="litTituloFormulario" runat="server" Text="Nueva persona" /></h2>
            <asp:HiddenField ID="hfIdPersona" runat="server" Value="0" />

            <div class="campo">
                <asp:Label runat="server" AssociatedControlID="txtNombres" Text="Nombres *" />
                <asp:TextBox ID="txtNombres" runat="server" MaxLength="80" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtNombres" ValidationGroup="Persona"
                    ErrorMessage="Escriba los nombres." CssClass="validador" Display="Dynamic" />
            </div>
            <div class="campo">
                <asp:Label runat="server" AssociatedControlID="txtApellidos" Text="Apellidos *" />
                <asp:TextBox ID="txtApellidos" runat="server" MaxLength="80" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtApellidos" ValidationGroup="Persona"
                    ErrorMessage="Escriba los apellidos." CssClass="validador" Display="Dynamic" />
            </div>
            <div class="campo">
                <asp:Label runat="server" AssociatedControlID="txtCorreo" Text="Correo electrónico *" />
                <asp:TextBox ID="txtCorreo" runat="server" TextMode="Email" MaxLength="120" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtCorreo" ValidationGroup="Persona"
                    ErrorMessage="Escriba el correo." CssClass="validador" Display="Dynamic" />
                <asp:RegularExpressionValidator runat="server" ControlToValidate="txtCorreo" ValidationGroup="Persona"
                    ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                    ErrorMessage="El correo no tiene un formato válido." CssClass="validador" Display="Dynamic" />
            </div>
            <div class="campo">
                <asp:Label runat="server" AssociatedControlID="txtTelefono" Text="Teléfono" />
                <asp:TextBox ID="txtTelefono" runat="server" MaxLength="20" />
                <asp:RegularExpressionValidator runat="server" ControlToValidate="txtTelefono" ValidationGroup="Persona"
                    ValidationExpression="^[0-9+\-\s()]{7,20}$"
                    ErrorMessage="Use solo números, espacios, guiones o +." CssClass="validador" Display="Dynamic" />
            </div>
            <div class="campo">
                <asp:Label runat="server" AssociatedControlID="ddlTipo" Text="Tipo de persona *" />
                <asp:DropDownList ID="ddlTipo" runat="server" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlTipo" InitialValue="0" ValidationGroup="Persona"
                    ErrorMessage="Seleccione el tipo." CssClass="validador" Display="Dynamic" />
            </div>

            <div class="fila-botones">
                <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="btn btn-primario"
                    ValidationGroup="Persona" OnClick="btnGuardar_Click" />
                <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="btn btn-secundario"
                    CausesValidation="false" OnClick="btnCancelar_Click" />
            </div>
        </section>

        <section class="tarjeta">
            <h2>Lista de personas</h2>
            <div class="tabla-contenedor">
                <asp:GridView ID="gvPersonas" runat="server" AutoGenerateColumns="false" CssClass="tabla" GridLines="None"
                    OnRowCommand="gvPersonas_RowCommand" EmptyDataText="No hay personas registradas.">
                    <Columns>
                        <asp:BoundField DataField="NombreCompleto" HeaderText="Nombre" />
                        <asp:BoundField DataField="Correo" HeaderText="Correo" />
                        <asp:BoundField DataField="Telefono" HeaderText="Teléfono" />
                        <asp:BoundField DataField="NombreTipo" HeaderText="Tipo" />
                        <asp:TemplateField HeaderText="Usuario">
                            <ItemTemplate>
                                <span class='<%# (bool)Eval("TieneUsuario") ? "insignia insignia-ok" : "insignia insignia-neutra" %>'>
                                    <%# (bool)Eval("TieneUsuario") ? "Sí" : "No" %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Acciones">
                            <ItemTemplate>
                                <asp:LinkButton runat="server" CommandName="Editar" CommandArgument='<%# Eval("IdPersona") %>'
                                    Text="Editar" CssClass="enlace-accion" CausesValidation="false" />
                                <asp:LinkButton runat="server" CommandName="Eliminar" CommandArgument='<%# Eval("IdPersona") %>'
                                    Text="Eliminar" CssClass="enlace-accion peligro" CausesValidation="false"
                                    OnClientClick="return confirm('¿Seguro que desea eliminar esta persona?');" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </section>
    </div>
</asp:Content>
