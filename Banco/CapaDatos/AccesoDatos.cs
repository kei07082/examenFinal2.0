using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Banco.Entidades;

namespace Banco.CapaDatos
{
    internal static class AccesoDatos
    {
        public static void Ejecutar(string procedimiento, Action<SqlParameterCollection> parametros)
        {
            try
            {
                using (SqlConnection conexion = Conexion.Abrir())
                using (SqlCommand comando = CrearComando(conexion, procedimiento, parametros))
                {
                    comando.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                throw Traducir(ex);
            }
        }

        public static int EjecutarEscalarEntero(string procedimiento, Action<SqlParameterCollection> parametros)
        {
            try
            {
                using (SqlConnection conexion = Conexion.Abrir())
                using (SqlCommand comando = CrearComando(conexion, procedimiento, parametros))
                {
                    object valor = comando.ExecuteScalar();
                    return Convert.ToInt32(valor);
                }
            }
            catch (SqlException ex)
            {
                throw Traducir(ex);
            }
        }

        public static List<T> Listar<T>(string procedimiento, Action<SqlParameterCollection> parametros,
                                        Func<SqlDataReader, T> mapear)
        {
            List<T> lista = new List<T>();
            try
            {
                using (SqlConnection conexion = Conexion.Abrir())
                using (SqlCommand comando = CrearComando(conexion, procedimiento, parametros))
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        lista.Add(mapear(lector));
                    }
                }
            }
            catch (SqlException ex)
            {
                throw Traducir(ex);
            }
            return lista;
        }

        public static T Obtener<T>(string procedimiento, Action<SqlParameterCollection> parametros,
                                   Func<SqlDataReader, T> mapear) where T : class
        {
            List<T> lista = Listar(procedimiento, parametros, mapear);
            return lista.Count > 0 ? lista[0] : null;
        }

        private static SqlCommand CrearComando(SqlConnection conexion, string procedimiento,
                                               Action<SqlParameterCollection> parametros)
        {
            SqlCommand comando = new SqlCommand(procedimiento, conexion);
            comando.CommandType = CommandType.StoredProcedure;
            if (parametros != null)
            {
                parametros(comando.Parameters);
            }
            return comando;
        }

        private static Exception Traducir(SqlException ex)
        {
            if (ex.Number >= 50000)
                return new ReglaNegocioException(ex.Message);
            if (ex.Number == 2627 || ex.Number == 2601)
                return new ReglaNegocioException("Ya existe un registro con esos datos.");
            if (ex.Number == 547)
                return new ReglaNegocioException("No se puede completar la operación porque el registro está relacionado con otros datos.");
            if (EsErrorDeConexion(ex))
                return new ReglaNegocioException("No se pudo conectar con la base de datos. Verifique que SQL Server esté encendido y que la cadena de conexión del Web.config sea correcta.");
            return ex;
        }

        private static bool EsErrorDeConexion(SqlException ex)
        {
            int[] numeros = { -1, 2, 26, 40, 53, 121, 233, 1225, 4060, 10060, 10061, 18456 };
            return ex.Class >= 20 || Array.IndexOf(numeros, ex.Number) >= 0;
        }

        public static string Texto(SqlDataReader lector, string columna)
        {
            object valor = lector[columna];
            return valor == DBNull.Value ? null : Convert.ToString(valor);
        }

        public static int Entero(SqlDataReader lector, string columna)
        {
            return Convert.ToInt32(lector[columna]);
        }

        public static int? EnteroNulo(SqlDataReader lector, string columna)
        {
            object valor = lector[columna];
            return valor == DBNull.Value ? (int?)null : Convert.ToInt32(valor);
        }

        public static bool Booleano(SqlDataReader lector, string columna)
        {
            return Convert.ToBoolean(lector[columna]);
        }

        public static bool? BooleanoNulo(SqlDataReader lector, string columna)
        {
            object valor = lector[columna];
            return valor == DBNull.Value ? (bool?)null : Convert.ToBoolean(valor);
        }

        public static decimal? DecimalNulo(SqlDataReader lector, string columna)
        {
            object valor = lector[columna];
            return valor == DBNull.Value ? (decimal?)null : Convert.ToDecimal(valor);
        }

        public static DateTime Fecha(SqlDataReader lector, string columna)
        {
            return Convert.ToDateTime(lector[columna]);
        }

        public static DateTime? FechaNula(SqlDataReader lector, string columna)
        {
            object valor = lector[columna];
            return valor == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(valor);
        }

        public static object Valor(object valor)
        {
            return valor ?? DBNull.Value;
        }
    }
}
