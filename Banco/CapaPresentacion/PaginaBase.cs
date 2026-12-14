using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Banco.Entidades;

namespace Banco.CapaPresentacion
{
    public class PaginaBase : Page
    {
        public const string ClaveSesionUsuario = "Usuario";

        protected virtual string RolRequerido
        {
            get { return null; }
        }

        protected UsuarioSesion UsuarioActual
        {
            get { return Session[ClaveSesionUsuario] as UsuarioSesion; }
        }

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();

            if (UsuarioActual == null)
            {
                Response.Redirect("~/Login.aspx?ReturnUrl=" + HttpUtility.UrlEncode(Request.RawUrl), true);
                return;
            }

            if (RolRequerido != null && UsuarioActual.Rol != RolRequerido)
            {
                Response.Redirect("~/CapaPresentacion/AccesoDenegado.aspx", true);
            }
        }

        protected SiteMaster Maestra
        {
            get { return (SiteMaster)Master; }
        }

        protected void MostrarExito(string mensaje)
        {
            Maestra.MostrarExito(mensaje);
        }

        protected void MostrarAviso(string mensaje)
        {
            Maestra.MostrarAviso(mensaje);
        }

        protected void ManejarError(Exception ex)
        {
            if (ex is ReglaNegocioException)
            {
                Maestra.MostrarError(ex.Message);
            }
            else
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                Maestra.MostrarError("Ocurrió un error inesperado. Intente de nuevo; si continúa, avise al administrador.");
            }
        }

        protected static int LeerEntero(string valor)
        {
            int numero;
            return int.TryParse(valor, out numero) ? numero : 0;
        }

        protected static int LeerArgumento(CommandEventArgs e)
        {
            return LeerEntero(Convert.ToString(e.CommandArgument));
        }
    }

    public class PaginaAdmin : PaginaBase
    {
        protected override string RolRequerido
        {
            get { return UsuarioSesion.RolAdministrador; }
        }
    }

    public class PaginaEstudiante : PaginaBase
    {
        protected override string RolRequerido
        {
            get { return UsuarioSesion.RolEstudiante; }
        }
    }
}
