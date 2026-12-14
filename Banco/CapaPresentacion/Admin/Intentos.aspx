<%@ Page Title="Intentos - ExamenUH" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Intentos.aspx.cs" Inherits="Banco.CapaPresentacion.Admin.Intentos" %>

<asp:Content ID="Contenido" ContentPlaceHolderID="cphContenido" runat="server">
    <h1 class="titulo-pagina">Intentos de examen</h1>
    <p class="subtitulo">Historial de todos los estudiantes.</p>

    <section class="tarjeta">
        <asp:Panel runat="server" DefaultButton="btnBuscar" CssClass="fila-botones" style="align-items:flex-end">
            <div class="campo" style="flex:1;min-width:220px;margin:0">
                <asp:Label runat="server" AssociatedControlID="txtBuscar" Text="Buscar por nombre o correo" />
                <asp:TextBox ID="txtBuscar" runat="server" MaxLength="120" TextMode="Search" />
            </div>
            <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="btn btn-primario" OnClick="btnBuscar_Click" />
            <asp:Button ID="btnLimpiar" runat="server" Text="Ver todos" CssClass="btn btn-secundario" OnClick="btnLimpiar_Click" />
        </asp:Panel>
    </section>

    <section class="tarjeta">
        <div class="tabla-contenedor">
            <asp:GridView ID="gvIntentos" runat="server" AutoGenerateColumns="false" CssClass="tabla" GridLines="None"
                EmptyDataText="No hay intentos registrados.">
                <Columns>
                    <asp:BoundField DataField="IdIntento" HeaderText="#" />
                    <asp:BoundField DataField="NombreEstudiante" HeaderText="Estudiante" />
                    <asp:BoundField DataField="Correo" HeaderText="Correo" />
                    <asp:BoundField DataField="FechaInicio" HeaderText="Inicio" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                    <asp:BoundField DataField="FechaFin" HeaderText="Fin" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                    <asp:BoundField DataField="Nota" HeaderText="Nota" DataFormatString="{0:0.##}" />
                    <asp:TemplateField HeaderText="Estado">
                        <ItemTemplate>
                            <span class='<%# ClaseEstado(Eval("EstadoTexto")) %>'><%# Eval("EstadoTexto") %></span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Detalle">
                        <ItemTemplate>
                            <asp:HyperLink runat="server" CssClass="enlace-accion" Text="Ver resultado"
                                NavigateUrl='<%# "~/CapaPresentacion/Notafinal.aspx?id=" + Eval("IdIntento") %>'
                                Visible='<%# (string)Eval("Estado") == "Finalizado" %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </section>
</asp:Content>
