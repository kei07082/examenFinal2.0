using System;
using System.Collections.Generic;

namespace Banco.Entidades
{
    [Serializable]
    public class PreguntaExamen
    {
        public PreguntaExamen()
        {
            Opciones = new List<OpcionExamen>();
        }

        public int Orden { get; set; }
        public int IdPregunta { get; set; }
        public string Descripcion { get; set; }
        public int? IdRespuestaSeleccionada { get; set; }
        public List<OpcionExamen> Opciones { get; set; }
    }

    [Serializable]
    public class OpcionExamen
    {
        public int IdRespuesta { get; set; }
        public string Descripcion { get; set; }
    }
}
