using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using Banco.CapaLogica;
using Banco.Entidades;

namespace Banco.CapaPresentacion.Admin
{
    public partial class Usuarios : PaginaAdmin
    {
        private readonly UsuarioLogica logica = new UsuarioLogica();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            ddlRol.Items.Add(new ListItem("-- Seleccione --", "0"));
            ddlRol.AppendDataBoundItems = true;
            try
            {
                ddlRol.DataSource = new RolLogica().Listar();
                ddlRol.DataTextField = "Nombre";
                ddlRol.DataValueField = "IdRol";
                ddlRol.DataBind();
            }
            catch (Exception ex)
            {
                ManejarError(ex);
            }
            ModoNuevo();
            CargarLista();
        }

        private void CargarLista()
        {
            try
            {
                gvUsuarios.DataSource = logica.Listar();
                gvUsuarios.DataBind();
            }
            catch (Exception ex)
            {
                ManejarError(ex);
            }
        }

        private void CargarPersonasSinUsuario()
        {
            List<Persona> personas = new PersonaLogica().ListarSinUsuario();
            ddlPersona.Items.Clear();
            ddlPersona.Items.Add(new ListItem("-- Seleccione --", "0"));
            foreach (Persona persona in personas)
            {
                ddlPersona.Items.Add(new ListItem(persona.NombreCompleto + " (" + persona.Correo + ")",
                                                  persona.IdPersona.ToString()));
            }
            if (personas.Count == 0)
                MostrarAviso("Todas las personas ya tienen usuario. Registre primero una persona nueva en Personas.");
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;
            try
            {
                int idUsuario = LeerEntero(hfIdUsuario.Value);
                int idRol = LeerEntero(ddlRol.SelectedValue);

                if (idUsuario == 0)
                {
                    logica.Crear(LeerEntero(ddlPersona.SelectedValue), idRol, txtClave.Text, txtConfirmar.Text);
                    MostrarExito("Usuario creado correctamente.");
                }
                else
                {
                    logica.Actualizar(idUsuario, idRol, chkActivo.Checked, txtClave.Text, txtConfirmar.Text, UsuarioActual);
                    MostrarExito("Usuario actualizado correctamente.");
                }
                ModoNuevo();
                CargarLista();
            }
            catch (Exception ex)
            {
                ManejarError(ex);
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            try
            {
                ModoNuevo();
            }
            catch (Exception ex)
            {
                ManejarError(ex);
            }
        }

        protected void gvUsuarios_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int idUsuario = LeerArgumento(e);
            try
            {
                if (e.CommandName == "Editar")
                {
                    Usuario usuario = logica.Obtener(idUsuario);
                    hfIdUsuario.Value = usuario.IdUsuario.ToString();
                    litPersona.Text = usuario.NombreCompleto + " (" + usuario.Correo + ")";
                    ddlRol.SelectedValue = usuario.IdRol.ToString();
                    chkActivo.Checked = usuario.Activo;

                    phPersonaNueva.Visible = false;
                    rfvPersona.Enabled = false;
                    phPersonaExistente.Visible = true;
                    phActivo.Visible = true;
                    rfvClave.Enabled = false;
                    lblClave.Text = "Nueva contraseña";
                    litAyudaClave.Text = "Déjela vacía para conservar la actual.";
                    litTituloFormulario.Text = "Editar usuario";
                }
                else if (e.CommandName == "Eliminar")
                {
                    logica.Eliminar(idUsuario, UsuarioActual);
                    ModoNuevo();
                    CargarLista();
                    MostrarExito("Usuario eliminado correctamente.");
                }
            }
            catch (Exception ex)
            {
                ManejarError(ex);
            }
        }

        private void ModoNuevo()
        {
            hfIdUsuario.Value = "0";
            ddlRol.SelectedValue = "0";
            chkActivo.Checked = true;
            txtClave.Text = string.Empty;
            txtConfirmar.Text = string.Empty;

            phPersonaNueva.Visible = true;
            rfvPersona.Enabled = true;
            phPersonaExistente.Visible = false;
            phActivo.Visible = false;
            rfvClave.Enabled = true;
            lblClave.Text = "Contraseña *";
            litAyudaClave.Text = "Mínimo 8 caracteres, con al menos una letra y un número.";
            litTituloFormulario.Text = "Nuevo usuario";

            try
            {
                CargarPersonasSinUsuario();
            }
            catch (Exception ex)
            {
                ManejarError(ex);
            }
        }
    }
}
