<%@ Page Title="Resultado - ExamenUH" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Notafinal.aspx.cs" Inherits="Banco.CapaPresentacion.Notafinal" %>

<asp:Content ID="Contenido" ContentPlaceHolderID="cphContenido" runat="server">
    <asp:Panel ID="pnlResultado" runat="server" Visible="false">
        <h1 class="titulo-pagina">Resultado del examen</h1>
        <p class="subtitulo">
            <asp:Literal ID="litEstudiante" runat="server" Mode="Encode" /> &middot;
            finalizado el <asp:Literal ID="litFecha" runat="server" />
        </p>

        <section class="tarjeta">
            <div class="resumen-resultado">
                <div class="dato">
                    <asp:Label ID="lblNota" runat="server" CssClass="valor" />
                    <span class="nombre">Nota (0 a 100)</span>
                </div>
                <div class="dato">
                    <asp:Label ID="lblEstado" runat="server" CssClass="valor" />
                    <span class="nombre">Estado</span>
                </div>
                <div class="dato">
                    <asp:Label ID="lblCorrectas" runat="server" CssClass="valor ok" />
                    <span class="nombre">Correctas</span>
                </div>
                <div class="dato">
                    <asp:Label ID="lblIncorrectas" runat="server" CssClass="valor mal" />
                    <span class="nombre">Incorrectas</span>
                </div>
            </div>
        </section>

        <section class="tarjeta">
            <h2>Detalle de respuestas</h2>
            <div class="tabla-contenedor">
                <asp:GridView ID="gvDetalle" runat="server" AutoGenerateColumns="false" CssClass="tabla" GridLines="None">
                    <Columns>
                        <asp:BoundField DataField="Orden" HeaderText="#" />
                        <asp:BoundField DataField="Pregunta" HeaderText="Pregunta" />
                        <asp:BoundField DataField="RespuestaSeleccionada" HeaderText="Su respuesta" NullDisplayText="(sin responder)" />
                        <asp:BoundField DataField="RespuestaCorrecta" HeaderText="Respuesta correcta" />
                        <asp:TemplateField HeaderText="Resultado">
                            <ItemTemplate>
                                <span class='<%# (bool)Eval("EsCorrecta") ? "insignia insignia-ok" : "insignia insignia-mal" %>'>
                                    <%# (bool)Eval("EsCorrecta") ? "Correcta" : "Incorrecta" %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </section>
    </asp:Panel>

    <div class="fila-botones">
        <asp:HyperLink ID="lnkVolver" runat="server" CssClass="btn btn-secundario" Text="Volver al historial" />
    </div>
</asp:Content>
