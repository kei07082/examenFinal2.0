using System;
using System.Collections.Generic;

namespace Banco.Entidades
{
    public class Rol
    {
        public int IdRol { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public bool EsSistema { get; set; }
        public int CantidadUsuarios { get; set; }
    }
}
