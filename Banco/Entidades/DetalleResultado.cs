using System;
using System.Collections.Generic;

namespace Banco.Entidades
{
    public class DetalleResultado
    {
        public int Orden { get; set; }
        public int IdPregunta { get; set; }
        public string Pregunta { get; set; }
        public string RespuestaSeleccionada { get; set; }
        public string RespuestaCorrecta { get; set; }
        public bool EsCorrecta { get; set; }
    }
}
