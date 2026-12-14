using System; using System.IO; using System.Text; using System.Web; using System.Web.Hosting;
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
