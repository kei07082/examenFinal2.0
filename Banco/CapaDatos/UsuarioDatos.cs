using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Banco.Entidades;

namespace Banco.CapaDatos
{
    public class UsuarioDatos
    {
        public List<Usuario> Listar()
        {
            return AccesoDatos.Listar("pa_Usuario_Listar", null, Mapear);
        }

        public Usuario Obtener(int idUsuario)
        {
            return AccesoDatos.Obtener("pa_Usuario_Obtener",
                p => p.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario, Mapear);
        }

        public CredencialUsuario ObtenerParaLogin(string correo)
        {
            return AccesoDatos.Obtener("pa_Usuario_ObtenerParaLogin",
                p => p.Add("@Correo", SqlDbType.NVarChar, 120).Value = correo,
                r => new CredencialUsuario
                {
                    IdUsuario = AccesoDatos.Entero(r, "IdUsuario"),
                    NombreCompleto = AccesoDatos.Texto(r, "NombreCompleto"),
                    Correo = AccesoDatos.Texto(r, "Correo"),
                    NombreRol = AccesoDatos.Texto(r, "NombreRol"),
                    ClaveHash = (byte[])r["ClaveHash"],
                    ClaveSal = (byte[])r["ClaveSal"],
                    Iteraciones = AccesoDatos.Entero(r, "Iteraciones"),
                    Activo = AccesoDatos.Booleano(r, "Activo")
                });
        }

        public int Insertar(int idPersona, int idRol, byte[] hash, byte[] sal, int iteraciones)
        {
            return AccesoDatos.EjecutarEscalarEntero("pa_Usuario_Insertar", p =>
            {
                p.Add("@IdPersona", SqlDbType.Int).Value = idPersona;
                p.Add("@IdRol", SqlDbType.Int).Value = idRol;
                p.Add("@ClaveHash", SqlDbType.VarBinary, 32).Value = hash;
                p.Add("@ClaveSal", SqlDbType.VarBinary, 16).Value = sal;
                p.Add("@Iteraciones", SqlDbType.Int).Value = iteraciones;
            });
        }

        public void Actualizar(int idUsuario, int idRol, bool activo)
        {
            AccesoDatos.Ejecutar("pa_Usuario_Actualizar", p =>
            {
                p.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario;
                p.Add("@IdRol", SqlDbType.Int).Value = idRol;
                p.Add("@Activo", SqlDbType.Bit).Value = activo;
            });
        }

        public void CambiarClave(int idUsuario, byte[] hash, byte[] sal, int iteraciones)
        {
            AccesoDatos.Ejecutar("pa_Usuario_CambiarClave", p =>
            {
                p.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario;
                p.Add("@ClaveHash", SqlDbType.VarBinary, 32).Value = hash;
                p.Add("@ClaveSal", SqlDbType.VarBinary, 16).Value = sal;
                p.Add("@Iteraciones", SqlDbType.Int).Value = iteraciones;
            });
        }

        public void Eliminar(int idUsuario)
        {
            AccesoDatos.Ejecutar("pa_Usuario_Eliminar", p => p.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario);
        }

        private static Usuario Mapear(SqlDataReader r)
        {
            Usuario usuario = new Usuario();
            usuario.IdUsuario = AccesoDatos.Entero(r, "IdUsuario");
            usuario.IdPersona = AccesoDatos.Entero(r, "IdPersona");
            usuario.NombreCompleto = AccesoDatos.Texto(r, "NombreCompleto");
            usuario.Correo = AccesoDatos.Texto(r, "Correo");
            usuario.IdRol = AccesoDatos.Entero(r, "IdRol");
            usuario.NombreRol = AccesoDatos.Texto(r, "NombreRol");
            usuario.Activo = AccesoDatos.Booleano(r, "Activo");
            usuario.FechaCreacion = AccesoDatos.Fecha(r, "FechaCreacion");
            return usuario;
        }
    }
}
