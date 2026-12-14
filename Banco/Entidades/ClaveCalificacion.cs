using System;
using System.Collections.Generic;

namespace Banco.Entidades
{
    public class ClaveCalificacion
    {
        public int IdPregunta { get; set; }
        public int? IdRespuestaSeleccionada { get; set; }
        public int? IdRespuestaCorrecta { get; set; }
    }
}
