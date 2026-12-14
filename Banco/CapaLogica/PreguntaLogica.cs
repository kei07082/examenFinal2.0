using System;
using System.Collections.Generic;
using Banco.CapaDatos;
using Banco.Entidades;

namespace Banco.CapaLogica
{
    public class PreguntaLogica
    {
        private readonly PreguntaDatos datos = new PreguntaDatos();

        public List<Pregunta> Listar()
        {
            return datos.Listar();
        }

        public Pregunta Obtener(int idPregunta)
        {
            Pregunta pregunta = datos.Obtener(idPregunta);
            if (pregunta == null) throw new ReglaNegocioException("La pregunta no existe.");
            return pregunta;
        }

        public int Guardar(Pregunta pregunta)
        {
            pregunta.Descripcion = Validar.Requerido(pregunta.Descripcion, "Pregunta", 500);

            if (pregunta.Respuestas == null || pregunta.Respuestas.Count < 2)
                throw new ReglaNegocioException("La pregunta debe tener al menos 2 opciones.");

            int correctas = 0;
            HashSet<string> textos = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < pregunta.Respuestas.Count; i++)
            {
                Respuesta opcion = pregunta.Respuestas[i];
                opcion.Descripcion = Validar.Requerido(opcion.Descripcion, "Opción " + (i + 1), 300);
                if (!textos.Add(opcion.Descripcion))
                    throw new ReglaNegocioException("Hay dos opciones con el mismo texto: \"" + opcion.Descripcion + "\".");
                if (opcion.EsCorrecta) correctas++;
            }

            if (correctas != 1)
                throw new ReglaNegocioException("Debe marcar exactamente una respuesta correcta.");

            return datos.Guardar(pregunta);
        }

        public void Eliminar(int idPregunta)
        {
            datos.Eliminar(idPregunta);
        }
    }
}
