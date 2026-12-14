using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using Banco.CapaDatos;
using Banco.Entidades;

namespace Banco.CapaLogica
{
    public class ExamenLogica
    {
        private readonly IntentoDatos datos = new IntentoDatos();

        public static decimal NotaAprobacion
        {
            get
            {
                decimal valor;
                string texto = ConfigurationManager.AppSettings["NotaAprobacion"];
                if (decimal.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, out valor)
                    && valor >= 0 && valor <= 100)
                {
                    return valor;
                }
                return 70m;
            }
        }

        public int IniciarOContinuar(UsuarioSesion usuario)
        {
            ExigirEstudiante(usuario);
            return datos.Iniciar(usuario.IdUsuario);
        }

        public List<PreguntaExamen> ObtenerPreguntas(int idIntento, UsuarioSesion usuario)
        {
            ExigirEstudiante(usuario);
            List<PreguntaExamen> preguntas = datos.ObtenerPreguntas(idIntento, usuario.IdUsuario);
            if (preguntas.Count == 0)
                throw new ReglaNegocioException("El examen no existe o ya fue finalizado.");
            return preguntas;
        }

        public void GuardarRespuesta(int idIntento, UsuarioSesion usuario, int idPregunta, int? idRespuesta)
        {
            ExigirEstudiante(usuario);
            datos.GuardarRespuesta(idIntento, usuario.IdUsuario, idPregunta, idRespuesta);
        }

        public Calificacion Finalizar(int idIntento, UsuarioSesion usuario)
        {
            ExigirEstudiante(usuario);
            List<ClaveCalificacion> claves = datos.ObtenerClaveCalificacion(idIntento, usuario.IdUsuario);

            if (claves.Count == 0)
            {
                Intento yaFinalizado = datos.ObtenerResultado(idIntento, usuario.IdUsuario, false);
                if (yaFinalizado == null)
                    throw new ReglaNegocioException("El examen no existe o no le pertenece.");
                return new Calificacion
                {
                    TotalPreguntas = yaFinalizado.TotalPreguntas,
                    Correctas = yaFinalizado.Correctas ?? 0,
                    Incorrectas = yaFinalizado.Incorrectas,
                    Nota = yaFinalizado.Nota ?? 0,
                    Aprobado = yaFinalizado.Aprobado == true
                };
            }

            Calificacion calificacion = Calcular(claves, NotaAprobacion);
            datos.Finalizar(idIntento, usuario.IdUsuario, calificacion);
            return calificacion;
        }

        public static Calificacion Calcular(List<ClaveCalificacion> claves, decimal notaAprobacion)
        {
            int total = claves.Count;
            int correctas = 0;
            foreach (ClaveCalificacion clave in claves)
            {
                if (clave.IdRespuestaSeleccionada.HasValue &&
                    clave.IdRespuestaSeleccionada == clave.IdRespuestaCorrecta)
                {
                    correctas++;
                }
            }

            decimal nota = total == 0 ? 0m
                : Math.Round(correctas * 100m / total, 2, MidpointRounding.AwayFromZero);

            return new Calificacion
            {
                TotalPreguntas = total,
                Correctas = correctas,
                Incorrectas = total - correctas,
                Nota = nota,
                Aprobado = nota >= notaAprobacion
            };
        }

        public Intento ObtenerResultado(int idIntento, UsuarioSesion usuario)
        {
            Intento intento = datos.ObtenerResultado(idIntento, usuario.IdUsuario, usuario.EsAdministrador);
            if (intento == null)
                throw new ReglaNegocioException("No se encontró el resultado o no tiene permiso para verlo.");
            return intento;
        }

        public List<DetalleResultado> ObtenerDetalle(int idIntento, UsuarioSesion usuario)
        {
            return datos.ObtenerDetalle(idIntento, usuario.IdUsuario, usuario.EsAdministrador);
        }

        public List<Intento> HistorialPropio(UsuarioSesion usuario)
        {
            return datos.ListarPorUsuario(usuario.IdUsuario);
        }

        public List<Intento> HistorialCompleto(UsuarioSesion usuario, string busqueda)
        {
            if (!usuario.EsAdministrador)
                throw new ReglaNegocioException("Solo el administrador puede ver todos los intentos.");
            return datos.ListarTodos(Validar.Opcional(busqueda, "Búsqueda", 120));
        }

        private static void ExigirEstudiante(UsuarioSesion usuario)
        {
            if (usuario == null || usuario.Rol != UsuarioSesion.RolEstudiante)
                throw new ReglaNegocioException("Solo los estudiantes pueden realizar el examen.");
        }
    }
}
