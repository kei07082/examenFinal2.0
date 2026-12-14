using System;
using System.Web.UI.WebControls;
using Banco.CapaLogica;
using Banco.Entidades;

namespace Banco.CapaPresentacion.Admin
{
    public partial class Personas : PaginaAdmin
    {
        private readonly PersonaLogica logica = new PersonaLogica();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            ddlTipo.Items.Add(new ListItem("-- Seleccione --", "0"));
            ddlTipo.AppendDataBoundItems = true;
            try
            {
                ddlTipo.DataSource = new TipoLogica().Listar();
                ddlTipo.DataTextField = "Nombre";
                ddlTipo.DataValueField = "IdTipo";
                ddlTipo.DataBind();
            }
            catch (Exception ex)
            {
                ManejarError(ex);
            }
            CargarLista();
        }

        private void CargarLista()
        {
            try
            {
                gvPersonas.DataSource = logica.Listar();
                gvPersonas.DataBind();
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
                Persona persona = new Persona
                {
                    IdPersona = LeerEntero(hfIdPersona.Value),
                    Nombres = txtNombres.Text,
                    Apellidos = txtApellidos.Text,
                    Correo = txtCorreo.Text,
                    Telefono = txtTelefono.Text,
                    IdTipo = LeerEntero(ddlTipo.SelectedValue)
                };
                bool esNueva = persona.IdPersona == 0;
                logica.Guardar(persona);
                Limpiar();
                CargarLista();
                MostrarExito(esNueva ? "Persona registrada correctamente." : "Persona actualizada correctamente.");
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

        protected void gvPersonas_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int idPersona = LeerArgumento(e);
            try
            {
                if (e.CommandName == "Editar")
                {
                    Persona persona = logica.Obtener(idPersona);
                    hfIdPersona.Value = persona.IdPersona.ToString();
                    txtNombres.Text = persona.Nombres;
                    txtApellidos.Text = persona.Apellidos;
                    txtCorreo.Text = persona.Correo;
                    txtTelefono.Text = persona.Telefono;
                    ddlTipo.SelectedValue = persona.IdTipo.ToString();
                    litTituloFormulario.Text = "Editar persona";
                }
                else if (e.CommandName == "Eliminar")
                {
                    logica.Eliminar(idPersona);
                    Limpiar();
                    CargarLista();
                    MostrarExito("Persona eliminada correctamente.");
                }
            }
            catch (Exception ex)
            {
                ManejarError(ex);
            }
        }

        private void Limpiar()
        {
            hfIdPersona.Value = "0";
            txtNombres.Text = string.Empty;
            txtApellidos.Text = string.Empty;
            txtCorreo.Text = string.Empty;
            txtTelefono.Text = string.Empty;
            ddlTipo.SelectedValue = "0";
            litTituloFormulario.Text = "Nueva persona";
        }
    }
}
