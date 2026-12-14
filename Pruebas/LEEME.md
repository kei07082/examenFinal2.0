# Pruebas automáticas

Estos programas **no forman parte del sitio web** ni del proyecto `Banco.csproj`. Se usaron para probar el
sistema en Linux con Mono (sin Visual Studio ni SQL Server). Los resultados están en `docs/Pruebas.md`.

| Archivo | Qué prueba |
|---|---|
| `PruebasLogica.cs` | Contraseñas (hash PBKDF2, comparación con los hashes de `ExamenDB.sql`) y cálculo de la nota. |
| `HostPruebas.cs` | Ejecuta las páginas ASPX reales dentro de ASP.NET: login, redirecciones, permisos por rol, cierre de sesión, validaciones. |
| `PruebasExamen.cs` + `Comun.cs` | Motor del examen de punta a punta con dos estudiantes a la vez. |
| `IntentoDatosFalso.cs` | Versión **en memoria** de `CapaDatos/IntentoDatos.cs` que imita los procedimientos `pa_Intento_*`. Solo se usa en la prueba del motor, porque no había SQL Server. |
| `PruebaSesion.aspx.txt` | Página auxiliar que simula un inicio de sesión. **Nunca debe copiarse al sitio real.** |

Cómo se ejecutaron (Linux con Mono):

```bash
# 1. Lógica
mcs -target:library -out:Banco.dll -r:System.Web.dll -r:System.Data.dll -r:System.Configuration.dll <archivos .cs del proyecto>
mcs -out:PruebasLogica.exe -r:Banco.dll PruebasLogica.cs && mono PruebasLogica.exe

# 2. Páginas: copia del sitio con Banco.dll en bin/ y PruebaSesion.aspx en la raíz
mcs -out:HostPruebas.exe -r:System.Web.dll HostPruebas.cs
mono HostPruebas.exe /ruta/a/la/copia/del/sitio

# 3. Motor del examen: igual que 2, pero compilando Banco.dll con IntentoDatosFalso.cs en lugar de IntentoDatos.cs
mcs -out:PruebasExamen.exe -r:System.Web.dll Comun.cs PruebasExamen.cs
mono PruebasExamen.exe /ruta/a/la/copia/del/sitio
```
