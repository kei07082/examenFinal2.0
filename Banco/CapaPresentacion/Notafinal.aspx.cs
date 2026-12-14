using System;
using System.Globalization;
using Banco.CapaLogica;
using Banco.Entidades;

namespace Banco.CapaPresentacion
{
    public partial class Notafinal : PaginaBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lnkVolver.NavigateUrl = UsuarioActual.EsAdministrador
                ? "~/CapaPresentacion/Admin/Intentos.aspx"
                : "~/CapaPresentacion/MisIntentos.aspx";

            if (IsPostBack) return;

            int idIntento = LeerEntero(Request.QueryString["id"]);
            if (idIntento <= 0)
            {
                Maestra.MostrarError("No se indicó qué resultado mostrar.");
                return;
            }

            try
            {
                ExamenLogica logica = new ExamenLogica();
                Intento intento = logica.ObtenerResultado(idIntento, UsuarioActual);

                litEstudiante.Text = intento.NombreEstudiante;
                litFecha.Text = intento.FechaFin.HasValue ? intento.FechaFin.Value.ToString("dd/MM/yyyy HH:mm") : "";
                lblNota.Text = (intento.Nota ?? 0).ToString("0.##", CultureInfo.InvariantCulture);
                bool aprobado = intento.Aprobado == true;
                lblNota.CssClass = "valor " + (aprobado ? "ok" : "mal");
                lblEstado.Text = aprobado ? "Aprobado" : "Reprobado";
                lblEstado.CssClass = "valor " + (aprobado ? "ok" : "mal");
                lblCorrectas.Text = (intento.Correctas ?? 0).ToString();
                lblIncorrectas.Text = intento.Incorrectas.ToString();

                gvDetalle.DataSource = logica.ObtenerDetalle(idIntento, UsuarioActual);
                gvDetalle.DataBind();
                pnlResultado.Visible = true;
            }
            catch (Exception ex)
            {
                ManejarError(ex);
            }
        }
    }
}
