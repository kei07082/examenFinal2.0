using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Web.Hosting;

public static class PruebasExamen
{
    static Anfitrion host; static int fallos = 0;
    static void Ok(bool c, string n, string extra = "") { Console.WriteLine((c ? "OK   " : "FALLA") + "  " + n + (c || extra == "" ? "" : "\n        " + extra)); if (!c) fallos++; }

    class Navegador
    {
        public string Cookie = ""; public Respuesta Ultima;
        public Respuesta Get(string p, string q = "") { Ultima = host.Procesar(p, q, Cookie, "GET", null); Gal(); return Ultima; }
        public Respuesta Post(string p, Dictionary<string,string> campos)
        {
            var sb = new System.Text.StringBuilder();
            foreach (Match m in Regex.Matches(Ultima.Cuerpo, "<input type=\"hidden\" name=\"(__[A-Z]+)\" id=\"[^\"]*\" value=\"([^\"]*)\""))
                sb.Append(m.Groups[1].Value + "=" + System.Web.HttpUtility.UrlEncode(System.Web.HttpUtility.HtmlDecode(m.Groups[2].Value)) + "&");
            foreach (var kv in campos) sb.Append(System.Web.HttpUtility.UrlEncode(kv.Key) + "=" + System.Web.HttpUtility.UrlEncode(kv.Value) + "&");
            Ultima = host.Procesar(p, "", Cookie, "POST", sb.ToString().TrimEnd('&')); Gal(); return Ultima;
        }
        void Gal() { var m = Regex.Match(Ultima.Encabezados, "ASP.NET_SessionId=([^;\n]*)"); if (m.Success) Cookie = "ASP.NET_SessionId=" + m.Groups[1].Value; }
        public string Pregunta() { var m = Regex.Match(Ultima.Cuerpo, "class=\"texto-pregunta\">([^<]*)<"); return m.Success ? m.Groups[1].Value : "(ninguna)"; }
        public int CantOpciones() { return Regex.Matches(Ultima.Cuerpo, "name=\"ctl00\\$cphContenido\\$rblOpciones\"").Count; }
        public string Marcada() { var m = Regex.Match(Ultima.Cuerpo, "value=\"(\\d+)\" checked=\"checked\"|checked=\"checked\"[^>]*value=\"(\\d+)\""); return m.Success ? m.Groups[1].Value + m.Groups[2].Value : ""; }
        public string Mensaje() { var m = Regex.Match(Ultima.Cuerpo, "alerta[^\"]*\"[^>]*>\\s*(.*?)\\s*</div>", RegexOptions.Singleline); return m.Success ? m.Groups[1].Value.Trim() : ""; }
    }

    const string P = "CapaPresentacion/Preguntas.aspx";
    static Dictionary<string,string> Boton(string id, string respuesta = null)
    {
        var d = new Dictionary<string,string> { { "ctl00$cphContenido$" + id, "x" } };
        if (respuesta != null) d["ctl00$cphContenido$rblOpciones"] = respuesta;
        return d;
    }

    public static void Main(string[] args)
    {
        host = (Anfitrion)ApplicationHost.CreateApplicationHost(typeof(Anfitrion), "/", args[0]);
        var ana = new Navegador(); var carlos = new Navegador();
        ana.Get("PruebaSesion.aspx", "rol=Estudiante&id=2");
        carlos.Get("PruebaSesion.aspx", "rol=Estudiante&id=3");

        Console.WriteLine("== Iniciar y navegar ==");
        ana.Get(P); ana.Post(P, Boton("btnIniciar"));
        Ok(ana.Pregunta() == "Pregunta 1" && ana.CantOpciones() == 2, "Ana inicia: Pregunta 1 con 2 opciones", ana.Pregunta() + " " + ana.CantOpciones() + " " + ana.Mensaje());
        Ok(ana.Ultima.Cuerpo.Contains("btnAnterior\" disabled") || Regex.IsMatch(ana.Ultima.Cuerpo, "btnAnterior\"[^>]*disabled"), "En la primera pregunta, Anterior está deshabilitado");
        ana.Post(P, Boton("btnSiguiente", "11"));
        Ok(ana.Pregunta() == "Pregunta 2" && ana.CantOpciones() == 3, "Siguiente: Pregunta 2 con 3 opciones (no asume 4)", ana.Pregunta() + " " + ana.CantOpciones());
        ana.Post(P, Boton("btnSiguiente", "21"));
        Ok(ana.Pregunta() == "Pregunta 3" && ana.CantOpciones() == 4, "Siguiente: Pregunta 3 con 4 opciones");
        Ok(!ana.Ultima.Cuerpo.Contains("btnSiguiente"), "En la última pregunta no hay botón Siguiente");

        Console.WriteLine("== Volver y cambiar respuestas ==");
        ana.Post(P, Boton("btnAnterior"));
        Ok(ana.Pregunta() == "Pregunta 2" && ana.Marcada() == "21", "Anterior: Pregunta 2 muestra la opción elegida antes (21)", ana.Marcada());
        ana.Post(P, Boton("btnAnterior", "22"));
        Ok(ana.Pregunta() == "Pregunta 1" && ana.Marcada() == "11", "Pregunta 1 conserva la opción 11");
        ana.Post(P, Boton("btnSiguiente", "11"));
        Ok(ana.Marcada() == "22", "Pregunta 2 ahora muestra la respuesta cambiada (22)", ana.Marcada());

        Console.WriteLine("== Navegar muchas veces no suma puntos ==");
        for (int k = 0; k < 5; k++) { ana.Post(P, Boton("btnAnterior", ana.Pregunta() == "Pregunta 2" ? "22" : "11")); ana.Post(P, Boton("btnSiguiente", ana.Pregunta() == "Pregunta 1" ? "11" : "22")); }
        Ok(ana.Pregunta() == "Pregunta 2" && ana.Marcada() == "22", "Tras ir y volver 5 veces, sigue en la Pregunta 2 con la opción 22");

        Console.WriteLine("== Segundo estudiante al mismo tiempo ==");
        carlos.Get(P); carlos.Post(P, Boton("btnIniciar"));
        Ok(carlos.Pregunta() == "Pregunta 1" && carlos.Marcada() == "", "Carlos inicia su propio examen sin ver las respuestas de Ana", carlos.Marcada());
        carlos.Post(P, Boton("btnSiguiente", "12"));
        carlos.Post(P, Boton("btnSiguiente", "23"));
        ana.Post(P, Boton("btnSiguiente", "22"));
        Ok(ana.Pregunta() == "Pregunta 3", "Ana sigue en su propio examen (Pregunta 3)");

        Console.WriteLine("== Finalizar ==");
        ana.Post(P, Boton("btnFinalizar", "34"));
        Ok(ana.Ultima.Cuerpo.Contains("Respondi") && ana.Ultima.Cuerpo.Contains("btnConfirmarFinalizar"), "Finalizar pide confirmación (respondió todas)", ana.Mensaje());
        ana.Post(P, Boton("btnConfirmarFinalizar"));
        string destino = Regex.Match(ana.Ultima.Encabezados, "Location: (.*)").Groups[1].Value.Trim();
        Ok(ana.Ultima.Estado == 302 && destino.Contains("Notafinal.aspx?id=1"), "Confirmar redirige al resultado del intento 1", ana.Ultima.Estado + " " + destino);
        ana.Get("CapaPresentacion/Notafinal.aspx", "id=1");
        Ok(Regex.IsMatch(ana.Ultima.Cuerpo, "lblNota\" class=\"valor ok\">100<"), "Ana: nota 100 (3 de 3), aunque navegó y cambió respuestas muchas veces", Regex.Match(ana.Ultima.Cuerpo, "lblNota[^<]*<").Value);
        Ok(ana.Ultima.Cuerpo.Contains(">Aprobado<") && Regex.IsMatch(ana.Ultima.Cuerpo, "lblCorrectas\"[^>]*>3<") && Regex.IsMatch(ana.Ultima.Cuerpo, "lblIncorrectas\"[^>]*>0<"), "Estado Aprobado, 3 correctas, 0 incorrectas");
        Ok(Regex.Matches(ana.Ultima.Cuerpo, "insignia insignia-ok['\"]>\\s*Correcta").Count == 3, "Detalle de respuestas: 3 filas correctas");

        carlos.Post(P, Boton("btnFinalizar"));
        Ok(carlos.Ultima.Cuerpo.Contains("<strong>1</strong> pregunta(s) sin responder"), "Carlos: avisa 1 pregunta sin responder");
        carlos.Post(P, Boton("btnConfirmarFinalizar"));
        carlos.Get("CapaPresentacion/Notafinal.aspx", "id=2");
        Ok(Regex.IsMatch(carlos.Ultima.Cuerpo, "lblNota\" class=\"valor mal\">0<") && carlos.Ultima.Cuerpo.Contains(">Reprobado<") && carlos.Ultima.Cuerpo.Contains("(sin responder)"), "Carlos: nota 0, Reprobado, muestra la pregunta sin responder");

        Console.WriteLine("== Seguridad de resultados e historial ==");
        carlos.Get("CapaPresentacion/Notafinal.aspx", "id=1");
        Ok(!carlos.Ultima.Cuerpo.Contains("lblNota") && carlos.Ultima.Cuerpo.Contains("No se encontr"), "Carlos NO puede ver el resultado de Ana (id=1)");
        carlos.Get("CapaPresentacion/MisIntentos.aspx");
        Ok(carlos.Ultima.Cuerpo.Contains("Notafinal.aspx?id=2") && !carlos.Ultima.Cuerpo.Contains("Notafinal.aspx?id=1"), "Historial de Carlos solo muestra su intento");
        var admin = new Navegador(); admin.Get("PruebaSesion.aspx", "rol=Administrador&id=1");
        admin.Get("CapaPresentacion/Admin/Intentos.aspx");
        Ok(admin.Ultima.Cuerpo.Contains("Notafinal.aspx?id=1") && admin.Ultima.Cuerpo.Contains("Notafinal.aspx?id=2"), "El administrador ve los intentos de todos");
        admin.Get("CapaPresentacion/Notafinal.aspx", "id=2");
        Ok(admin.Ultima.Cuerpo.Contains("lblNota"), "El administrador puede abrir el resultado de Carlos");

        Console.WriteLine("== Nuevo intento después de finalizar ==");
        ana.Get(P); ana.Post(P, Boton("btnIniciar"));
        Ok(ana.Pregunta() == "Pregunta 1" && ana.Marcada() == "", "Ana puede iniciar un intento nuevo, vacío");
        ana.Get("CapaPresentacion/MisIntentos.aspx");
        Ok(ana.Ultima.Cuerpo.Contains("Continuar") && ana.Ultima.Cuerpo.Contains("Notafinal.aspx?id=1"), "Historial: el intento anterior se conserva y el nuevo aparece 'Continuar'");

        Console.WriteLine("== Doble clic en 'Sí, finalizar' ==");
        ana.Get(P); ana.Post(P, Boton("btnIniciar"));
        ana.Post(P, Boton("btnFinalizar", "11"));
        Respuesta confirmacion = ana.Ultima;
        ana.Post(P, Boton("btnConfirmarFinalizar"));
        Ok(ana.Ultima.Estado == 302, "Primer envío: finaliza y redirige");
        ana.Ultima = confirmacion;
        ana.Post(P, Boton("btnConfirmarFinalizar"));
        Ok(ana.Ultima.Estado == 302 && ana.Ultima.Encabezados.Contains("Notafinal.aspx?id=3"), "Segundo envío del mismo formulario: no falla y va al mismo resultado", ana.Ultima.Estado + " " + ana.Mensaje());
        ana.Get("CapaPresentacion/Notafinal.aspx", "id=3");
        Ok(Regex.IsMatch(ana.Ultima.Cuerpo, "lblNota\" class=\"valor mal\">33.33<"), "Nota del intento 3 = 33.33 (1 de 3), guardada una sola vez", Regex.Match(ana.Ultima.Cuerpo, "lblNota[^<]*<").Value);
        ana.Get("CapaPresentacion/MisIntentos.aspx");
        Ok(Regex.Matches(ana.Ultima.Cuerpo, "Notafinal.aspx\\?id=").Count == 2, "Historial de Ana: 2 intentos finalizados, sin duplicados");

        Console.WriteLine(fallos == 0 ? "\nTODAS LAS PRUEBAS DEL MOTOR DEL EXAMEN PASARON" : "\nFALLAS: " + fallos);
    }
}
