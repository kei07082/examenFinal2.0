<%@ Page Title="Examen - ExamenUH" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Preguntas.aspx.cs" Inherits="Banco.CapaPresentacion.Preguntas" %>

<asp:Content ID="Contenido" ContentPlaceHolderID="cphContenido" runat="server">

    <asp:Panel ID="pnlInicio" runat="server" CssClass="tarjeta">
        <h1>Examen final</h1>
        <p>Lea cada pregunta y seleccione una respuesta. Puede moverse con <strong>Anterior</strong> y
           <strong>Siguiente</strong>, volver a cualquier pregunta y cambiar su respuesta antes de finalizar.</p>
        <p>Sus respuestas se guardan cada vez que cambia de pregunta. La nota va de 0 a 100 y se aprueba con
           <strong><asp:Literal ID="litNotaMinima" runat="server" /></strong> o más.</p>
        <div class="fila-botones">
            <asp:Button ID="btnIniciar" runat="server" Text="Iniciar o continuar examen" CssClass="btn btn-primario"
                OnClick="btnIniciar_Click" />
        </div>
    </asp:Panel>

    <asp:Panel ID="pnlExamen" runat="server" Visible="false">
        <div class="examen-barra">
            <strong><asp:Literal ID="litProgreso" runat="server" /></strong>
            <span><asp:Literal ID="litRespondidas" runat="server" /></span>
        </div>
        <div class="progreso"><asp:Panel ID="pnlProgreso" runat="server" CssClass="progreso-relleno" /></div>

        <nav class="navegacion-preguntas" aria-label="Ir a la pregunta">
            <asp:Repeater ID="rptNavegacion" runat="server" OnItemCommand="rptNavegacion_ItemCommand">
                <ItemTemplate>
                    <asp:LinkButton runat="server" CommandName="Ir" CommandArgument='<%# Eval("Indice") %>'
                        CssClass='<%# Eval("Clase") %>' Text='<%# Eval("Numero") %>' ToolTip='<%# "Pregunta " + Eval("Numero") %>' />
                </ItemTemplate>
            </asp:Repeater>
        </nav>

        <section class="tarjeta">
            <p class="texto-pregunta"><asp:Literal ID="litPregunta" runat="server" Mode="Encode" /></p>

            <asp:RadioButtonList ID="rblOpciones" runat="server" CssClass="opciones" RepeatLayout="Table" />

            <div class="examen-acciones">
                <asp:Button ID="btnAnterior" runat="server" Text="&larr; Anterior" CssClass="btn btn-secundario"
                    OnClick="btnAnterior_Click" />
                <div class="fila-botones" style="margin:0">
                    <asp:Button ID="btnSiguiente" runat="server" Text="Siguiente &rarr;" CssClass="btn btn-primario"
                        OnClick="btnSiguiente_Click" />
                    <asp:Button ID="btnFinalizar" runat="server" Text="Finalizar examen" CssClass="btn btn-secundario"
                        OnClick="btnFinalizar_Click" />
                </div>
            </div>
        </section>
    </asp:Panel>

    <asp:Panel ID="pnlConfirmar" runat="server" Visible="false" CssClass="tarjeta">
        <h2>¿Finalizar el examen?</h2>
        <p><asp:Literal ID="litConfirmacion" runat="server" /></p>
        <p>Después de finalizar ya no podrá cambiar sus respuestas.</p>
        <div class="fila-botones">
            <asp:Button ID="btnConfirmarFinalizar" runat="server" Text="Sí, finalizar" CssClass="btn btn-primario"
                OnClick="btnConfirmarFinalizar_Click" />
            <asp:Button ID="btnSeguir" runat="server" Text="Volver al examen" CssClass="btn btn-secundario"
                OnClick="btnSeguir_Click" />
        </div>
    </asp:Panel>
</asp:Content>
