using System;
using System.Web;
using System.Web.UI;

namespace Banco
{
    public partial class Logout : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();

            HttpCookie cookie = new HttpCookie("ASP.NET_SessionId", string.Empty);
            cookie.Expires = DateTime.Now.AddYears(-1);
            cookie.HttpOnly = true;
            Response.Cookies.Add(cookie);

            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            Response.Redirect("~/Login.aspx?salir=1", false);
        }
    }
}
