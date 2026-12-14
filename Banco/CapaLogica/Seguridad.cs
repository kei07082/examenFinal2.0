using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Banco.Entidades;

namespace Banco.CapaLogica
{
    public static class Seguridad
    {
        public const int Iteraciones = 100000;
        private const int TamanoSal = 16;
        private const int TamanoHash = 32;

        public static void CrearHash(string clave, out byte[] hash, out byte[] sal)
        {
            sal = new byte[TamanoSal];
            using (RandomNumberGenerator generador = RandomNumberGenerator.Create())
            {
                generador.GetBytes(sal);
            }
            hash = CalcularHash(clave, sal, Iteraciones);
        }

        public static bool Verificar(string clave, byte[] hashGuardado, byte[] sal, int iteraciones)
        {
            byte[] hashCalculado = CalcularHash(clave, sal, iteraciones);
            return IgualesEnTiempoConstante(hashCalculado, hashGuardado);
        }

        public static void ValidarClaveNueva(string clave, string confirmacion)
        {
            if (string.IsNullOrEmpty(clave))
                throw new ReglaNegocioException("La contraseña es obligatoria.");
            if (clave.Length < 8 || clave.Length > 100)
                throw new ReglaNegocioException("La contraseña debe tener entre 8 y 100 caracteres.");
            if (!Regex.IsMatch(clave, "[A-Za-z]") || !Regex.IsMatch(clave, "[0-9]"))
                throw new ReglaNegocioException("La contraseña debe tener al menos una letra y un número.");
            if (clave != confirmacion)
                throw new ReglaNegocioException("La contraseña y su confirmación no coinciden.");
        }

        private static byte[] CalcularHash(string clave, byte[] sal, int iteraciones)
        {
            using (Rfc2898DeriveBytes pbkdf2 =
                   new Rfc2898DeriveBytes(clave ?? string.Empty, sal, iteraciones, HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(TamanoHash);
            }
        }

        private static bool IgualesEnTiempoConstante(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length) return false;
            int diferencia = 0;
            for (int i = 0; i < a.Length; i++)
            {
                diferencia |= a[i] ^ b[i];
            }
            return diferencia == 0;
        }
    }
}
