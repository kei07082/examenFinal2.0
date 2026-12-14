using System;

namespace Banco.CapaPresentacion
{
    public partial class AccesoDenegado : PaginaBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.StatusCode = 403;
            Response.TrySkipIisCustomErrors = true;
        }
    }
}
