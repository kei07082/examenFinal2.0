using System;
using System.Collections.Generic;

namespace Banco.Entidades
{
    public class Pregunta
    {
        public Pregunta()
        {
            Respuestas = new List<Respuesta>();
            Activa = true;
        }

        public int IdPregunta { get; set; }
        public string Descripcion { get; set; }
        public bool Activa { get; set; }
        public DateTime FechaCreacion { get; set; }
        public int CantidadOpciones { get; set; }
        public bool EnUso { get; set; }
        public List<Respuesta> Respuestas { get; set; }
    }
}
