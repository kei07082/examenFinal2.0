using System;
using System.Collections.Generic;

namespace Banco.Entidades
{
    [Serializable]
    public class UsuarioSesion
    {
        public const string RolAdministrador = "Administrador";
        public const string RolEstudiante = "Estudiante";

        public int IdUsuario { get; set; }
        public string NombreCompleto { get; set; }
        public string Correo { get; set; }
        public string Rol { get; set; }

        public bool EsAdministrador
        {
            get { return Rol == RolAdministrador; }
        }
    }
}
