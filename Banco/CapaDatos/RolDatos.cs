using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Banco.Entidades;

namespace Banco.CapaDatos
{
    public class RolDatos
    {
        public List<Rol> Listar()
        {
            return AccesoDatos.Listar("pa_Rol_Listar", null, Mapear);
        }

        public Rol Obtener(int idRol)
        {
            return AccesoDatos.Obtener("pa_Rol_Obtener",
                p => p.Add("@IdRol", SqlDbType.Int).Value = idRol, Mapear);
        }

        public int Insertar(Rol rol)
        {
            return AccesoDatos.EjecutarEscalarEntero("pa_Rol_Insertar", p =>
            {
                p.Add("@Nombre", SqlDbType.NVarChar, 50).Value = rol.Nombre;
                p.Add("@Descripcion", SqlDbType.NVarChar, 200).Value = AccesoDatos.Valor(rol.Descripcion);
            });
        }

        public void Actualizar(Rol rol)
        {
            AccesoDatos.Ejecutar("pa_Rol_Actualizar", p =>
            {
                p.Add("@IdRol", SqlDbType.Int).Value = rol.IdRol;
                p.Add("@Nombre", SqlDbType.NVarChar, 50).Value = rol.Nombre;
                p.Add("@Descripcion", SqlDbType.NVarChar, 200).Value = AccesoDatos.Valor(rol.Descripcion);
            });
        }

        public void Eliminar(int idRol)
        {
            AccesoDatos.Ejecutar("pa_Rol_Eliminar", p => p.Add("@IdRol", SqlDbType.Int).Value = idRol);
        }

        private static Rol Mapear(SqlDataReader r)
        {
            Rol rol = new Rol();
            rol.IdRol = AccesoDatos.Entero(r, "IdRol");
            rol.Nombre = AccesoDatos.Texto(r, "Nombre");
            rol.Descripcion = AccesoDatos.Texto(r, "Descripcion");
            rol.EsSistema = AccesoDatos.Booleano(r, "EsSistema");
            if (TieneColumna(r, "CantidadUsuarios"))
                rol.CantidadUsuarios = AccesoDatos.Entero(r, "CantidadUsuarios");
            return rol;
        }

        internal static bool TieneColumna(SqlDataReader r, string columna)
        {
            for (int i = 0; i < r.FieldCount; i++)
            {
                if (r.GetName(i) == columna) return true;
            }
            return false;
        }
    }
}
