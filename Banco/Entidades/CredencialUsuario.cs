using System;
using System.Collections.Generic;

namespace Banco.Entidades
{
    public class CredencialUsuario
    {
        public int IdUsuario { get; set; }
        public string NombreCompleto { get; set; }
        public string Correo { get; set; }
        public string NombreRol { get; set; }
        public byte[] ClaveHash { get; set; }
        public byte[] ClaveSal { get; set; }
        public int Iteraciones { get; set; }
        public bool Activo { get; set; }
    }
}
