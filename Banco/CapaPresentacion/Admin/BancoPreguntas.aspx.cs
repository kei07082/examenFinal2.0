using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using Banco.CapaLogica;
using Banco.Entidades;

namespace Banco.CapaPresentacion.Admin
{
    public partial class BancoPreguntas : PaginaAdmin
    {
        private const int OpcionesIniciales = 4;
        private readonly PreguntaLogica logica = new PreguntaLogica();

        private List<Respuesta> Opciones
        {
            get
            {
                List<Respuesta> lista = ViewState["Opciones"] as List<Respuesta>;
                if (lista == null)
                {
                    lista = new List<Respuesta>();
                    ViewState["Opciones"] = lista;
                }
                return lista;
            }
            set { ViewState["Opciones"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            Limpiar();
            CargarLista();
        }

        private void CargarLista()
        {
            try
            {
                gvPreguntas.DataSource = logica.Listar();
                gvPreguntas.DataBind();
            }
            catch (Exception ex)
            {
                ManejarError(ex);
            }
        }

        private void MostrarOpciones()
        {
            rptOpciones.DataSource = Opciones;
            rptOpciones.DataBind();
        }

        private void LeerOpcionesDePantalla()
        {
            List<Respuesta> opciones = Opciones;
            int indiceCorrecta;
            if (!int.TryParse(Request.Form["opcionCorrecta"], out indiceCorrecta))
                indiceCorrecta = -1;

            for (int i = 0; i < rptOpciones.Items.Count && i < opciones.Count; i++)
            {
                TextBox txt = (TextBox)rptOpciones.Items[i].FindControl("txtOpcion");
                opciones[i].Descripcion = txt.Text;
                opciones[i].EsCorrecta = (i == indiceCorrecta);
            }
        }

        protected void btnAgregarOpcion_Click(object sender, EventArgs e)
        {
            LeerOpcionesDePantalla();
            if (Opciones.Count >= 10)
            {
                MostrarAviso("Se permiten como máximo 10 opciones por pregunta.");
            }
            else
            {
                Opciones.Add(new Respuesta());
            }
            MostrarOpciones();
        }

        protected void rptOpciones_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "Quitar") return;
            LeerOpcionesDePantalla();
            int indice = LeerArgumento(e);

            if (indice < 0 || indice >= Opciones.Count) return;
            if (Opciones[indice].EnUso)
                MostrarAviso("Esa opción ya fue usada en exámenes y no se puede quitar. Puede editar su texto.");
            else if (Opciones.Count <= 2)
                MostrarAviso("La pregunta debe tener al menos 2 opciones.");
            else
                Opciones.RemoveAt(indice);

            MostrarOpciones();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            LeerOpcionesDePantalla();
            if (!Page.IsValid)
            {
                MostrarOpciones();
                return;
            }

            try
            {
                Pregunta pregunta = new Pregunta
                {
                    IdPregunta = LeerEntero(hfIdPregunta.Value),
                    Descripcion = txtPregunta.Text,
                    Activa = chkActiva.Checked,
                    Respuestas = Opciones
                };
                bool esNueva = pregunta.IdPregunta == 0;
                logica.Guardar(pregunta);
                Limpiar();
                CargarLista();
                MostrarExito(esNueva ? "Pregunta creada con sus opciones." : "Pregunta y opciones actualizadas.");
            }
            catch (Exception ex)
            {
                MostrarOpciones();
                ManejarError(ex);
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        protected void gvPreguntas_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int idPregunta = LeerArgumento(e);
            try
            {
                if (e.CommandName == "Editar")
                {
                    Pregunta pregunta = logica.Obtener(idPregunta);
                    hfIdPregunta.Value = pregunta.IdPregunta.ToString();
                    txtPregunta.Text = pregunta.Descripcion;
                    chkActiva.Checked = pregunta.Activa;
                    Opciones = pregunta.Respuestas;
                    MostrarOpciones();
                    litTituloFormulario.Text = "Editar pregunta #" + pregunta.IdPregunta;
                    if (pregunta.EnUso)
                        MostrarAviso("Esta pregunta ya aparece en exámenes: puede editar los textos o desactivarla, pero no quitar opciones usadas.");
                }
                else if (e.CommandName == "Eliminar")
                {
                    logica.Eliminar(idPregunta);
                    Limpiar();
                    CargarLista();
                    MostrarExito("Pregunta eliminada correctamente.");
                }
            }
            catch (Exception ex)
            {
                ManejarError(ex);
            }
        }

        private void Limpiar()
        {
            hfIdPregunta.Value = "0";
            txtPregunta.Text = string.Empty;
            chkActiva.Checked = true;
            litTituloFormulario.Text = "Nueva pregunta";

            List<Respuesta> nuevas = new List<Respuesta>();
            for (int i = 0; i < OpcionesIniciales; i++)
            {
                nuevas.Add(new Respuesta());
            }
            Opciones = nuevas;
            MostrarOpciones();
        }
    }
}
