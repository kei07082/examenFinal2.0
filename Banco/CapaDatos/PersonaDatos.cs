using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Banco.Entidades;

namespace Banco.CapaDatos
{
    public class PersonaDatos
    {
        public List<Persona> Listar()
        {
            return AccesoDatos.Listar("pa_Persona_Listar", null, Mapear);
        }

        public List<Persona> ListarSinUsuario()
        {
            return AccesoDatos.Listar("pa_Persona_ListarSinUsuario", null, Mapear);
        }

        public Persona Obtener(int idPersona)
        {
            return AccesoDatos.Obtener("pa_Persona_Obtener",
                p => p.Add("@IdPersona", SqlDbType.Int).Value = idPersona, Mapear);
        }

        public int Insertar(Persona persona)
        {
            return AccesoDatos.EjecutarEscalarEntero("pa_Persona_Insertar", p => AgregarParametros(p, persona));
        }

        public void Actualizar(Persona persona)
        {
            AccesoDatos.Ejecutar("pa_Persona_Actualizar", p =>
            {
                p.Add("@IdPersona", SqlDbType.Int).Value = persona.IdPersona;
                AgregarParametros(p, persona);
            });
        }

        public void Eliminar(int idPersona)
        {
            AccesoDatos.Ejecutar("pa_Persona_Eliminar", p => p.Add("@IdPersona", SqlDbType.Int).Value = idPersona);
        }

        private static void AgregarParametros(SqlParameterCollection p, Persona persona)
        {
            p.Add("@Nombres", SqlDbType.NVarChar, 80).Value = persona.Nombres;
            p.Add("@Apellidos", SqlDbType.NVarChar, 80).Value = persona.Apellidos;
            p.Add("@Correo", SqlDbType.NVarChar, 120).Value = persona.Correo;
            p.Add("@Telefono", SqlDbType.NVarChar, 20).Value = AccesoDatos.Valor(persona.Telefono);
            p.Add("@IdTipo", SqlDbType.Int).Value = persona.IdTipo;
        }

        private static Persona Mapear(SqlDataReader r)
        {
            Persona persona = new Persona();
            persona.IdPersona = AccesoDatos.Entero(r, "IdPersona");
            persona.Nombres = AccesoDatos.Texto(r, "Nombres");
            persona.Apellidos = AccesoDatos.Texto(r, "Apellidos");
            persona.Correo = AccesoDatos.Texto(r, "Correo");
            persona.Telefono = AccesoDatos.Texto(r, "Telefono");
            persona.IdTipo = AccesoDatos.Entero(r, "IdTipo");
            persona.NombreTipo = AccesoDatos.Texto(r, "NombreTipo");
            persona.FechaRegistro = AccesoDatos.Fecha(r, "FechaRegistro");
            persona.TieneUsuario = AccesoDatos.Booleano(r, "TieneUsuario");
            return persona;
        }
    }
}
