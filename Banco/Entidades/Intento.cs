using System;
using System.Collections.Generic;

namespace Banco.Entidades
{
    public class Intento
    {
        public int IdIntento { get; set; }
        public int IdUsuario { get; set; }
        public string NombreEstudiante { get; set; }
        public string Correo { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public int TotalPreguntas { get; set; }
        public int? Correctas { get; set; }
        public decimal? Nota { get; set; }
        public bool? Aprobado { get; set; }
        public string Estado { get; set; }

        public int Incorrectas
        {
            get { return TotalPreguntas - (Correctas ?? 0); }
        }

        public string EstadoTexto
        {
            get
            {
                if (Estado != "Finalizado") return "En curso";
                return Aprobado == true ? "Aprobado" : "Reprobado";
            }
        }
    }
}
