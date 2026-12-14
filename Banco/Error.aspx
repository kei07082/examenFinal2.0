<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Error.aspx.cs" Inherits="Banco.ErrorPagina" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Error - ExamenUH</title>
    <link rel="stylesheet" href="~/css/estilos.css" runat="server" />
</head>
<body>
    <main class="contenido">
        <div class="tarjeta login-contenedor">
            <h1>Ocurrió un problema</h1>
            <p>No se pudo completar la solicitud. Intente de nuevo en unos momentos.</p>
            <a class="btn btn-primario" runat="server" href="~/CapaPresentacion/Inicio.aspx">Volver al inicio</a>
        </div>
    </main>
</body>
</html>
