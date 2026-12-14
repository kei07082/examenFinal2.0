using System.Text.RegularExpressions;
using Banco.Entidades;

namespace Banco.CapaLogica
{
    internal static class Validar
    {
        private static readonly Regex PatronCorreo =
            new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

        private static readonly Regex PatronTelefono =
            new Regex(@"^[0-9+\-\s()]{7,20}$", RegexOptions.Compiled);

        public static string Requerido(string valor, string campo, int maximo)
        {
            string limpio = (valor ?? string.Empty).Trim();
            if (limpio.Length == 0)
                throw new ReglaNegocioException("El campo " + campo + " es obligatorio.");
            if (limpio.Length > maximo)
                throw new ReglaNegocioException("El campo " + campo + " admite como máximo " + maximo + " caracteres.");
            return limpio;
        }

        public static string Opcional(string valor, string campo, int maximo)
        {
            string limpio = (valor ?? string.Empty).Trim();
            if (limpio.Length == 0) return null;
            if (limpio.Length > maximo)
                throw new ReglaNegocioException("El campo " + campo + " admite como máximo " + maximo + " caracteres.");
            return limpio;
        }

        public static string Correo(string valor)
        {
            string correo = Requerido(valor, "Correo", 120).ToLowerInvariant();
            if (!PatronCorreo.IsMatch(correo))
                throw new ReglaNegocioException("El correo electrónico no tiene un formato válido.");
            return correo;
        }

        public static string Telefono(string valor)
        {
            string telefono = Opcional(valor, "Teléfono", 20);
            if (telefono != null && !PatronTelefono.IsMatch(telefono))
                throw new ReglaNegocioException("El teléfono solo puede tener números, espacios, guiones o el signo +.");
            return telefono;
        }

        public static void Id(int id, string campo)
        {
            if (id <= 0)
                throw new ReglaNegocioException("Debe seleccionar " + campo + ".");
        }
    }
}
