using System.Collections.Generic;
using Banco.CapaDatos;
using Banco.Entidades;

namespace Banco.CapaLogica
{
    public class TipoLogica
    {
        private readonly TipoDatos datos = new TipoDatos();

        public List<Tipo> Listar()
        {
            return datos.Listar();
        }

        public Tipo Obtener(int idTipo)
        {
            Tipo tipo = datos.Obtener(idTipo);
            if (tipo == null) throw new ReglaNegocioException("El tipo no existe.");
            return tipo;
        }

        public void Guardar(Tipo tipo)
        {
            tipo.Nombre = Validar.Requerido(tipo.Nombre, "Nombre", 50);
            tipo.Descripcion = Validar.Opcional(tipo.Descripcion, "Descripción", 200);
            if (tipo.IdTipo == 0) datos.Insertar(tipo);
            else datos.Actualizar(tipo);
        }

        public void Eliminar(int idTipo)
        {
            datos.Eliminar(idTipo);
        }
    }
}
