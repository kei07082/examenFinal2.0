using System;
using System.Web.UI;

namespace Banco
{
    public partial class ErrorPagina : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.StatusCode = 500;
            Response.TrySkipIisCustomErrors = true;
        }
    }
}
