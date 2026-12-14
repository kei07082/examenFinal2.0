using System;
using Banco.CapaLogica;

namespace Banco.CapaPresentacion.Admin
{
    public partial class Intentos : PaginaAdmin
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) Cargar(null);
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            Cargar(txtBuscar.Text);
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtBuscar.Text = string.Empty;
            Cargar(null);
        }

        private void Cargar(string busqueda)
        {
            try
            {
                gvIntentos.DataSource = new ExamenLogica().HistorialCompleto(UsuarioActual, busqueda);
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
