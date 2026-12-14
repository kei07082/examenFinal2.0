using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using System.Web.UI.WebControls;
using Banco.CapaLogica;
using Banco.Entidades;

namespace Banco.CapaPresentacion
{
    public partial class Preguntas : PaginaEstudiante
    {
        private readonly ExamenLogica logica = new ExamenLogica();

        private int IdIntento
        {
            get { return ViewState["IdIntento"] == null ? 0 : (int)ViewState["IdIntento"]; }
            set { ViewState["IdIntento"] = value; }
        }

        private int Indice
        {
            get { return ViewState["Indice"] == null ? 0 : (int)ViewState["Indice"]; }
            set { ViewState["Indice"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                litNotaMinima.Text = ExamenLogica.NotaAprobacion.ToString("0.##", CultureInfo.InvariantCulture);
            }
        }

        protected void btnIniciar_Click(object sender, EventArgs e)
        {
            try
            {
                IdIntento = logica.IniciarOContinuar(UsuarioActual);
                List<PreguntaExamen> preguntas = logica.ObtenerPreguntas(IdIntento, UsuarioActual);
                Indice = PrimeraSinResponder(preguntas);
                Mostrar(preguntas);
            }
            catch (Exception ex)
            {
                ManejarError(ex);
            }
        }

        protected void btnSiguiente_Click(object sender, EventArgs e)
        {
            Navegar(Indice + 1);
        }

        protected void btnAnterior_Click(object sender, EventArgs e)
        {
            Navegar(Indice - 1);
        }

        protected void rptNavegacion_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Ir") Navegar(LeerArgumento(e));
        }

        protected void btnFinalizar_Click(object sender, EventArgs e)
        {
            try
            {
                List<PreguntaExamen> preguntas = logica.ObtenerPreguntas(IdIntento, UsuarioActual);
                GuardarSeleccionActual(preguntas);

                int sinResponder = 0;
                foreach (PreguntaExamen p in preguntas)
                {
                    if (!p.IdRespuestaSeleccionada.HasValue) sinResponder++;
                }

                litConfirmacion.Text = sinResponder == 0
                    ? "Respondió todas las preguntas."
                    : "Tiene <strong>" + sinResponder + "</strong> pregunta(s) sin responder; contarán como incorrectas.";
                pnlExamen.Visible = false;
                pnlInicio.Visible = false;
                pnlConfirmar.Visible = true;
            }
            catch (Exception ex)
            {
                VolverAlInicio(ex);
            }
        }

        protected void btnSeguir_Click(object sender, EventArgs e)
        {
            Navegar(Indice);
        }

        protected void btnConfirmarFinalizar_Click(object sender, EventArgs e)
        {
            int idIntento = IdIntento;
            try
            {
                logica.Finalizar(idIntento, UsuarioActual);
            }
            catch (Exception ex)
            {
                pnlConfirmar.Visible = false;
                VolverAlInicio(ex);
                return;
            }
            Response.Redirect("~/CapaPresentacion/Notafinal.aspx?id=" + idIntento, false);
        }

        private void Navegar(int nuevoIndice)
        {
            try
            {
                List<PreguntaExamen> preguntas = logica.ObtenerPreguntas(IdIntento, UsuarioActual);
                GuardarSeleccionActual(preguntas);

                if (nuevoIndice < 0) nuevoIndice = 0;
                if (nuevoIndice > preguntas.Count - 1) nuevoIndice = preguntas.Count - 1;
                Indice = nuevoIndice;
                Mostrar(preguntas);
            }
            catch (Exception ex)
            {
                VolverAlInicio(ex);
            }
        }

        private void GuardarSeleccionActual(List<PreguntaExamen> preguntas)
        {
            if (Indice < 0 || Indice >= preguntas.Count) return;
            int idRespuesta;
            if (!int.TryParse(rblOpciones.SelectedValue, out idRespuesta)) return;

            PreguntaExamen actual = preguntas[Indice];
            if (actual.IdRespuestaSeleccionada == idRespuesta) return;

            logica.GuardarRespuesta(IdIntento, UsuarioActual, actual.IdPregunta, idRespuesta);
            actual.IdRespuestaSeleccionada = idRespuesta;
        }

        private void Mostrar(List<PreguntaExamen> preguntas)
        {
            pnlInicio.Visible = false;
            pnlConfirmar.Visible = false;
            pnlExamen.Visible = true;

            PreguntaExamen pregunta = preguntas[Indice];
            int total = preguntas.Count;
            int respondidas = 0;
            List<object> botones = new List<object>();
            for (int i = 0; i < total; i++)
            {
                bool respondida = preguntas[i].IdRespuestaSeleccionada.HasValue;
                if (respondida) respondidas++;
                string clase = i == Indice ? "actual" : (respondida ? "respondida" : "");
                botones.Add(new { Indice = i, Numero = i + 1, Clase = clase });
            }

            litProgreso.Text = "Pregunta " + (Indice + 1) + " de " + total;
            litRespondidas.Text = respondidas + " de " + total + " respondidas";
            pnlProgreso.Style["width"] = (respondidas * 100 / total) + "%";
            rptNavegacion.DataSource = botones;
            rptNavegacion.DataBind();

            litPregunta.Text = pregunta.Descripcion;

            rblOpciones.Items.Clear();
            foreach (OpcionExamen opcion in pregunta.Opciones)
            {
                ListItem item = new ListItem(HttpUtility.HtmlEncode(opcion.Descripcion),
                                             opcion.IdRespuesta.ToString());
                item.Selected = pregunta.IdRespuestaSeleccionada == opcion.IdRespuesta;
                rblOpciones.Items.Add(item);
            }

            btnAnterior.Enabled = Indice > 0;
            btnSiguiente.Visible = Indice < total - 1;
            btnFinalizar.CssClass = Indice == total - 1 ? "btn btn-primario" : "btn btn-secundario";
        }

        private static int PrimeraSinResponder(List<PreguntaExamen> preguntas)
        {
            for (int i = 0; i < preguntas.Count; i++)
            {
                if (!preguntas[i].IdRespuestaSeleccionada.HasValue) return i;
            }
            return 0;
        }

        private void VolverAlInicio(Exception ex)
        {
            pnlExamen.Visible = false;
            pnlInicio.Visible = true;
            ManejarError(ex);
        }
    }
}
