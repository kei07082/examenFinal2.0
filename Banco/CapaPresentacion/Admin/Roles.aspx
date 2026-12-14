<%@ Page Title="Roles - ExamenUH" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Roles.aspx.cs" Inherits="Banco.CapaPresentacion.Admin.Roles" %>

<asp:Content ID="Contenido" ContentPlaceHolderID="cphContenido" runat="server">
    <h1 class="titulo-pagina">Roles</h1>
    <p class="subtitulo">Los roles Administrador y Estudiante los usa el sistema: se puede editar su descripción, pero no borrarlos.</p>

    <div class="dos-columnas">
        <section class="tarjeta">
            <h2><asp:Literal ID="litTituloFormulario" runat="server" Text="Nuevo rol" /></h2>
            <asp:HiddenField ID="hfIdRol" runat="server" Value="0" />

            <div class="campo">
                <asp:Label runat="server" AssociatedControlID="txtNombre" Text="Nombre *" />
                <asp:TextBox ID="txtNombre" runat="server" MaxLength="50" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtNombre" ValidationGroup="Rol"
                    ErrorMessage="Escriba el nombre del rol." CssClass="validador" Display="Dynamic" />
            </div>
            <div class="campo">
                <asp:Label runat="server" AssociatedControlID="txtDescripcion" Text="Descripción" />
                <asp:TextBox ID="txtDescripcion" runat="server" MaxLength="200" />
            </div>

            <div class="fila-botones">
                <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="btn btn-primario"
                    ValidationGroup="Rol" OnClick="btnGuardar_Click" />
                <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="btn btn-secundario"
                    CausesValidation="false" OnClick="btnCancelar_Click" />
            </div>
        </section>

        <section class="tarjeta">
            <h2>Lista de roles</h2>
            <div class="tabla-contenedor">
                <asp:GridView ID="gvRoles" runat="server" AutoGenerateColumns="false" CssClass="tabla" GridLines="None"
                    OnRowCommand="gvRoles_RowCommand" EmptyDataText="No hay roles registrados.">
                    <Columns>
                        <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                        <asp:BoundField DataField="Descripcion" HeaderText="Descripción" />
                        <asp:BoundField DataField="CantidadUsuarios" HeaderText="Usuarios" />
                        <asp:TemplateField HeaderText="Acciones">
                            <ItemTemplate>
                                <asp:LinkButton runat="server" CommandName="Editar" CommandArgument='<%# Eval("IdRol") %>'
                                    Text="Editar" CssClass="enlace-accion" CausesValidation="false" />
                                <asp:LinkButton runat="server" CommandName="Eliminar" CommandArgument='<%# Eval("IdRol") %>'
                                    Text="Eliminar" CssClass="enlace-accion peligro" CausesValidation="false"
                                    Visible='<%# !(bool)Eval("EsSistema") %>'
                                    OnClientClick="return confirm('¿Seguro que desea eliminar este rol?');" />
                                <asp:Label runat="server" Text="Sistema" CssClass="insignia insignia-neutra"
                                    Visible='<%# (bool)Eval("EsSistema") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </section>
    </div>
</asp:Content>
