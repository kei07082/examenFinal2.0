using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Banco.Entidades;

namespace Banco.CapaDatos
{
    public class IntentoDatos
    {
        public int Iniciar(int idUsuario)
        {
            return AccesoDatos.EjecutarEscalarEntero("pa_Intento_Iniciar",
                p => p.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario);
        }

        public List<PreguntaExamen> ObtenerPreguntas(int idIntento, int idUsuario)
        {
            List<PreguntaExamen> preguntas = AccesoDatos.Listar("pa_Intento_ObtenerPreguntas",
                p => AgregarIntentoUsuario(p, idIntento, idUsuario),
                r => new PreguntaExamen
                {
                    Orden = AccesoDatos.Entero(r, "Orden"),
                    IdPregunta = AccesoDatos.Entero(r, "IdPregunta"),
                    Descripcion = AccesoDatos.Texto(r, "Descripcion"),
                    IdRespuestaSeleccionada = AccesoDatos.EnteroNulo(r, "IdRespuestaSeleccionada")
                });

            if (preguntas.Count == 0) return preguntas;

            Dictionary<int, PreguntaExamen> porId = new Dictionary<int, PreguntaExamen>();
            foreach (PreguntaExamen pregunta in preguntas)
            {
                porId[pregunta.IdPregunta] = pregunta;
            }

            AccesoDatos.Listar("pa_Intento_ObtenerOpciones",
                p => AgregarIntentoUsuario(p, idIntento, idUsuario),
                r =>
                {
                    int idPregunta = AccesoDatos.Entero(r, "IdPregunta");
                    OpcionExamen opcion = new OpcionExamen
                    {
                        IdRespuesta = AccesoDatos.Entero(r, "IdRespuesta"),
                        Descripcion = AccesoDatos.Texto(r, "Descripcion")
                    };
                    PreguntaExamen destino;
                    if (porId.TryGetValue(idPregunta, out destino))
                    {
                        destino.Opciones.Add(opcion);
                    }
                    return opcion;
                });

            return preguntas;
        }

        public void GuardarRespuesta(int idIntento, int idUsuario, int idPregunta, int? idRespuesta)
        {
            AccesoDatos.Ejecutar("pa_Intento_GuardarRespuesta", p =>
            {
                AgregarIntentoUsuario(p, idIntento, idUsuario);
                p.Add("@IdPregunta", SqlDbType.Int).Value = idPregunta;
                p.Add("@IdRespuesta", SqlDbType.Int).Value = AccesoDatos.Valor(idRespuesta);
            });
        }

        public List<ClaveCalificacion> ObtenerClaveCalificacion(int idIntento, int idUsuario)
        {
            return AccesoDatos.Listar("pa_Intento_ObtenerClaveCalificacion",
                p => AgregarIntentoUsuario(p, idIntento, idUsuario),
                r => new ClaveCalificacion
                {
                    IdPregunta = AccesoDatos.Entero(r, "IdPregunta"),
                    IdRespuestaSeleccionada = AccesoDatos.EnteroNulo(r, "IdRespuestaSeleccionada"),
                    IdRespuestaCorrecta = AccesoDatos.EnteroNulo(r, "IdRespuestaCorrecta")
                });
        }

        public void Finalizar(int idIntento, int idUsuario, Calificacion calificacion)
        {
            AccesoDatos.Ejecutar("pa_Intento_Finalizar", p =>
            {
                AgregarIntentoUsuario(p, idIntento, idUsuario);
                p.Add("@Correctas", SqlDbType.Int).Value = calificacion.Correctas;
                SqlParameter nota = p.Add("@Nota", SqlDbType.Decimal);
                nota.Precision = 5;
                nota.Scale = 2;
                nota.Value = calificacion.Nota;
                p.Add("@Aprobado", SqlDbType.Bit).Value = calificacion.Aprobado;
            });
        }

        public List<Intento> ListarPorUsuario(int idUsuario)
        {
            return AccesoDatos.Listar("pa_Intento_ListarPorUsuario",
                p => p.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario, MapearIntento);
        }

        public List<Intento> ListarTodos(string busqueda)
        {
            return AccesoDatos.Listar("pa_Intento_ListarTodos",
                p => p.Add("@Busqueda", SqlDbType.NVarChar, 120).Value = AccesoDatos.Valor(busqueda),
                MapearIntento);
        }

        public Intento ObtenerResultado(int idIntento, int idUsuario, bool esAdministrador)
        {
            return AccesoDatos.Obtener("pa_Intento_ObtenerResultado", p =>
            {
                AgregarIntentoUsuario(p, idIntento, idUsuario);
                p.Add("@EsAdministrador", SqlDbType.Bit).Value = esAdministrador;
            }, MapearIntento);
        }

        public List<DetalleResultado> ObtenerDetalle(int idIntento, int idUsuario, bool esAdministrador)
        {
            return AccesoDatos.Listar("pa_Intento_ObtenerDetalle", p =>
            {
                AgregarIntentoUsuario(p, idIntento, idUsuario);
                p.Add("@EsAdministrador", SqlDbType.Bit).Value = esAdministrador;
            },
            r => new DetalleResultado
            {
                Orden = AccesoDatos.Entero(r, "Orden"),
                IdPregunta = AccesoDatos.Entero(r, "IdPregunta"),
                Pregunta = AccesoDatos.Texto(r, "Pregunta"),
                RespuestaSeleccionada = AccesoDatos.Texto(r, "RespuestaSeleccionada"),
                RespuestaCorrecta = AccesoDatos.Texto(r, "RespuestaCorrecta"),
                EsCorrecta = AccesoDatos.Booleano(r, "EsCorrecta")
            });
        }

        private static void AgregarIntentoUsuario(SqlParameterCollection p, int idIntento, int idUsuario)
        {
            p.Add("@IdIntento", SqlDbType.Int).Value = idIntento;
            p.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario;
        }

        private static Intento MapearIntento(SqlDataReader r)
        {
            Intento intento = new Intento();
            intento.IdIntento = AccesoDatos.Entero(r, "IdIntento");
            intento.IdUsuario = AccesoDatos.Entero(r, "IdUsuario");
            intento.NombreEstudiante = AccesoDatos.Texto(r, "NombreEstudiante");
            intento.Correo = AccesoDatos.Texto(r, "Correo");
            intento.FechaInicio = AccesoDatos.Fecha(r, "FechaInicio");
            intento.FechaFin = AccesoDatos.FechaNula(r, "FechaFin");
            intento.TotalPreguntas = AccesoDatos.Entero(r, "TotalPreguntas");
            intento.Correctas = AccesoDatos.EnteroNulo(r, "Correctas");
            intento.Nota = AccesoDatos.DecimalNulo(r, "Nota");
            intento.Aprobado = AccesoDatos.BooleanoNulo(r, "Aprobado");
            intento.Estado = AccesoDatos.Texto(r, "Estado");
            return intento;
        }
    }
}
