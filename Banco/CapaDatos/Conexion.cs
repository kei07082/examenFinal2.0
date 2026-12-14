using System.Configuration;
using System.Data.SqlClient;

namespace Banco.CapaDatos
{
    internal static class Conexion
    {
        public static SqlConnection Abrir()
        {
            string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection conexion = new SqlConnection(cadena);
            conexion.Open();
            return conexion;
        }
    }
}
