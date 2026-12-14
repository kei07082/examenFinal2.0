using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Banco.Entidades;

namespace Banco.CapaDatos
{
    public class PreguntaDatos
    {
        public List<Pregunta> Listar()
        {
            return AccesoDatos.Listar("pa_Pregunta_Listar", null, MapearPregunta);
        }

        public Pregunta Obtener(int idPregunta)
        {
            Pregunta pregunta = AccesoDatos.Obtener("pa_Pregunta_Obtener",
                p => p.Add("@IdPregunta", SqlDbType.Int).Value = idPregunta, MapearPregunta);
            if (pregunta != null)
            {
                pregunta.Respuestas = AccesoDatos.Listar("pa_Respuesta_ListarPorPregunta",
                    p => p.Add("@IdPregunta", SqlDbType.Int).Value = idPregunta, MapearRespuesta);
            }
            return pregunta;
        }

        public int Guardar(Pregunta pregunta)
        {
            DataTable opciones = new DataTable();
            opciones.Columns.Add("IdRespuesta", typeof(int));
            opciones.Columns.Add("Descripcion", typeof(string));
            opciones.Columns.Add("EsCorrecta", typeof(bool));
            foreach (Respuesta r in pregunta.Respuestas)
            {
                opciones.Rows.Add(r.IdRespuesta > 0 ? (object)r.IdRespuesta : System.DBNull.Value,
                                  r.Descripcion, r.EsCorrecta);
            }

            return AccesoDatos.EjecutarEscalarEntero("pa_Pregunta_Guardar", p =>
            {
                p.Add("@IdPregunta", SqlDbType.Int).Value = pregunta.IdPregunta;
                p.Add("@Descripcion", SqlDbType.NVarChar, 500).Value = pregunta.Descripcion;
                p.Add("@Activa", SqlDbType.Bit).Value = pregunta.Activa;
                SqlParameter tabla = p.Add("@Respuestas", SqlDbType.Structured);
                tabla.TypeName = "dbo.ListaRespuestas";
                tabla.Value = opciones;
            });
        }

        public void Eliminar(int idPregunta)
        {
            AccesoDatos.Ejecutar("pa_Pregunta_Eliminar", p => p.Add("@IdPregunta", SqlDbType.Int).Value = idPregunta);
        }

        private static Pregunta MapearPregunta(SqlDataReader r)
        {
            Pregunta pregunta = new Pregunta();
            pregunta.IdPregunta = AccesoDatos.Entero(r, "IdPregunta");
            pregunta.Descripcion = AccesoDatos.Texto(r, "Descripcion");
            pregunta.Activa = AccesoDatos.Booleano(r, "Activa");
            pregunta.FechaCreacion = AccesoDatos.Fecha(r, "FechaCreacion");
            pregunta.CantidadOpciones = AccesoDatos.Entero(r, "CantidadOpciones");
            pregunta.EnUso = AccesoDatos.Booleano(r, "EnUso");
            return pregunta;
        }

        private static Respuesta MapearRespuesta(SqlDataReader r)
        {
            Respuesta respuesta = new Respuesta();
            respuesta.IdRespuesta = AccesoDatos.Entero(r, "IdRespuesta");
            respuesta.IdPregunta = AccesoDatos.Entero(r, "IdPregunta");
            respuesta.Descripcion = AccesoDatos.Texto(r, "Descripcion");
            respuesta.EsCorrecta = AccesoDatos.Booleano(r, "EsCorrecta");
            respuesta.EnUso = AccesoDatos.Booleano(r, "EnUso");
            return respuesta;
        }
    }
}
