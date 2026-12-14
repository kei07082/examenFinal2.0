using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Banco.Entidades;

namespace Banco.CapaDatos
{
    public class TipoDatos
    {
        public List<Tipo> Listar()
        {
            return AccesoDatos.Listar("pa_Tipo_Listar", null, Mapear);
        }

        public Tipo Obtener(int idTipo)
        {
            return AccesoDatos.Obtener("pa_Tipo_Obtener",
                p => p.Add("@IdTipo", SqlDbType.Int).Value = idTipo, Mapear);
        }

        public int Insertar(Tipo tipo)
        {
            return AccesoDatos.EjecutarEscalarEntero("pa_Tipo_Insertar", p =>
            {
                p.Add("@Nombre", SqlDbType.NVarChar, 50).Value = tipo.Nombre;
                p.Add("@Descripcion", SqlDbType.NVarChar, 200).Value = AccesoDatos.Valor(tipo.Descripcion);
            });
        }

        public void Actualizar(Tipo tipo)
        {
            AccesoDatos.Ejecutar("pa_Tipo_Actualizar", p =>
            {
                p.Add("@IdTipo", SqlDbType.Int).Value = tipo.IdTipo;
                p.Add("@Nombre", SqlDbType.NVarChar, 50).Value = tipo.Nombre;
                p.Add("@Descripcion", SqlDbType.NVarChar, 200).Value = AccesoDatos.Valor(tipo.Descripcion);
            });
        }

        public void Eliminar(int idTipo)
        {
            AccesoDatos.Ejecutar("pa_Tipo_Eliminar", p => p.Add("@IdTipo", SqlDbType.Int).Value = idTipo);
        }

        private static Tipo Mapear(SqlDataReader r)
        {
            Tipo tipo = new Tipo();
            tipo.IdTipo = AccesoDatos.Entero(r, "IdTipo");
            tipo.Nombre = AccesoDatos.Texto(r, "Nombre");
            tipo.Descripcion = AccesoDatos.Texto(r, "Descripcion");
            if (RolDatos.TieneColumna(r, "CantidadPersonas"))
                tipo.CantidadPersonas = AccesoDatos.Entero(r, "CantidadPersonas");
            return tipo;
        }
    }
}
