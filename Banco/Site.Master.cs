using System;
using System.Web.UI;
using Banco.Entidades;

namespace Banco
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            UsuarioSesion usuario = Session["Usuario"] as UsuarioSesion;

            phMenu.Visible = usuario != null;
            if (usuario != null)
            {
                litUsuario.Text = usuario.NombreCompleto;
                litRol.Text = usuario.Rol;
                phMenuAdmin.Visible = usuario.EsAdministrador;
                phMenuEstudiante.Visible = usuario.Rol == UsuarioSesion.RolEstudiante;
            }
        }

        public void MostrarExito(string mensaje)
        {
            Mostrar(mensaje, "alerta alerta-exito");
        }

        public void MostrarError(string mensaje)
        {
            Mostrar(mensaje, "alerta alerta-error");
        }

        public void MostrarAviso(string mensaje)
        {
            Mostrar(mensaje, "alerta alerta-aviso");
        }

        private void Mostrar(string mensaje, string clase)
        {
            litMensaje.Text = mensaje;
            pnlMensaje.CssClass = clase;
            pnlMensaje.Visible = true;
        }
    }
}
