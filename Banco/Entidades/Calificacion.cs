using System;
using System.Collections.Generic;

namespace Banco.Entidades
{
    public class Calificacion
    {
        public int TotalPreguntas { get; set; }
        public int Correctas { get; set; }
        public int Incorrectas { get; set; }
        public decimal Nota { get; set; }
        public bool Aprobado { get; set; }
    }
}
