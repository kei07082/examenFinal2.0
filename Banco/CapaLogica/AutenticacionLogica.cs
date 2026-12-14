using Banco.CapaDatos;
using Banco.Entidades;

namespace Banco.CapaLogica
{
    public class AutenticacionLogica
    {
        private const string MensajeGenerico = "Correo o contraseña incorrectos.";

        private static readonly byte[] SalFicticia = new byte[16];

        private readonly UsuarioDatos datos = new UsuarioDatos();

        public UsuarioSesion IniciarSesion(string correo, string clave)
        {
            if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrEmpty(clave))
                throw new ReglaNegocioException("Escriba su correo y su contraseña.");

            CredencialUsuario credencial = datos.ObtenerParaLogin(correo.Trim().ToLowerInvariant());

            if (credencial == null)
            {
                Seguridad.Verificar(clave, new byte[32], SalFicticia, Seguridad.Iteraciones);
                throw new ReglaNegocioException(MensajeGenerico);
            }

            if (!Seguridad.Verificar(clave, credencial.ClaveHash, credencial.ClaveSal, credencial.Iteraciones))
                throw new ReglaNegocioException(MensajeGenerico);

            if (!credencial.Activo)
                throw new ReglaNegocioException("Su usuario está desactivado. Consulte al administrador.");

            return new UsuarioSesion
            {
                IdUsuario = credencial.IdUsuario,
                NombreCompleto = credencial.NombreCompleto,
                Correo = credencial.Correo,
                Rol = credencial.NombreRol
            };
        }
    }
}
