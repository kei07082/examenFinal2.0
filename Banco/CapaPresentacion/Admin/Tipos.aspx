<%@ Page Title="Tipos de persona - ExamenUH" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Tipos.aspx.cs" Inherits="Banco.CapaPresentacion.Admin.Tipos" %>

<asp:Content ID="Contenido" ContentPlaceHolderID="cphContenido" runat="server">
    <h1 class="titulo-pagina">Tipos de persona</h1>
    <p class="subtitulo">Clasificación de las personas registradas (estudiante, docente, administrativo…).</p>

    <div class="dos-columnas">
        <section class="tarjeta">
            <h2><asp:Literal ID="litTituloFormulario" runat="server" Text="Nuevo tipo" /></h2>
            <asp:HiddenField ID="hfIdTipo" runat="server" Value="0" />

            <div class="campo">
                <asp:Label runat="server" AssociatedControlID="txtNombre" Text="Nombre *" />
                <asp:TextBox ID="txtNombre" runat="server" MaxLength="50" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtNombre" ValidationGroup="Tipo"
                    ErrorMessage="Escriba el nombre del tipo." CssClass="validador" Display="Dynamic" />
            </div>
            <div class="campo">
                <asp:Label runat="server" AssociatedControlID="txtDescripcion" Text="Descripción" />
                <asp:TextBox ID="txtDescripcion" runat="server" MaxLength="200" />
            </div>

            <div class="fila-botones">
                <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="btn btn-primario"
                    ValidationGroup="Tipo" OnClick="btnGuardar_Click" />
                <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="btn btn-secundario"
                    CausesValidation="false" OnClick="btnCancelar_Click" />
            </div>
        </section>

        <section class="tarjeta">
            <h2>Lista de tipos</h2>
            <div class="tabla-contenedor">
                <asp:GridView ID="gvTipos" runat="server" AutoGenerateColumns="false" CssClass="tabla" GridLines="None"
                    OnRowCommand="gvTipos_RowCommand" EmptyDataText="No hay tipos registrados.">
                    <Columns>
                        <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                        <asp:BoundField DataField="Descripcion" HeaderText="Descripción" />
                        <asp:BoundField DataField="CantidadPersonas" HeaderText="Personas" />
                        <asp:TemplateField HeaderText="Acciones">
                            <ItemTemplate>
                                <asp:LinkButton runat="server" CommandName="Editar" CommandArgument='<%# Eval("IdTipo") %>'
                                    Text="Editar" CssClass="enlace-accion" CausesValidation="false" />
                                <asp:LinkButton runat="server" CommandName="Eliminar" CommandArgument='<%# Eval("IdTipo") %>'
                                    Text="Eliminar" CssClass="enlace-accion peligro" CausesValidation="false"
                                    OnClientClick="return confirm('¿Seguro que desea eliminar este tipo?');" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </section>
    </div>
</asp:Content>
