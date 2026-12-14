using System;
using System.Collections.Generic;

namespace Banco.Entidades
{
    [Serializable]
    public class Respuesta
    {
        public int IdRespuesta { get; set; }
        public int IdPregunta { get; set; }
        public string Descripcion { get; set; }
        public bool EsCorrecta { get; set; }
        public bool EnUso { get; set; }
    }
}
