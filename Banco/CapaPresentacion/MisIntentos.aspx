<%@ Page Title="Mis intentos - ExamenUH" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MisIntentos.aspx.cs" Inherits="Banco.CapaPresentacion.MisIntentos" %>

<asp:Content ID="Contenido" ContentPlaceHolderID="cphContenido" runat="server">
    <h1 class="titulo-pagina">Mis intentos</h1>
    <p class="subtitulo">Historial de sus exámenes.</p>

    <section class="tarjeta">
        <div class="tabla-contenedor">
            <asp:GridView ID="gvIntentos" runat="server" AutoGenerateColumns="false" CssClass="tabla" GridLines="None"
                EmptyDataText="Todavía no ha realizado ningún examen.">
                <Columns>
                    <asp:BoundField DataField="IdIntento" HeaderText="#" />
                    <asp:BoundField DataField="FechaInicio" HeaderText="Inicio" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                    <asp:BoundField DataField="FechaFin" HeaderText="Fin" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                    <asp:BoundField DataField="Nota" HeaderText="Nota" DataFormatString="{0:0.##}" />
                    <asp:BoundField DataField="Correctas" HeaderText="Correctas" />
                    <asp:BoundField DataField="TotalPreguntas" HeaderText="Preguntas" />
                    <asp:TemplateField HeaderText="Estado">
                        <ItemTemplate>
                            <span class='<%# ClaseEstado(Eval("EstadoTexto")) %>'><%# Eval("EstadoTexto") %></span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Acción">
                        <ItemTemplate>
                            <asp:HyperLink runat="server" CssClass="enlace-accion" Text="Ver resultado"
                                NavigateUrl='<%# "~/CapaPresentacion/Notafinal.aspx?id=" + Eval("IdIntento") %>'
                                Visible='<%# (string)Eval("Estado") == "Finalizado" %>' />
                            <asp:HyperLink runat="server" CssClass="enlace-accion" Text="Continuar"
                                NavigateUrl="~/CapaPresentacion/Preguntas.aspx"
                                Visible='<%# (string)Eval("Estado") != "Finalizado" %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </section>

    <a class="btn btn-primario" runat="server" href="~/CapaPresentacion/Preguntas.aspx">Ir al examen</a>
</asp:Content>
