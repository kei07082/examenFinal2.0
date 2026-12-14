using System;
using System.Collections.Generic;
using Banco.CapaLogica;
using Banco.Entidades;

class PruebasLogica
{
    static int fallos = 0;
    static void Ok(bool c, string n) { Console.WriteLine((c ? "OK   " : "FALLA") + "  " + n); if (!c) fallos++; }
    static byte[] Hex(string h) { h = h.Substring(2); var b = new byte[h.Length/2]; for (int i=0;i<b.Length;i++) b[i]=Convert.ToByte(h.Substring(i*2,2),16); return b; }
    static ClaveCalificacion K(int? sel, int cor) { return new ClaveCalificacion { IdPregunta = cor, IdRespuestaSeleccionada = sel, IdRespuestaCorrecta = cor }; }

    static void Main()
    {
        Ok(Seguridad.Verificar("Admin123!", Hex("0xE73B9E2D68B1E86A43A13EF6C94A09551FB8AFE7A6A79C53D58EED07BC4E4C97"), Hex("0x2A04F57B6E0C1FA274457752F127D49B"), 100000), "Hash admin del script = C#");
        Ok(Seguridad.Verificar("Estudiante123!", Hex("0xD12021C8802E08B39A6B255CACB5A61B8B7A1E15C5AB778B962DF804E6347F16"), Hex("0x1BB33D3B2214175FD710F9DF8373C0CD"), 100000), "Hash Ana del script = C#");
        Ok(!Seguridad.Verificar("admin123!", Hex("0xE73B9E2D68B1E86A43A13EF6C94A09551FB8AFE7A6A79C53D58EED07BC4E4C97"), Hex("0x2A04F57B6E0C1FA274457752F127D49B"), 100000), "Contraseña incorrecta rechazada");
        byte[] h1, s1, h2, s2; Seguridad.CrearHash("Clave1234", out h1, out s1); Seguridad.CrearHash("Clave1234", out h2, out s2);
        Ok(Convert.ToBase64String(h1) != Convert.ToBase64String(h2), "Misma clave -> hash distinto (sal aleatoria)");
        Ok(Seguridad.Verificar("Clave1234", h1, s1, Seguridad.Iteraciones), "Hash nuevo se verifica");
        try { Seguridad.ValidarClaveNueva("abc", "abc"); Ok(false, "Clave corta rechazada"); } catch (ReglaNegocioException) { Ok(true, "Clave corta rechazada"); }
        try { Seguridad.ValidarClaveNueva("Clave1234", "Clave12345"); Ok(false, "Confirmación distinta rechazada"); } catch (ReglaNegocioException) { Ok(true, "Confirmación distinta rechazada"); }

        var c = ExamenLogica.Calcular(new List<ClaveCalificacion> { K(1,1), K(2,2), K(9,3), K(null,4) }, 70);
        Ok(c.Correctas == 2 && c.Incorrectas == 2 && c.Nota == 50m && !c.Aprobado, "2 de 4 = 50, reprobado; sin responder = incorrecta");
        var claves10 = new List<ClaveCalificacion>(); for (int i=1;i<=10;i++) claves10.Add(K(i<=7? i : 0, i));
        c = ExamenLogica.Calcular(claves10, 70);
        Ok(c.Nota == 70m && c.Aprobado, "7 de 10 = 70, aprobado (nota mínima incluida)");
        var claves3 = new List<ClaveCalificacion> { K(1,1), K(2,2), K(0,3) };
        c = ExamenLogica.Calcular(claves3, 70);
        Ok(c.Nota == 66.67m && !c.Aprobado, "2 de 3 = 66.67, reprobado");
        c = ExamenLogica.Calcular(new List<ClaveCalificacion> { K(1,1), K(2,2) }, 70);
        Ok(c.Nota == 100m, "Todo correcto = 100");
        c = ExamenLogica.Calcular(new List<ClaveCalificacion> { K(null,1), K(null,2) }, 70);
        Ok(c.Nota == 0m, "Nada respondido = 0");

        var k = K(5, 1); k.IdRespuestaSeleccionada = 1; k.IdRespuestaSeleccionada = 5; k.IdRespuestaSeleccionada = 1;
        c = ExamenLogica.Calcular(new List<ClaveCalificacion> { k, K(3,2) }, 70);
        Ok(c.Correctas == 1 && c.Nota == 50m, "Cambiar la respuesta varias veces cuenta una sola vez");
        c = ExamenLogica.Calcular(new List<ClaveCalificacion>(), 70);
        Ok(c.Nota == 0m && c.TotalPreguntas == 0, "Lista vacía no divide entre cero");

        Console.WriteLine(fallos == 0 ? "\nTODAS LAS PRUEBAS PASARON" : "\nFALLAS: " + fallos);
    }
}
