# Informe de pruebas — ExamenUH

**Fecha:** 13 de diciembre de 2026 · **Versión probada:** la del repositorio en esta entrega.

## Cómo se probó

En el entorno de desarrollo **no había Visual Studio ni SQL Server**. Se probó así:

1. **Compilación** de todo el C# del proyecto (63 archivos: clases, code-behind y designer) con el
   compilador de Mono, compatible con C# para .NET Framework.
2. **Pruebas de lógica**: un programa que llama directamente a `Seguridad` y `ExamenLogica`.
3. **Pruebas de páginas**: un programa que ejecuta las páginas `.aspx` reales dentro del motor de ASP.NET de
   Mono, con sesiones y cookies, y revisa la respuesta (código HTTP, redirecciones, HTML). Sin base de datos:
   la conexión falla a propósito.
4. **Prueba del motor del examen**: igual que la 3, pero reemplazando **solo** `CapaDatos/IntentoDatos.cs`
   por una versión en memoria (`Pruebas/IntentoDatosFalso.cs`) que aplica las mismas reglas que los
   procedimientos `pa_Intento_*`. Las páginas y la capa lógica son las reales.
5. **Coherencia C#–SQL**: un script compara cada procedimiento que llama el C# con su definición en
   `ExamenDB.sql` (nombre y parámetros).

Una prueba solo se marca como aprobada si se ejecutó y dio el resultado esperado. Lo que no se pudo comprobar
está en la sección **"Pendientes de comprobar"**.

## Resumen

| Conjunto | Total | Aprobadas | Fallas |
|---|---|---|---|
| Compilación | 1 | 1 | 0 |
| Lógica (contraseñas y nota) | 14 | 14 | 0 |
| Páginas, sesión, permisos y validaciones | 39 | 39 | 0 |
| Motor del examen (dos estudiantes) | 28 | 28 | 0 |
| Procedimientos C# frente a SQL (nombre y parámetros) | 38 | 38 | 0 |

## 1. Lógica: contraseñas y cálculo de la nota

| # | Prueba | Resultado |
|---|---|---|
| 1 | Hash admin del script = C# | ✅ Aprobada |
| 2 | Hash Ana del script = C# | ✅ Aprobada |
| 3 | Contraseña incorrecta rechazada | ✅ Aprobada |
| 4 | Misma clave -> hash distinto (sal aleatoria) | ✅ Aprobada |
| 5 | Hash nuevo se verifica | ✅ Aprobada |
| 6 | Clave corta rechazada | ✅ Aprobada |
| 7 | Confirmación distinta rechazada | ✅ Aprobada |
| 8 | 2 de 4 = 50, reprobado; sin responder = incorrecta | ✅ Aprobada |
| 9 | 7 de 10 = 70, aprobado (nota mínima incluida) | ✅ Aprobada |
| 10 | 2 de 3 = 66.67, reprobado | ✅ Aprobada |
| 11 | Todo correcto = 100 | ✅ Aprobada |
| 12 | Nada respondido = 0 | ✅ Aprobada |
| 13 | Cambiar la respuesta varias veces cuenta una sola vez | ✅ Aprobada |
| 14 | Lista vacía no divide entre cero | ✅ Aprobada |

## 2. Páginas, login, permisos, cierre de sesión y validaciones

| # | Grupo | Prueba | Resultado |
|---|---|---|---|
| 1 | 1. Las páginas compilan y se muestran | Login.aspx se muestra con la MasterPage y el CSS | ✅ Aprobada |
| 2 | 1. Las páginas compilan y se muestran | Sin sesión, el menú no aparece | ✅ Aprobada |
| 3 | 2. Sin sesión, las páginas internas redirigen al login | CapaPresentacion/Inicio.aspx -> login | ✅ Aprobada |
| 4 | 2. Sin sesión, las páginas internas redirigen al login | CapaPresentacion/Preguntas.aspx -> login | ✅ Aprobada |
| 5 | 2. Sin sesión, las páginas internas redirigen al login | CapaPresentacion/MisIntentos.aspx -> login | ✅ Aprobada |
| 6 | 2. Sin sesión, las páginas internas redirigen al login | CapaPresentacion/Notafinal.aspx -> login | ✅ Aprobada |
| 7 | 2. Sin sesión, las páginas internas redirigen al login | CapaPresentacion/AccesoDenegado.aspx -> login | ✅ Aprobada |
| 8 | 2. Sin sesión, las páginas internas redirigen al login | CapaPresentacion/Admin/Roles.aspx -> login | ✅ Aprobada |
| 9 | 2. Sin sesión, las páginas internas redirigen al login | CapaPresentacion/Admin/Tipos.aspx -> login | ✅ Aprobada |
| 10 | 2. Sin sesión, las páginas internas redirigen al login | CapaPresentacion/Admin/Personas.aspx -> login | ✅ Aprobada |
| 11 | 2. Sin sesión, las páginas internas redirigen al login | CapaPresentacion/Admin/Usuarios.aspx -> login | ✅ Aprobada |
| 12 | 2. Sin sesión, las páginas internas redirigen al login | CapaPresentacion/Admin/BancoPreguntas.aspx -> login | ✅ Aprobada |
| 13 | 2. Sin sesión, las páginas internas redirigen al login | CapaPresentacion/Admin/Intentos.aspx -> login | ✅ Aprobada |
| 14 | 3. Login sin base de datos muestra un mensaje claro (no un error técnico) | Mensaje de conexión seguro | ✅ Aprobada |
| 15 | 3. Login sin base de datos muestra un mensaje claro (no un error técnico) | No se muestra el detalle técnico | ✅ Aprobada |
| 16 | 4. Sesión de ESTUDIANTE: no puede abrir páginas de administración | Sesión de estudiante creada (página solo de prueba) | ✅ Aprobada |
| 17 | 4. Sesión de ESTUDIANTE: no puede abrir páginas de administración | Inicio: menú de estudiante, sin enlaces de administración | ✅ Aprobada |
| 18 | 4. Sesión de ESTUDIANTE: no puede abrir páginas de administración | Estudiante escribe Admin/Roles.aspx -> acceso denegado | ✅ Aprobada |
| 19 | 4. Sesión de ESTUDIANTE: no puede abrir páginas de administración | Estudiante escribe Admin/Tipos.aspx -> acceso denegado | ✅ Aprobada |
| 20 | 4. Sesión de ESTUDIANTE: no puede abrir páginas de administración | Estudiante escribe Admin/Personas.aspx -> acceso denegado | ✅ Aprobada |
| 21 | 4. Sesión de ESTUDIANTE: no puede abrir páginas de administración | Estudiante escribe Admin/Usuarios.aspx -> acceso denegado | ✅ Aprobada |
| 22 | 4. Sesión de ESTUDIANTE: no puede abrir páginas de administración | Estudiante escribe Admin/BancoPreguntas.aspx -> acceso denegado | ✅ Aprobada |
| 23 | 4. Sesión de ESTUDIANTE: no puede abrir páginas de administración | Estudiante escribe Admin/Intentos.aspx -> acceso denegado | ✅ Aprobada |
| 24 | 4. Sesión de ESTUDIANTE: no puede abrir páginas de administración | AccesoDenegado responde 403 | ✅ Aprobada |
| 25 | 4. Sesión de ESTUDIANTE: no puede abrir páginas de administración | Estudiante sí abre el examen | ✅ Aprobada |
| 26 | 4. Sesión de ESTUDIANTE: no puede abrir páginas de administración | Notafinal con id inválido muestra mensaje | ✅ Aprobada |
| 27 | 5. Cierre de sesión | Logout redirige al login | ✅ Aprobada |
| 28 | 5. Cierre de sesión | Después de cerrar sesión, Inicio vuelve a pedir login | ✅ Aprobada |
| 29 | 6. Sesión de ADMINISTRADOR | Inicio: menú de administrador | ✅ Aprobada |
| 30 | 6. Sesión de ADMINISTRADOR | Admin abre Admin/Roles.aspx (sin BD muestra mensaje claro) | ✅ Aprobada |
| 31 | 6. Sesión de ADMINISTRADOR | Admin abre Admin/Tipos.aspx (sin BD muestra mensaje claro) | ✅ Aprobada |
| 32 | 6. Sesión de ADMINISTRADOR | Admin abre Admin/Personas.aspx (sin BD muestra mensaje claro) | ✅ Aprobada |
| 33 | 6. Sesión de ADMINISTRADOR | Admin abre Admin/Usuarios.aspx (sin BD muestra mensaje claro) | ✅ Aprobada |
| 34 | 6. Sesión de ADMINISTRADOR | Admin abre Admin/BancoPreguntas.aspx (sin BD muestra mensaje claro) | ✅ Aprobada |
| 35 | 6. Sesión de ADMINISTRADOR | Admin abre Admin/Intentos.aspx (sin BD muestra mensaje claro) | ✅ Aprobada |
| 36 | 6. Sesión de ADMINISTRADOR | El administrador no puede rendir el examen | ✅ Aprobada |
| 37 | 6. Sesión de ADMINISTRADOR | Formulario de pregunta nueva muestra 4 opciones con radio de correcta | ✅ Aprobada |
| 38 | 7. Validaciones del lado del servidor (sin JavaScript) | Rol sin nombre: el validador lo rechaza en el servidor | ✅ Aprobada |
| 39 | 7. Validaciones del lado del servidor (sin JavaScript) | Persona con correo inválido y sin tipo: rechazada | ✅ Aprobada |

## 3. Motor del examen de punta a punta

Banco de prueba: pregunta 1 (2 opciones), pregunta 2 (3 opciones), pregunta 3 (4 opciones). Ana y Carlos
hacen el examen al mismo tiempo, cada uno con su propia sesión.

| # | Grupo | Prueba | Resultado |
|---|---|---|---|
| 1 | Iniciar y navegar | Ana inicia: Pregunta 1 con 2 opciones | ✅ Aprobada |
| 2 | Iniciar y navegar | En la primera pregunta, Anterior está deshabilitado | ✅ Aprobada |
| 3 | Iniciar y navegar | Siguiente: Pregunta 2 con 3 opciones (no asume 4) | ✅ Aprobada |
| 4 | Iniciar y navegar | Siguiente: Pregunta 3 con 4 opciones | ✅ Aprobada |
| 5 | Iniciar y navegar | En la última pregunta no hay botón Siguiente | ✅ Aprobada |
| 6 | Volver y cambiar respuestas | Anterior: Pregunta 2 muestra la opción elegida antes (21) | ✅ Aprobada |
| 7 | Volver y cambiar respuestas | Pregunta 1 conserva la opción 11 | ✅ Aprobada |
| 8 | Volver y cambiar respuestas | Pregunta 2 ahora muestra la respuesta cambiada (22) | ✅ Aprobada |
| 9 | Navegar muchas veces no suma puntos | Tras ir y volver 5 veces, sigue en la Pregunta 2 con la opción 22 | ✅ Aprobada |
| 10 | Segundo estudiante al mismo tiempo | Carlos inicia su propio examen sin ver las respuestas de Ana | ✅ Aprobada |
| 11 | Segundo estudiante al mismo tiempo | Ana sigue en su propio examen (Pregunta 3) | ✅ Aprobada |
| 12 | Finalizar | Finalizar pide confirmación (respondió todas) | ✅ Aprobada |
| 13 | Finalizar | Confirmar redirige al resultado del intento 1 | ✅ Aprobada |
| 14 | Finalizar | Ana: nota 100 (3 de 3), aunque navegó y cambió respuestas muchas veces | ✅ Aprobada |
| 15 | Finalizar | Estado Aprobado, 3 correctas, 0 incorrectas | ✅ Aprobada |
| 16 | Finalizar | Detalle de respuestas: 3 filas correctas | ✅ Aprobada |
| 17 | Finalizar | Carlos: avisa 1 pregunta sin responder | ✅ Aprobada |
| 18 | Finalizar | Carlos: nota 0, Reprobado, muestra la pregunta sin responder | ✅ Aprobada |
| 19 | Seguridad de resultados e historial | Carlos NO puede ver el resultado de Ana (id=1) | ✅ Aprobada |
| 20 | Seguridad de resultados e historial | Historial de Carlos solo muestra su intento | ✅ Aprobada |
| 21 | Seguridad de resultados e historial | El administrador ve los intentos de todos | ✅ Aprobada |
| 22 | Seguridad de resultados e historial | El administrador puede abrir el resultado de Carlos | ✅ Aprobada |
| 23 | Nuevo intento después de finalizar | Ana puede iniciar un intento nuevo, vacío | ✅ Aprobada |
| 24 | Nuevo intento después de finalizar | Historial: el intento anterior se conserva y el nuevo aparece 'Continuar' | ✅ Aprobada |
| 25 | Doble clic en 'Sí, finalizar' | Primer envío: finaliza y redirige | ✅ Aprobada |
| 26 | Doble clic en 'Sí, finalizar' | Segundo envío del mismo formulario: no falla y va al mismo resultado | ✅ Aprobada |
| 27 | Doble clic en 'Sí, finalizar' | Nota del intento 3 = 33.33 (1 de 3), guardada una sola vez | ✅ Aprobada |
| 28 | Doble clic en 'Sí, finalizar' | Historial de Ana: 2 intentos finalizados, sin duplicados | ✅ Aprobada |

## 4. Coherencia entre el C# y ExamenDB.sql

Se revisaron automáticamente los **38 procedimientos** que llama la capa de datos:
- todos existen en `ExamenDB.sql`;
- ningún procedimiento del script queda sin usar;
- los parámetros que envía el C# coinciden con los que declara cada procedimiento: **0 diferencias**.

## 5. Errores encontrados durante las pruebas (y corregidos)

| # | Dónde | Error | Corrección |
|---|---|---|---|
| 1 | `CapaPresentacion/PaginaBase.cs` | Error de compilación: dentro de una página, `Trace` es `Page.Trace` (otra clase) y no tiene `TraceError`. | Se usa `System.Diagnostics.Trace.TraceError`. |
| 2 | `CapaDatos/AccesoDatos.cs` | Si SQL Server no responde, algunos errores de conexión no se reconocían y el usuario veía "error inesperado". | Se reconoce cualquier error de conexión (gravedad 20 o más, o números 2, 26, 40, 53, 4060, 18456…), y se muestra "No se pudo conectar con la base de datos…". |
| 3 | `Admin/Personas.aspx.cs`, `Admin/Usuarios.aspx.cs` | Si la lista de tipos o roles no cargaba, faltaba la opción "-- Seleccione --" y el formulario daba error 500. | La opción vacía se agrega antes de cargar la lista. |
| 4 | Todos los `.aspx`, `.cs` y `.config` | Los archivos estaban en UTF-8 sin BOM; en algunos equipos las tildes se ven mal. | Se guardaron con BOM y se agregó `<globalization fileEncoding="utf-8" …>` en `Web.config`. |
| 5 | `css/estilos.css` | El campo de correo no tomaba el estilo en algunos navegadores o servidores. | El estilo ahora se aplica a cualquier campo de texto. |
| 6 | `ExamenDB.sql` | Existía `pa_Respuesta_Eliminar`, que ninguna pantalla usaba. | Se eliminó: las opciones se quitan con `pa_Pregunta_Guardar`, junto con su pregunta. |

## 6. Pendientes de comprobar (requieren Visual Studio y SQL Server)

Estas pruebas **no se pudieron ejecutar** aquí. Deben hacerse en el equipo con SQL Server antes de la entrega:

| # | Prueba | Cómo | Resultado esperado |
|---|---|---|---|
| P1 | Ejecutar `ExamenDB.sql` | SSMS → abrir → F5 | Mensaje `ExamenDB creada correctamente.` sin errores |
| P2 | Volver a ejecutar el script | F5 otra vez | Sin errores y sin datos duplicados |
| P3 | Compilar en Visual Studio | Restaurar NuGet → Recompilar | 0 errores |
| P4 | Login correcto | admin@examenuh.edu / Admin123! | Entra a Inicio con menú de administrador |
| P5 | Login incorrecto | contraseña equivocada | "Correo o contraseña incorrectos." |
| P6 | CRUD Roles | crear, editar, eliminar un rol nuevo; intentar eliminar "Estudiante" | Funciona; "Estudiante" no se puede eliminar |
| P7 | CRUD Tipos | crear, editar, eliminar; intentar eliminar "Estudiante" (tiene personas) | Mensaje de dependencia |
| P8 | CRUD Personas | crear con un correo repetido | "Ya existe una persona registrada con ese correo…" |
| P9 | CRUD Usuarios | crear un usuario para una persona nueva, editarlo (rol, activo, contraseña) y eliminarlo | Funciona; no se puede eliminar un usuario con intentos |
| P10 | Preguntas | crear una pregunta con 3 opciones sin marcar correcta | "Debe marcar exactamente una respuesta correcta." |
| P11 | Preguntas | crearla bien, editarla, quitar una opción, eliminarla | Funciona |
| P12 | Examen | Ana hace el examen completo, navega, cambia respuestas y finaliza | Nota correcta y resultado guardado |
| P13 | Dos estudiantes | Ana en Chrome y Carlos en otro navegador (o en ventana privada) al mismo tiempo | Cada uno ve y guarda solo lo suyo |
| P14 | Historial | Ana → Mis intentos; admin → Intentos | Ana ve solo los suyos; el administrador ve todos |
| P15 | Eliminar pregunta usada | eliminar una pregunta que ya salió en un examen | Mensaje: no se puede, se puede desactivar |
