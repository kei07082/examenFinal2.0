using System;
using System.Collections.Generic;
using System.Linq;
using Banco.Entidades;

namespace Banco.CapaDatos
{
    public class IntentoDatos
    {
        class Det { public int IdPregunta, Orden; public int? Sel, Correcta; public bool? Ok; }
        class Int { public int Id, IdUsuario; public string Estado = "EnCurso"; public DateTime Inicio = DateTime.Now; public DateTime? Fin; public int? Correctas; public decimal? Nota; public bool? Aprobado; public List<Det> D = new List<Det>(); }
        static readonly object candado = new object();
        static readonly List<Int> intentos = new List<Int>();

        public static readonly Dictionary<int, int[]> Opc = new Dictionary<int, int[]> { {1, new[]{11,12}}, {2, new[]{21,22,23}}, {3, new[]{31,32,33,34}} };
        public static readonly Dictionary<int, int> Cor = new Dictionary<int, int> { {1,11}, {2,22}, {3,34} };
        public static int LlamadasGuardar = 0;

        Int Mio(int id, int u, bool enCurso) { var i = intentos.FirstOrDefault(x => x.Id == id && x.IdUsuario == u); return i != null && (!enCurso || i.Estado == "EnCurso") ? i : null; }

        public int Iniciar(int u) { lock (candado) {
            var i = intentos.FirstOrDefault(x => x.IdUsuario == u && x.Estado == "EnCurso");
            if (i == null) { i = new Int { Id = intentos.Count + 1, IdUsuario = u }; int o = 1; foreach (var p in Opc.Keys) i.D.Add(new Det { IdPregunta = p, Orden = o++ }); intentos.Add(i); }
            return i.Id; } }

        public List<PreguntaExamen> ObtenerPreguntas(int id, int u) { lock (candado) {
            var i = Mio(id, u, true); var l = new List<PreguntaExamen>(); if (i == null) return l;
            foreach (var d in i.D) { var p = new PreguntaExamen { Orden = d.Orden, IdPregunta = d.IdPregunta, Descripcion = "Pregunta " + d.IdPregunta, IdRespuestaSeleccionada = d.Sel };
                foreach (var r in Opc[d.IdPregunta]) p.Opciones.Add(new OpcionExamen { IdRespuesta = r, Descripcion = "Opcion " + r }); l.Add(p); }
            return l; } }

        public void GuardarRespuesta(int id, int u, int idPregunta, int? idRespuesta) { lock (candado) {
            LlamadasGuardar++;
            var i = Mio(id, u, true); if (i == null) throw new ReglaNegocioException("El intento no existe, no es suyo o ya fue finalizado.");
            var d = i.D.FirstOrDefault(x => x.IdPregunta == idPregunta); if (d == null) throw new ReglaNegocioException("La pregunta no pertenece a este examen.");
            if (idRespuesta.HasValue && !Opc[idPregunta].Contains(idRespuesta.Value)) throw new ReglaNegocioException("La respuesta no pertenece a la pregunta.");
            d.Sel = idRespuesta; } }

        public List<ClaveCalificacion> ObtenerClaveCalificacion(int id, int u) { lock (candado) {
            var i = Mio(id, u, true); var l = new List<ClaveCalificacion>(); if (i == null) return l;
            foreach (var d in i.D) l.Add(new ClaveCalificacion { IdPregunta = d.IdPregunta, IdRespuestaSeleccionada = d.Sel, IdRespuestaCorrecta = Cor[d.IdPregunta] });
            return l; } }

        public void Finalizar(int id, int u, Calificacion c) { lock (candado) {
            var i = Mio(id, u, false); if (i == null) throw new ReglaNegocioException("El intento no existe, no es suyo o ya fue finalizado.");
            if (i.Estado != "EnCurso") return;
            i.Estado = "Finalizado"; i.Fin = DateTime.Now; i.Correctas = c.Correctas; i.Nota = c.Nota; i.Aprobado = c.Aprobado;
            foreach (var d in i.D) { d.Correcta = Cor[d.IdPregunta]; d.Ok = d.Sel.HasValue && d.Sel == d.Correcta; }
            if (i.D.Count(x => x.Ok == true) != c.Correctas) throw new ReglaNegocioException("Las respuestas correctas cambiaron mientras se calificaba."); } }

        Intento Map(Int i) { return new Intento { IdIntento = i.Id, IdUsuario = i.IdUsuario, NombreEstudiante = "Usuario " + i.IdUsuario, Correo = "u" + i.IdUsuario + "@x.edu", FechaInicio = i.Inicio, FechaFin = i.Fin, TotalPreguntas = i.D.Count, Correctas = i.Correctas, Nota = i.Nota, Aprobado = i.Aprobado, Estado = i.Estado }; }
        public List<Intento> ListarPorUsuario(int u) { lock (candado) return intentos.Where(x => x.IdUsuario == u).Select(Map).ToList(); }
        public List<Intento> ListarTodos(string b) { lock (candado) return intentos.Select(Map).ToList(); }
        public Intento ObtenerResultado(int id, int u, bool admin) { lock (candado) { var i = intentos.FirstOrDefault(x => x.Id == id && x.Estado == "Finalizado" && (admin || x.IdUsuario == u)); return i == null ? null : Map(i); } }
        public List<DetalleResultado> ObtenerDetalle(int id, int u, bool admin) { lock (candado) {
            var i = intentos.FirstOrDefault(x => x.Id == id && x.Estado == "Finalizado" && (admin || x.IdUsuario == u)); var l = new List<DetalleResultado>(); if (i == null) return l;
            foreach (var d in i.D) l.Add(new DetalleResultado { Orden = d.Orden, IdPregunta = d.IdPregunta, Pregunta = "Pregunta " + d.IdPregunta, RespuestaSeleccionada = d.Sel.HasValue ? "Opcion " + d.Sel : null, RespuestaCorrecta = "Opcion " + d.Correcta, EsCorrecta = d.Ok == true });
            return l; } }
    }
}
