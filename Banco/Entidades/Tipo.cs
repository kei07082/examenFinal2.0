using System;
using System.Collections.Generic;

namespace Banco.Entidades
{
    public class Tipo
    {
        public int IdTipo { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public int CantidadPersonas { get; set; }
    }
}
