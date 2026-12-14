using System;
using System.Web;
using System.Web.UI;
using Banco.CapaLogica;
using Banco.CapaPresentacion;
using Banco.Entidades;

namespace Banco
{
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Request.Path.EndsWith("/Login.aspx", StringComparison.OrdinalIgnoreCase))
            {
                Response.Redirect("~/Login.aspx" + Request.Url.Query, false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (IsPostBack) return;

            if (Session[PaginaBase.ClaveSesionUsuario] != null)
            {
                Response.Redirect("~/CapaPresentacion/Inicio.aspx", false);
                return;
            }

            if (Request.QueryString["salir"] == "1")
                Maestra.MostrarExito("Cerró sesión correctamente.");
            else if (!string.IsNullOrEmpty(Request.QueryString["ReturnUrl"]))
                Maestra.MostrarAviso("Inicie sesión para continuar.");
        }

        protected void btnIngresar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            UsuarioSesion usuario;
            try
            {
                usuario = new AutenticacionLogica().IniciarSesion(txtCorreo.Text, txtClave.Text);
            }
            catch (ReglaNegocioException ex)
            {
                Maestra.MostrarError(ex.Message);
                return;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                Maestra.MostrarError("No se pudo iniciar sesión por un error inesperado. Intente de nuevo.");
                return;
            }

            Session.Clear();
            Session[PaginaBase.ClaveSesionUsuario] = usuario;

            Response.Redirect(DestinoSeguro(Request.QueryString["ReturnUrl"]), false);
        }

        private string DestinoSeguro(string returnUrl)
        {
            if (!string.IsNullOrEmpty(returnUrl) && returnUrl.StartsWith("/") &&
                !returnUrl.StartsWith("//") && !returnUrl.StartsWith("/\\") &&
                returnUrl.IndexOf("Login.aspx", StringComparison.OrdinalIgnoreCase) < 0 &&
                returnUrl.IndexOf("Logout.aspx", StringComparison.OrdinalIgnoreCase) < 0)
            {
                return returnUrl;
            }
            return "~/CapaPresentacion/Inicio.aspx";
        }

        private SiteMaster Maestra
        {
            get { return (SiteMaster)Master; }
        }
    }
}
