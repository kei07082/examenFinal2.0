using System;
using System.IO;
using System.Text;
using System.Web;
using System.Web.Hosting;
using System.Collections.Generic;
using System.Text.RegularExpressions;

[Serializable] public class Respuesta { public int Estado; public string Encabezados = ""; public string Cuerpo = ""; }

public class Peticion : SimpleWorkerRequest
{
    string cookie, metodo; byte[] cuerpo;
    public int Estado = 200; public StringBuilder Enc = new StringBuilder();
    public Peticion(string pagina, string query, TextWriter salida, string cookie, string metodo, string cuerpo)
        : base(pagina, query, salida)
    { this.pag = pagina; this.cookie = cookie; this.metodo = metodo; this.cuerpo = cuerpo == null ? null : Encoding.UTF8.GetBytes(cuerpo); }
    string pag;
    public override string GetHttpVerbName() { return metodo; }
    public override string GetUriPath() { return "/" + pag; }
    public override string GetFilePath() { return "/" + pag; }
    public override string GetFilePathTranslated() { return System.IO.Path.Combine(HttpRuntime.AppDomainAppPath, pag.Replace('/', System.IO.Path.DirectorySeparatorChar)); }
    public override string GetPathInfo() { return ""; }
    public override string GetKnownRequestHeader(int i)
    {
        if (i == HeaderCookie) return cookie;
        if (cuerpo != null && i == HeaderContentType) return "application/x-www-form-urlencoded";
        if (cuerpo != null && i == HeaderContentLength) return cuerpo.Length.ToString();
        return base.GetKnownRequestHeader(i);
    }
    public override byte[] GetPreloadedEntityBody() { return cuerpo; }
    public override bool IsEntireEntityBodyIsPreloaded() { return cuerpo != null; }
    public override int ReadEntityBody(byte[] b, int n) { return 0; }
    public override void SendStatus(int code, string d) { Estado = code; base.SendStatus(code, d); }
    public override void SendKnownResponseHeader(int i, string v) { Enc.Append(GetKnownResponseHeaderName(i) + ": " + v + "\n"); base.SendKnownResponseHeader(i, v); }
    public override void SendUnknownResponseHeader(string n, string v) { Enc.Append(n + ": " + v + "\n"); base.SendUnknownResponseHeader(n, v); }
}

public class Anfitrion : MarshalByRefObject
{
    public Respuesta Procesar(string pagina, string query, string cookie, string metodo, string cuerpo)
    {
        StringWriter sw = new StringWriter();
        Peticion p = new Peticion(pagina, query, sw, cookie, metodo, cuerpo);
        HttpRuntime.ProcessRequest(p);
        return new Respuesta { Estado = p.Estado, Encabezados = p.Enc.ToString(), Cuerpo = sw.ToString() };
    }
}

public static class Programa
{
    static Anfitrion host; static string cookie = "";
    static int fallos = 0;
    static void Ok(bool c, string n, string extra = "") { Console.WriteLine((c ? "OK   " : "FALLA") + "  " + n + (c || extra == "" ? "" : "\n        " + extra)); if (!c) fallos++; }

    static Respuesta Get(string pagina, string query = "")
    {
        Respuesta r = host.Procesar(pagina, query, cookie, "GET", null);
        Galleta(r); return r;
    }
    static Respuesta Post(string pagina, string query, Respuesta anterior, Dictionary<string,string> campos)
    {
        var sb = new StringBuilder();
        foreach (Match m in Regex.Matches(anterior.Cuerpo, "<input type=\"hidden\" name=\"(__[A-Z]+)\" id=\"[^\"]*\" value=\"([^\"]*)\""))
            sb.Append(m.Groups[1].Value + "=" + HttpUtility.UrlEncode(HttpUtility.HtmlDecode(m.Groups[2].Value)) + "&");
        foreach (var kv in campos) sb.Append(HttpUtility.UrlEncode(kv.Key) + "=" + HttpUtility.UrlEncode(kv.Value) + "&");
        Respuesta r = host.Procesar(pagina, query, cookie, "POST", sb.ToString().TrimEnd('&'));
        Galleta(r); return r;
    }
    static void Galleta(Respuesta r)
    {
        Match m = Regex.Match(r.Encabezados, "ASP.NET_SessionId=([^;\n]*)");
        if (m.Success) cookie = m.Groups[1].Value == "" ? "" : "ASP.NET_SessionId=" + m.Groups[1].Value;
    }
    static string Ubicacion(Respuesta r) { Match m = Regex.Match(r.Encabezados, "Location: (.*)"); return m.Success ? m.Groups[1].Value.Trim() : ""; }
    static string Error(Respuesta r) { if (r.Estado == 500) { var m2 = Regex.Match(r.Cuerpo, "<pre>(.*?)</pre>", RegexOptions.Singleline); if (m2.Success) return "500 " + HttpUtility.HtmlDecode(m2.Groups[1].Value).Substring(0, Math.Min(1500, m2.Groups[1].Value.Length)); } Match m = Regex.Match(r.Cuerpo, "<title>(.*?)</title>", RegexOptions.Singleline); return r.Estado + " " + (m.Success ? m.Groups[1].Value.Trim() : r.Cuerpo.Substring(0, Math.Min(400, r.Cuerpo.Length))); }

    public static void Main(string[] args)
    {
        host = (Anfitrion)ApplicationHost.CreateApplicationHost(typeof(Anfitrion), "/", args[0]);

        if (args.Length > 1)
        {
            File.WriteAllText(args[1] + "/login.html", Get("Login.aspx").Cuerpo);
            Get("PruebaSesion.aspx", "rol=Administrador");
            File.WriteAllText(args[1] + "/inicio_admin.html", Get("CapaPresentacion/Inicio.aspx").Cuerpo);
            File.WriteAllText(args[1] + "/preguntas_admin.html", Get("CapaPresentacion/Admin/BancoPreguntas.aspx").Cuerpo);
            File.WriteAllText(args[1] + "/personas_admin.html", Get("CapaPresentacion/Admin/Personas.aspx").Cuerpo);
            cookie = ""; Get("PruebaSesion.aspx", "rol=Estudiante");
            File.WriteAllText(args[1] + "/examen_inicio.html", Get("CapaPresentacion/Preguntas.aspx").Cuerpo);
            return;
        }
        Console.WriteLine("== 1. Las páginas compilan y se muestran ==");
        var r = Get("Login.aspx");
        Ok(r.Estado == 200 && r.Cuerpo.Contains("Iniciar sesi") && r.Cuerpo.Contains("estilos.css"), "Login.aspx se muestra con la MasterPage y el CSS", Error(r));
        Ok(!r.Cuerpo.Contains("Cerrar sesión"), "Sin sesión, el menú no aparece");

        Console.WriteLine("== 2. Sin sesión, las páginas internas redirigen al login ==");
        string[] internas = { "CapaPresentacion/Inicio.aspx", "CapaPresentacion/Preguntas.aspx", "CapaPresentacion/MisIntentos.aspx",
            "CapaPresentacion/Notafinal.aspx", "CapaPresentacion/AccesoDenegado.aspx", "CapaPresentacion/Admin/Roles.aspx", "CapaPresentacion/Admin/Tipos.aspx",
            "CapaPresentacion/Admin/Personas.aspx", "CapaPresentacion/Admin/Usuarios.aspx", "CapaPresentacion/Admin/BancoPreguntas.aspx",
            "CapaPresentacion/Admin/Intentos.aspx" };
        foreach (string p in internas)
        {
            r = Get(p);
            Ok(r.Estado == 302 && Ubicacion(r).Contains("Login.aspx?ReturnUrl="), p + " -> login", Error(r) + " " + Ubicacion(r));
        }

        Console.WriteLine("== 3. Login sin base de datos muestra un mensaje claro (no un error técnico) ==");
        r = Get("Login.aspx");
        var post = Post("Login.aspx", "", r, new Dictionary<string,string> { {"ctl00$cphContenido$txtCorreo","ana.lopez@examenuh.edu"}, {"ctl00$cphContenido$txtClave","Estudiante123!"}, {"ctl00$cphContenido$btnIngresar","Ingresar"} });
        Ok(post.Estado == 200 && post.Cuerpo.Contains("No se pudo conectar con la base de datos"), "Mensaje de conexión seguro", Error(post) + " | " + Regex.Match(post.Cuerpo, "<main.*?</main>", RegexOptions.Singleline).Value.Substring(0, 300));
        Ok(!post.Cuerpo.Contains("SqlException") && !post.Cuerpo.Contains("Stack"), "No se muestra el detalle técnico");

        Console.WriteLine("== 4. Sesión de ESTUDIANTE: no puede abrir páginas de administración ==");
        cookie = "";
        r = Get("PruebaSesion.aspx", "rol=Estudiante");
        Ok(r.Cuerpo.Contains("SESION-OK") && cookie != "", "Sesión de estudiante creada (página solo de prueba)", Error(r));
        r = Get("CapaPresentacion/Inicio.aspx");
        Ok(r.Estado == 200 && r.Cuerpo.Contains("Mis intentos") && !r.Cuerpo.Contains("Admin/Roles.aspx"), "Inicio: menú de estudiante, sin enlaces de administración", Error(r));
        foreach (string p in new[] { "Roles", "Tipos", "Personas", "Usuarios", "BancoPreguntas", "Intentos" })
        {
            r = Get("CapaPresentacion/Admin/" + p + ".aspx");
            Ok(r.Estado == 302 && Ubicacion(r).Contains("AccesoDenegado.aspx"), "Estudiante escribe Admin/" + p + ".aspx -> acceso denegado", Error(r) + " " + Ubicacion(r));
        }
        r = Get("CapaPresentacion/AccesoDenegado.aspx");
        Ok(r.Estado == 403 && r.Cuerpo.Contains("Acceso denegado"), "AccesoDenegado responde 403", Error(r));
        r = Get("CapaPresentacion/Preguntas.aspx");
        Ok(r.Estado == 200 && r.Cuerpo.Contains("Iniciar o continuar examen"), "Estudiante sí abre el examen", Error(r));
        r = Get("CapaPresentacion/Notafinal.aspx", "id=abc");
        Ok(r.Estado == 200 && r.Cuerpo.Contains("No se indic"), "Notafinal con id inválido muestra mensaje", Error(r));

        Console.WriteLine("== 5. Cierre de sesión ==");
        r = Get("Logout.aspx");
        Ok(r.Estado == 302 && Ubicacion(r).Contains("Login.aspx?salir=1"), "Logout redirige al login", Error(r));
        r = Get("CapaPresentacion/Inicio.aspx");
        Ok(r.Estado == 302 && Ubicacion(r).Contains("Login.aspx"), "Después de cerrar sesión, Inicio vuelve a pedir login", Error(r) + " " + Ubicacion(r));

        Console.WriteLine("== 6. Sesión de ADMINISTRADOR ==");
        cookie = "";
        r = Get("PruebaSesion.aspx", "rol=Administrador");
        r = Get("CapaPresentacion/Inicio.aspx");
        Ok(r.Estado == 200 && r.Cuerpo.Contains("Admin/Roles.aspx") && !r.Cuerpo.Contains("MisIntentos.aspx\">Mis intentos"), "Inicio: menú de administrador", Error(r));
        foreach (string p in new[] { "Roles", "Tipos", "Personas", "Usuarios", "BancoPreguntas", "Intentos" })
        {
            r = Get("CapaPresentacion/Admin/" + p + ".aspx");
            Ok(r.Estado == 200 && r.Cuerpo.Contains("No se pudo conectar con la base de datos"), "Admin abre Admin/" + p + ".aspx (sin BD muestra mensaje claro)", Error(r));
        }
        r = Get("CapaPresentacion/Preguntas.aspx");
        Ok(r.Estado == 302 && Ubicacion(r).Contains("AccesoDenegado.aspx"), "El administrador no puede rendir el examen", Error(r) + " " + Ubicacion(r));
        r = Get("CapaPresentacion/Admin/BancoPreguntas.aspx");
        Ok(Regex.Matches(r.Cuerpo, "name=\"opcionCorrecta\"").Count == 4, "Formulario de pregunta nueva muestra 4 opciones con radio de correcta");

        Console.WriteLine("== 7. Validaciones del lado del servidor (sin JavaScript) ==");
        var form = Post("CapaPresentacion/Admin/Roles.aspx", "", r = Get("CapaPresentacion/Admin/Roles.aspx"), new Dictionary<string,string> { {"ctl00$cphContenido$txtNombre",""}, {"ctl00$cphContenido$btnGuardar","Guardar"} });
        Ok(form.Estado == 200 && form.Cuerpo.Contains("Escriba el nombre del rol.") , "Rol sin nombre: el validador lo rechaza en el servidor", Error(form));
        r = Get("CapaPresentacion/Admin/Personas.aspx");
        form = Post("CapaPresentacion/Admin/Personas.aspx", "", r, new Dictionary<string,string> { {"ctl00$cphContenido$txtNombres","Ana"}, {"ctl00$cphContenido$txtApellidos","L"}, {"ctl00$cphContenido$txtCorreo","no-es-correo"}, {"ctl00$cphContenido$ddlTipo","0"}, {"ctl00$cphContenido$btnGuardar","Guardar"} });
        if (form.Estado == 500) Console.WriteLine(Regex.Replace(form.Cuerpo, "<[^>]+>", " ").Substring(0, 2500));
        Ok(form.Cuerpo.Contains("El correo no tiene un formato v") && form.Cuerpo.Contains("Seleccione el tipo."), "Persona con correo inválido y sin tipo: rechazada", Error(form));

        Console.WriteLine(fallos == 0 ? "\nTODAS LAS PRUEBAS DE PÁGINAS PASARON" : "\nFALLAS: " + fallos);
    }
}
