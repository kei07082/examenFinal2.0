using System;
using System.Web.UI.WebControls;
using Banco.CapaLogica;
using Banco.Entidades;

namespace Banco.CapaPresentacion.Admin
{
    public partial class Roles : PaginaAdmin
    {
        private readonly RolLogica logica = new RolLogica();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) CargarLista();
        }

        private void CargarLista()
        {
            try
            {
                gvRoles.DataSource = logica.Listar();
                gvRoles.DataBind();
            }
            catch (Exception ex)
            {
                ManejarError(ex);
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;
            try
            {
                Rol rol = new Rol
                {
                    IdRol = LeerEntero(hfIdRol.Value),
                    Nombre = txtNombre.Text,
                    Descripcion = txtDescripcion.Text
                };
                bool esNuevo = rol.IdRol == 0;
                logica.Guardar(rol);
                Limpiar();
                CargarLista();
                MostrarExito(esNuevo ? "Rol creado correctamente." : "Rol actualizado correctamente.");
            }
            catch (Exception ex)
            {
                ManejarError(ex);
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        protected void gvRoles_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int idRol = LeerArgumento(e);
            try
            {
                if (e.CommandName == "Editar")
                {
                    Rol rol = logica.Obtener(idRol);
                    hfIdRol.Value = rol.IdRol.ToString();
                    txtNombre.Text = rol.Nombre;
                    txtDescripcion.Text = rol.Descripcion;
                    litTituloFormulario.Text = "Editar rol";
                }
                else if (e.CommandName == "Eliminar")
                {
                    logica.Eliminar(idRol);
                    Limpiar();
                    CargarLista();
                    MostrarExito("Rol eliminado correctamente.");
                }
            }
            catch (Exception ex)
            {
                ManejarError(ex);
            }
        }

        private void Limpiar()
        {
            hfIdRol.Value = "0";
            txtNombre.Text = string.Empty;
            txtDescripcion.Text = string.Empty;
            litTituloFormulario.Text = "Nuevo rol";
        }
    }
}
