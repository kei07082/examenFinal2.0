using System;
using System.Collections.Generic;

namespace Banco.Entidades
{
    [Serializable]
    public class ReglaNegocioException : Exception
    {
        public ReglaNegocioException(string mensaje) : base(mensaje) { }
    }
}
