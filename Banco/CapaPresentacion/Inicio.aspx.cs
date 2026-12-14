using System;

namespace Banco.CapaPresentacion
{
    public partial class Inicio : PaginaBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            litNombre.Text = UsuarioActual.NombreCompleto;
            phAdmin.Visible = UsuarioActual.EsAdministrador;
            phEstudiante.Visible = !UsuarioActual.EsAdministrador;
        }
    }
}
