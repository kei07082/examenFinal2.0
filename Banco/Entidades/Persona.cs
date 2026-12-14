using System;
using System.Collections.Generic;

namespace Banco.Entidades
{
    public class Persona
    {
        public int IdPersona { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Correo { get; set; }
        public string Telefono { get; set; }
        public int IdTipo { get; set; }
        public string NombreTipo { get; set; }
        public DateTime FechaRegistro { get; set; }
        public bool TieneUsuario { get; set; }

        public string NombreCompleto
        {
            get { return Nombres + " " + Apellidos; }
        }
    }
}
