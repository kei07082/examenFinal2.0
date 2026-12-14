using System;
using System.Web.UI.WebControls;
using Banco.CapaLogica;
using Banco.Entidades;

namespace Banco.CapaPresentacion.Admin
{
    public partial class Tipos : PaginaAdmin
    {
        private readonly TipoLogica logica = new TipoLogica();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) CargarLista();
        }

        private void CargarLista()
        {
            try
            {
                gvTipos.DataSource = logica.Listar();
                gvTipos.DataBind();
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
                Tipo tipo = new Tipo
                {
                    IdTipo = LeerEntero(hfIdTipo.Value),
                    Nombre = txtNombre.Text,
                    Descripcion = txtDescripcion.Text
                };
                bool esNuevo = tipo.IdTipo == 0;
                logica.Guardar(tipo);
                Limpiar();
                CargarLista();
                MostrarExito(esNuevo ? "Tipo creado correctamente." : "Tipo actualizado correctamente.");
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

        protected void gvTipos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int idTipo = LeerArgumento(e);
            try
            {
                if (e.CommandName == "Editar")
                {
                    Tipo tipo = logica.Obtener(idTipo);
                    hfIdTipo.Value = tipo.IdTipo.ToString();
                    txtNombre.Text = tipo.Nombre;
                    txtDescripcion.Text = tipo.Descripcion;
                    litTituloFormulario.Text = "Editar tipo";
                }
                else if (e.CommandName == "Eliminar")
                {
                    logica.Eliminar(idTipo);
                    Limpiar();
                    CargarLista();
                    MostrarExito("Tipo eliminado correctamente.");
                }
            }
            catch (Exception ex)
            {
                ManejarError(ex);
            }
        }

        private void Limpiar()
        {
            hfIdTipo.Value = "0";
            txtNombre.Text = string.Empty;
            txtDescripcion.Text = string.Empty;
            litTituloFormulario.Text = "Nuevo tipo";
        }
    }
}
