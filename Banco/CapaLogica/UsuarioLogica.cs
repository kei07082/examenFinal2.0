using System.Collections.Generic;
using Banco.CapaDatos;
using Banco.Entidades;

namespace Banco.CapaLogica
{
    public class UsuarioLogica
    {
        private readonly UsuarioDatos datos = new UsuarioDatos();

        public List<Usuario> Listar()
        {
            return datos.Listar();
        }

        public Usuario Obtener(int idUsuario)
        {
            Usuario usuario = datos.Obtener(idUsuario);
            if (usuario == null) throw new ReglaNegocioException("El usuario no existe.");
            return usuario;
        }

        public void Crear(int idPersona, int idRol, string clave, string confirmacion)
        {
            Validar.Id(idPersona, "una persona");
            Validar.Id(idRol, "un rol");
            Seguridad.ValidarClaveNueva(clave, confirmacion);

            byte[] hash, sal;
            Seguridad.CrearHash(clave, out hash, out sal);
            datos.Insertar(idPersona, idRol, hash, sal, Seguridad.Iteraciones);
        }

        public void Actualizar(int idUsuario, int idRol, bool activo, string claveNueva, string confirmacion,
                               UsuarioSesion usuarioActual)
        {
            Validar.Id(idRol, "un rol");
            Usuario actual = Obtener(idUsuario);

            if (idUsuario == usuarioActual.IdUsuario && (!activo || idRol != actual.IdRol))
                throw new ReglaNegocioException("No puede cambiar su propio rol ni desactivar su propio usuario.");

            bool cambiaClave = !string.IsNullOrEmpty(claveNueva) || !string.IsNullOrEmpty(confirmacion);
            if (cambiaClave)
                Seguridad.ValidarClaveNueva(claveNueva, confirmacion);

            datos.Actualizar(idUsuario, idRol, activo);

            if (cambiaClave)
            {
                byte[] hash, sal;
                Seguridad.CrearHash(claveNueva, out hash, out sal);
                datos.CambiarClave(idUsuario, hash, sal, Seguridad.Iteraciones);
            }
        }

        public void Eliminar(int idUsuario, UsuarioSesion usuarioActual)
        {
            if (idUsuario == usuarioActual.IdUsuario)
                throw new ReglaNegocioException("No puede eliminar su propio usuario.");
            datos.Eliminar(idUsuario);
        }
    }
}
