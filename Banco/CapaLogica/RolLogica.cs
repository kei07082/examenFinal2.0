using System.Collections.Generic;
using Banco.CapaDatos;
using Banco.Entidades;

namespace Banco.CapaLogica
{
    public class RolLogica
    {
        private readonly RolDatos datos = new RolDatos();

        public List<Rol> Listar()
        {
            return datos.Listar();
        }

        public Rol Obtener(int idRol)
        {
            Rol rol = datos.Obtener(idRol);
            if (rol == null) throw new ReglaNegocioException("El rol no existe.");
            return rol;
        }

        public void Guardar(Rol rol)
        {
            rol.Nombre = Validar.Requerido(rol.Nombre, "Nombre", 50);
            rol.Descripcion = Validar.Opcional(rol.Descripcion, "Descripción", 200);
            if (rol.IdRol == 0) datos.Insertar(rol);
            else datos.Actualizar(rol);
        }

        public void Eliminar(int idRol)
        {
            datos.Eliminar(idRol);
        }
    }
}
