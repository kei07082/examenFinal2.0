using System.Collections.Generic;
using Banco.CapaDatos;
using Banco.Entidades;

namespace Banco.CapaLogica
{
    public class PersonaLogica
    {
        private readonly PersonaDatos datos = new PersonaDatos();

        public List<Persona> Listar()
        {
            return datos.Listar();
        }

        public List<Persona> ListarSinUsuario()
        {
            return datos.ListarSinUsuario();
        }

        public Persona Obtener(int idPersona)
        {
            Persona persona = datos.Obtener(idPersona);
            if (persona == null) throw new ReglaNegocioException("La persona no existe.");
            return persona;
        }

        public void Guardar(Persona persona)
        {
            persona.Nombres = Validar.Requerido(persona.Nombres, "Nombres", 80);
            persona.Apellidos = Validar.Requerido(persona.Apellidos, "Apellidos", 80);
            persona.Correo = Validar.Correo(persona.Correo);
            persona.Telefono = Validar.Telefono(persona.Telefono);
            Validar.Id(persona.IdTipo, "un tipo de persona");

            if (persona.IdPersona == 0) datos.Insertar(persona);
            else datos.Actualizar(persona);
        }

        public void Eliminar(int idPersona)
        {
            datos.Eliminar(idPersona);
        }
    }
}
