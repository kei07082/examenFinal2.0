<%@ Page Title="Preguntas - ExamenUH" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="BancoPreguntas.aspx.cs" Inherits="Banco.CapaPresentacion.Admin.BancoPreguntas" %>

<asp:Content ID="Contenido" ContentPlaceHolderID="cphContenido" runat="server">
    <h1 class="titulo-pagina">Preguntas y respuestas</h1>
    <p class="subtitulo">Cada pregunta se guarda junto con sus opciones. Marque exactamente una opción como correcta.</p>

    <section class="tarjeta">
        <h2><asp:Literal ID="litTituloFormulario" runat="server" Text="Nueva pregunta" /></h2>
        <asp:HiddenField ID="hfIdPregunta" runat="server" Value="0" />

        <div class="campo">
            <asp:Label runat="server" AssociatedControlID="txtPregunta" Text="Texto de la pregunta *" />
            <asp:TextBox ID="txtPregunta" runat="server" TextMode="MultiLine" MaxLength="500" Rows="3" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPregunta" ValidationGroup="Pregunta"
                ErrorMessage="Escriba el texto de la pregunta." CssClass="validador" Display="Dynamic" />
        </div>

        <div class="casilla">
            <asp:CheckBox ID="chkActiva" runat="server" Checked="true" Text="Activa (aparece en los exámenes nuevos)" />
        </div>

        <span class="etiqueta">Opciones de respuesta *</span>
        <span class="ayuda" style="margin-bottom:.6rem">Mínimo 2 opciones. Seleccione el círculo de la respuesta correcta.</span>

        <asp:Repeater ID="rptOpciones" runat="server" OnItemCommand="rptOpciones_ItemCommand">
            <ItemTemplate>
                <div class="opcion-editor">
                    <label class="marca-correcta">
                        <input type="radio" name="opcionCorrecta" value="<%# Container.ItemIndex %>"
                            <%# (bool)Eval("EsCorrecta") ? "checked=\"checked\"" : "" %> />
                        Correcta
                    </label>
                    <asp:TextBox ID="txtOpcion" runat="server" MaxLength="300" Text='<%# Eval("Descripcion") %>'
                        placeholder='<%# "Opción " + (Container.ItemIndex + 1) %>' />
                    <asp:LinkButton runat="server" CommandName="Quitar" CommandArgument='<%# Container.ItemIndex %>'
                        Text="Quitar" CssClass="enlace-accion peligro quitar" CausesValidation="false"
                        Visible='<%# !(bool)Eval("EnUso") %>' />
                    <asp:Label runat="server" Text="Usada en exámenes" CssClass="insignia insignia-neutra quitar"
                        Visible='<%# (bool)Eval("EnUso") %>' />
                </div>
            </ItemTemplate>
        </asp:Repeater>

        <div class="fila-botones">
            <asp:Button ID="btnAgregarOpcion" runat="server" Text="+ Agregar opción" CssClass="btn btn-secundario"
                CausesValidation="false" OnClick="btnAgregarOpcion_Click" />
        </div>

        <hr style="border:none;border-top:1px solid var(--borde);margin:1.1rem 0" />

        <div class="fila-botones">
            <asp:Button ID="btnGuardar" runat="server" Text="Guardar pregunta" CssClass="btn btn-primario"
                ValidationGroup="Pregunta" OnClick="btnGuardar_Click" />
            <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="btn btn-secundario"
                CausesValidation="false" OnClick="btnCancelar_Click" />
        </div>
    </section>

    <section class="tarjeta">
        <h2>Banco de preguntas</h2>
        <div class="tabla-contenedor">
            <asp:GridView ID="gvPreguntas" runat="server" AutoGenerateColumns="false" CssClass="tabla" GridLines="None"
                OnRowCommand="gvPreguntas_RowCommand" EmptyDataText="No hay preguntas registradas.">
                <Columns>
                    <asp:BoundField DataField="IdPregunta" HeaderText="#" />
                    <asp:BoundField DataField="Descripcion" HeaderText="Pregunta" />
                    <asp:BoundField DataField="CantidadOpciones" HeaderText="Opciones" />
                    <asp:TemplateField HeaderText="Estado">
                        <ItemTemplate>
                            <span class='<%# (bool)Eval("Activa") ? "insignia insignia-ok" : "insignia insignia-neutra" %>'>
                                <%# (bool)Eval("Activa") ? "Activa" : "Inactiva" %>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Acciones">
                        <ItemTemplate>
                            <asp:LinkButton runat="server" CommandName="Editar" CommandArgument='<%# Eval("IdPregunta") %>'
                                Text="Editar" CssClass="enlace-accion" CausesValidation="false" />
                            <asp:LinkButton runat="server" CommandName="Eliminar" CommandArgument='<%# Eval("IdPregunta") %>'
                                Text="Eliminar" CssClass="enlace-accion peligro" CausesValidation="false"
                                OnClientClick="return confirm('¿Eliminar la pregunta y todas sus opciones?');" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </section>
</asp:Content>
