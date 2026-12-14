using System;
using Banco.CapaLogica;

namespace Banco.CapaPresentacion
{
    public partial class MisIntentos : PaginaEstudiante
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            try
            {
                gvIntentos.DataSource = new ExamenLogica().HistorialPropio(UsuarioActual);
                gvIntentos.DataBind();
            }
            catch (Exception ex)
            {
                ManejarError(ex);
            }
        }

        protected static string ClaseEstado(object estado)
        {
            string texto = Convert.ToString(estado);
            if (texto == "Aprobado") return "insignia insignia-ok";
            if (texto == "Reprobado") return "insignia insignia-mal";
            return "insignia insignia-neutra";
        }
    }
}
