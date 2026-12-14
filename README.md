# ExamenFinalProgra2 — ExamenUH
# ARROYO MORA KEITTY JOHANNA
# Entrega Lunes 14 de diciembre

Sistema web de exámenes hecho en **C#, ASP.NET Web Forms y .NET Framework 4.7.2**, con **SQL Server**
y **arquitectura en capas**. Los estudiantes realizan un examen de opción múltiple, y el sistema calcula la nota
(de 0 a 100) y guarda cada intento. El administrador gestiona roles, tipos de persona, personas, usuarios,
preguntas y respuestas.

El proyecto se construyó a partir del código original `Banco-master`, que se conserva sin cambios en la carpeta
[`ORIGINAL/`](ORIGINAL/).

---

## Contenido

1. [Requisitos](#1-requisitos)
2. [Cómo ejecutar el proyecto](#2-cómo-ejecutar-el-proyecto)
3. [Usuarios de prueba](#3-usuarios-de-prueba)
4. [Arquitectura](#4-arquitectura)
5. [Estructura de carpetas](#5-estructura-de-carpetas)
6. [Base de datos](#6-base-de-datos)
7. [Seguridad](#7-seguridad)
8. [Motor del examen](#8-motor-del-examen)
9. [Cinco decisiones de diseño](#9-cinco-decisiones-de-diseño)
10. [Pruebas](#10-pruebas)
11. [Problemas pendientes y limitaciones](#11-problemas-pendientes-y-limitaciones)
12. [Uso de inteligencia artificial](#12-uso-de-inteligencia-artificial)
13. [Guía para la defensa](#13-guía-para-la-defensa)

---

## 1. Requisitos

| Programa | Versión |
|---|---|
| Visual Studio | 2022 (17.13 o superior para abrir `Banco.slnx`), con la carga de trabajo **"Desarrollo de ASP.NET y web"** |
| .NET Framework | 4.7.2 (Developer Pack) |
| SQL Server | 2012 o superior (Express sirve) |
| SQL Server Management Studio (SSMS) | cualquier versión reciente |

## 2. Cómo ejecutar el proyecto

### Paso 1 — Crear la base de datos en SSMS

1. Abra **SQL Server Management Studio** y conéctese a su servidor (por ejemplo `.` o `.\SQLEXPRESS`).
2. Menú **Archivo → Abrir → Archivo…** y elija **`ExamenDB.sql`**, que está en la raíz del repositorio.
3. Pulse **Ejecutar** (o **F5**). No hace falta seleccionar nada: el script se ejecuta completo.
4. En la pestaña **Mensajes** debe aparecer al final: `ExamenDB creada correctamente.`

El script se puede volver a ejecutar sin perder datos: solo crea lo que falta y actualiza los procedimientos.

### Paso 2 — Comprobar la base de datos

Abra una consulta nueva y ejecute, una por una:

```sql
USE ExamenDB;

-- 1) Deben aparecer 8 tablas
SELECT name FROM sys.tables ORDER BY name;

-- 2) Deben aparecer 38 procedimientos
SELECT COUNT(*) AS Procedimientos FROM sys.procedures WHERE name LIKE 'pa[_]%';

-- 3) Datos de ejemplo: 2 roles, 3 tipos, 3 usuarios, 10 preguntas
EXEC pa_Rol_Listar;
EXEC pa_Tipo_Listar;
EXEC pa_Usuario_Listar;
EXEC pa_Pregunta_Listar;

-- 4) Ver la contraseña guardada: debe ser un hash (0x...), nunca el texto
SELECT IdUsuario, ClaveHash, ClaveSal, Iteraciones FROM Usuario;

-- 5) Probar el motor del examen desde SQL (usuario 2 = Ana)
EXEC pa_Intento_Iniciar @IdUsuario = 2;                 -- devuelve el IdIntento
EXEC pa_Intento_ObtenerPreguntas @IdIntento = 1, @IdUsuario = 2;
EXEC pa_Intento_ObtenerPreguntas @IdIntento = 1, @IdUsuario = 3;   -- otro usuario: 0 filas

-- 6) Comprobar la regla de "una sola respuesta correcta" (debe dar ERROR)
UPDATE Respuesta SET EsCorrecta = 1 WHERE IdPregunta = 1;
```

> Si ejecutó el punto 5, ese intento queda **en curso**. Es normal: Ana lo verá como "Continuar" en la aplicación.

### Paso 3 — Abrir y ejecutar en Visual Studio

1. Abra **`Banco.slnx`** con Visual Studio.
2. Si el nombre de su servidor no es `.`, abra **`Banco/Web.config`** y cambie `Data Source`:
   ```xml
   <add name="conexion" connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=ExamenDB;Integrated Security=True" ... />
   ```
3. Clic derecho en la solución → **Restaurar paquetes NuGet**. Visual Studio descarga el compilador Roslyn del proyecto.
4. **Compilar → Recompilar solución**: no debe haber errores.
5. Pulse **F5**. Se abre **Login.aspx**.

## 3. Usuarios de prueba

| Correo | Contraseña | Rol |
|---|---|---|
| admin@examenuh.edu | `Admin123!` | Administrador |
| ana.lopez@examenuh.edu | `Estudiante123!` | Estudiante |
| carlos.perez@examenuh.edu | `Estudiante123!` | Estudiante |

> Son contraseñas de demostración. En un sistema real deben cambiarse desde **Usuarios → Editar → Nueva contraseña**.

---

## 4. Arquitectura

![Diagrama de arquitectura](docs/arquitectura.png)

```mermaid
flowchart TD
    N[Navegador] --> P[Capa de presentación<br/>ASPX, MasterPage, CSS]
    P --> L[Capa lógica<br/>reglas, validaciones, nota]
    L --> D[Capa de datos<br/>procedimientos almacenados]
    D --> S[(SQL Server<br/>ExamenDB)]
    E[Entidades<br/>clases de datos] -.-> P
    E -.-> L
    E -.-> D
```

| Capa | Hace | No hace |
|---|---|---|
| **Presentación** (`*.aspx`, `Site.Master`, `css/`) | Muestra datos, recoge lo que escribe el usuario, muestra mensajes, controla la navegación y comprueba la sesión y el rol | No abre conexiones, no ejecuta SQL, no calcula notas |
| **Lógica** (`CapaLogica/`) | Valida datos, aplica reglas (una sola respuesta correcta, correo válido, contraseña segura…), calcula la nota y controla los intentos | No sabe de botones ni de HTML |
| **Datos** (`CapaDatos/`) | Abre la conexión, ejecuta procedimientos almacenados con parámetros y convierte filas en entidades | No toma decisiones del negocio |
| **Entidades** (`Entidades/`) | Clases simples que representan las tablas (Rol, Persona, Intento…) | No tienen lógica ni SQL |

**Regla de dependencias:** cada capa solo llama a la de abajo. Las páginas usan `CapaLogica`, nunca
`CapaDatos`. `CapaLogica` usa `CapaDatos`. Las tres usan `Entidades`.

**Ejemplo: qué pasa al pulsar "Sí, finalizar":**
1. `Preguntas.aspx.cs` llama a `ExamenLogica.Finalizar(idIntento, usuario)`.
2. `ExamenLogica` pide a `IntentoDatos.ObtenerClaveCalificacion` las respuestas guardadas y las correctas.
3. `ExamenLogica.Calcular(...)` cuenta los aciertos y calcula `nota = correctas × 100 / total`.
4. `IntentoDatos.Finalizar` ejecuta `pa_Intento_Finalizar`, que guarda la nota en una transacción.
5. La página redirige a `Notafinal.aspx?id=...`.

## 5. Estructura de carpetas

```
ExamenFinalProgra2/
├── ExamenDB.sql                  Script único de la base de datos
├── README.md                     Este documento
├── Hallazgos.pdf                 Problemas encontrados y sus correcciones
├── Banco.slnx                    Solución de Visual Studio
├── docs/                         Diagrama, capturas e informe de pruebas
├── Pruebas/                      Programas de prueba automática (ver docs/Pruebas.md)
├── ORIGINAL/                     Código original recibido (sin cambios)
└── Banco/                        Proyecto web
    ├── Web.config                Conexión, sesión, nota mínima (NotaAprobacion = 70)
    ├── Site.Master               Página maestra: encabezado, menú según rol, mensajes
    ├── css/estilos.css           Hoja de estilos única (adaptable a celulares)
    ├── Login.aspx                Inicio de sesión
    ├── Logout.aspx               Cierre de sesión
    ├── Error.aspx                Página de error genérica
    ├── Entidades/                Clases que representan los datos
    ├── CapaDatos/                Conexión y llamadas a procedimientos almacenados
    ├── CapaLogica/               Reglas del negocio, validaciones y cálculo de notas
    └── CapaPresentacion/         Páginas internas
        ├── PaginaBase.cs         Seguridad: exige sesión y rol en el servidor
        ├── Inicio.aspx           Inicio (accesos según el rol)
        ├── Preguntas.aspx        Motor del examen (estudiante)
        ├── Notafinal.aspx        Resultado de un intento
        ├── MisIntentos.aspx      Historial del estudiante
        ├── AccesoDenegado.aspx   Se muestra si el rol no tiene permiso
        └── Admin/                Solo administrador
            ├── Roles.aspx, Tipos.aspx, Personas.aspx, Usuarios.aspx
            ├── BancoPreguntas.aspx   Preguntas y respuestas juntas
            └── Intentos.aspx         Historial de todos los estudiantes
```

## 6. Base de datos

**Tablas:** `Rol`, `Tipo` (tipo de persona), `Persona`, `Usuario`, `Pregunta`, `Respuesta`, `Intento` e
`IntentoDetalle`.

```mermaid
erDiagram
    Rol ||--o{ Usuario : tiene
    Tipo ||--o{ Persona : clasifica
    Persona ||--o| Usuario : "tiene (máx. 1)"
    Pregunta ||--|{ Respuesta : "opciones"
    Usuario ||--o{ Intento : realiza
    Intento ||--|{ IntentoDetalle : contiene
    Pregunta ||--o{ IntentoDetalle : "aparece en"
    Respuesta ||--o{ IntentoDetalle : "elegida / correcta"
```

**Reglas que impone SQL Server, aunque alguien se salte la aplicación:**
- Correo único (`UQ_Persona_Correo`).
- Una sola respuesta correcta por pregunta (índice único filtrado `UX_Respuesta_UnaCorrecta`).
- Un solo intento **en curso** por estudiante (`UX_Intento_UnoEnCurso`).
- Una fila por pregunta en cada intento (clave primaria `IdIntento + IdPregunta`): cambiar la respuesta
  **actualiza** la fila, no agrega otra.
- La respuesta elegida debe pertenecer a esa pregunta (llave foránea compuesta).
- La nota debe estar entre 0 y 100 (`CK_Intento_Nota`).

**Procedimientos (38)**, todos con parámetros:

| Módulo | Procedimientos |
|---|---|
| Rol | `pa_Rol_Listar`, `_Obtener`, `_Insertar`, `_Actualizar`, `_Eliminar` |
| Tipo | `pa_Tipo_Listar`, `_Obtener`, `_Insertar`, `_Actualizar`, `_Eliminar` |
| Persona | `pa_Persona_Listar`, `_ListarSinUsuario`, `_Obtener`, `_Insertar`, `_Actualizar`, `_Eliminar` |
| Usuario | `pa_Usuario_Listar`, `_Obtener`, `_ObtenerParaLogin`, `_Insertar`, `_Actualizar`, `_CambiarClave`, `_Eliminar` |
| Pregunta y Respuesta | `pa_Pregunta_Listar`, `_Obtener`, `_Guardar` (pregunta + todas sus opciones), `_Eliminar`, `pa_Respuesta_ListarPorPregunta` |
| Examen | `pa_Intento_Iniciar`, `_ObtenerPreguntas`, `_ObtenerOpciones`, `_GuardarRespuesta`, `_ObtenerClaveCalificacion`, `_Finalizar` |
| Historial | `pa_Intento_ListarPorUsuario`, `_ListarTodos`, `_ObtenerResultado`, `_ObtenerDetalle` |

**Eliminar con dependencias:** antes de borrar, cada `_Eliminar` comprueba si el registro está en uso
(por ejemplo, un rol con usuarios o una pregunta que ya apareció en exámenes). Si está en uso, devuelve un
mensaje claro y propone **desactivar** en lugar de borrar.

## 7. Seguridad

- **Contraseñas:** nunca se guardan. Se guarda su **hash PBKDF2-SHA256** con una sal aleatoria de 16 bytes y
  100 000 iteraciones (`CapaLogica/Seguridad.cs`). Al iniciar sesión se calcula el hash de lo escrito y se
  compara con el guardado.
- **Sesión de ASP.NET:** al iniciar sesión se guarda un objeto `UsuarioSesion` en `Session["Usuario"]`.
  Cada navegador tiene su propia sesión, así que dos personas no se mezclan.
- **Permisos en el servidor:** todas las páginas internas heredan de `PaginaBase`. En `OnInit`, antes de
  ejecutar cualquier código de la página, se comprueba:
  - si no hay sesión, se redirige a `Login.aspx`;
  - si el rol no es el requerido, se redirige a `AccesoDenegado.aspx` (respuesta 403).
  Las páginas `Admin/*` heredan de `PaginaAdmin` y el examen hereda de `PaginaEstudiante`.
  **Escribir la dirección en el navegador no sirve para entrar:** está probado (ver `docs/Pruebas.md`).
- **El menú cambia según el rol** (`Site.Master.cs`), pero eso solo cambia lo que se ve: la protección real
  es la de `PaginaBase`.
- **Cierre de sesión:** `Logout.aspx` borra la sesión, la abandona y elimina la cookie. Las páginas internas
  no se guardan en caché, así que el botón "Atrás" no muestra datos.
- **Mensajes seguros:** el login dice siempre "Correo o contraseña incorrectos", sin revelar cuál falló. Los
  errores técnicos no se muestran al usuario.
- **Sin SQL concatenado:** todo acceso a datos pasa por `CapaDatos/AccesoDatos.cs` con
  `CommandType.StoredProcedure` y parámetros tipados.
- **Datos de un estudiante:** todos los procedimientos del examen reciben `@IdUsuario` (tomado de la sesión,
  no del navegador) y solo devuelven o modifican intentos de ese usuario.

## 8. Motor del examen

Archivo principal: `Banco/CapaPresentacion/Preguntas.aspx.cs`, con su lógica en
`Banco/CapaLogica/ExamenLogica.cs`.

1. **Iniciar:** `pa_Intento_Iniciar` crea el intento y copia la lista de preguntas a `IntentoDetalle`. Si el
   estudiante ya tenía uno en curso, lo continúa.
2. **Navegar:** los botones **Anterior** y **Siguiente** y los números de pregunta guardan primero la opción
   elegida y luego muestran otra pregunta.
3. **Opciones:** se crean desde el código con un `RadioButtonList`, una por cada respuesta de esa pregunta. Por
   eso funciona con 2, 3, 4, 5 o más opciones.
4. **Guardar y cambiar respuestas:** `pa_Intento_GuardarRespuesta` **actualiza** la única fila de esa pregunta.
   Al volver a una pregunta, la opción guardada aparece marcada.
5. **No hay puntos repetidos:** navegar no suma nada. La nota se calcula **una sola vez**, al finalizar,
   comparando lo guardado en SQL Server con la respuesta correcta.
6. **Nota:** `nota = correctas × 100 / total`, redondeada a 2 decimales. Una pregunta sin responder cuenta
   como incorrecta. Se aprueba con **70** o más (`NotaAprobacion` en `Web.config`).
7. **Resultado:** `Notafinal.aspx` muestra la nota, el estado (aprobado o reprobado), las correctas, las
   incorrectas y el detalle pregunta por pregunta.
8. **Historial:** `MisIntentos.aspx` muestra solo los intentos del estudiante; `Admin/Intentos.aspx` muestra
   los de todos.
9. **Doble clic en "Finalizar":** el segundo clic no vuelve a guardar ni cambia la nota.

## 9. Cinco decisiones de diseño

1. **La nota se calcula en el servidor, con lo guardado en la base de datos.** El navegador solo envía qué
   opción eligió el estudiante. Así nadie puede subir su nota modificando la página, y navegar entre
   preguntas no suma puntos.
2. **Las respuestas se guardan en SQL Server mientras se hace el examen, no en variables `static`.** El
   código original usaba `static`, que es una sola variable para todo el servidor; por eso los estudiantes
   se mezclaban. Ahora cada intento tiene su propio registro con el dueño (`IdUsuario`).
3. **Una página base revisa los permisos antes de mostrar cualquier página.** En lugar de repetir la
   comprobación en cada página (y arriesgarse a olvidarla), todas heredan de `PaginaBase`, `PaginaAdmin` o
   `PaginaEstudiante`.
4. **La pregunta y sus opciones se guardan juntas en una sola operación.** `pa_Pregunta_Guardar` recibe
   todas las opciones en un parámetro de tipo tabla y lo hace en una transacción: o se guarda todo o no se
   guarda nada. Así nunca queda una pregunta sin respuesta correcta.
5. **Las reglas importantes se comprueban dos veces: en C# y en SQL Server.** C# valida para dar mensajes
   claros, y SQL Server lo vuelve a impedir (índices únicos, llaves foráneas) por si algo se salta la
   aplicación.

Otras decisiones:
- Se mantuvo el nombre del proyecto y del espacio de nombres `Banco` para no romper la solución original de
  Visual Studio.
- Se eliminó el módulo de clientes del banco porque no pertenece al sistema de exámenes y no funcionaba. El
  código original sigue en `ORIGINAL/`.

## 10. Pruebas

El informe completo está en **[docs/Pruebas.md](docs/Pruebas.md)**. Resumen:

| Conjunto | Pruebas | Resultado |
|---|---|---|
| Compilación de todo el C# (63 archivos del proyecto) | 1 | Sin errores ni advertencias |
| Lógica: contraseñas y cálculo de notas | 14 | 14 aprobadas |
| Páginas, login, permisos y validaciones | 39 | 39 aprobadas |
| Motor del examen de punta a punta (2 estudiantes) | 28 | 28 aprobadas |
| Procedimientos llamados desde C# frente a `ExamenDB.sql` (nombres y parámetros) | 38 | 38 coinciden |

**Importante:** estas pruebas se ejecutaron en Linux con **Mono**, un entorno compatible con .NET Framework,
porque allí no había Visual Studio ni SQL Server. La lista de pruebas que deben repetirse en Visual Studio con
SQL Server está en `docs/Pruebas.md`, sección "Pendientes de comprobar".

## 11. Problemas pendientes y limitaciones

- **`ExamenDB.sql` no se ejecutó en un SQL Server real durante el desarrollo.** Se revisó a mano y se
  comparó automáticamente con el código C#, pero hay que ejecutarlo en SSMS (paso 1) para confirmarlo.
- **Los CRUD no se probaron contra SQL Server.** Sí se comprobó que las páginas se muestran, que validan y
  que llaman a los procedimientos correctos con los parámetros correctos.
- No hay límite de intentos por estudiante, porque el enunciado no lo pide. Solo puede tener un intento en
  curso a la vez.
- El orden de las preguntas es fijo (por número de pregunta); no se mezclan al azar.
- No se bloquea la cuenta después de muchos intentos fallidos de inicio de sesión.
- Si se edita el texto de una opción después de usarla en exámenes, el historial mostrará el texto nuevo. Las
  notas guardadas no cambian.

## 12. Uso de inteligencia artificial

Este proyecto se desarrolló con ayuda de **Claude** (asistente de IA de Anthropic). La IA se usó para:
- analizar el proyecto original y elaborar el diagnóstico de problemas (`Hallazgos.pdf`);
- proponer el diseño de la base de datos, la arquitectura en capas y el motor del examen;
- escribir el código, el script SQL, el CSS y la documentación;
- crear y ejecutar pruebas automáticas.

Las decisiones (tipo de persona, nota mínima de 70, repositorio público, servidor local) las tomó la
estudiante. Ella revisó el código, debe ejecutar las pruebas pendientes en su equipo y es responsable de
poder explicarlo y modificarlo (ver sección 13).

## 13. Guía para la defensa

### Qué archivo tiene cada funcionalidad

| Funcionalidad | Presentación | Lógica | Datos | SQL |
|---|---|---|---|---|
| Iniciar sesión | `Login.aspx(.cs)` | `AutenticacionLogica`, `Seguridad` | `UsuarioDatos.ObtenerParaLogin` | `pa_Usuario_ObtenerParaLogin` |
| Cerrar sesión | `Logout.aspx.cs` | — | — | — |
| Proteger páginas | `PaginaBase.cs` | — | — | — |
| Menú por rol | `Site.Master(.cs)` | — | — | — |
| CRUD Roles | `Admin/Roles.aspx` | `RolLogica` | `RolDatos` | `pa_Rol_*` |
| CRUD Tipos | `Admin/Tipos.aspx` | `TipoLogica` | `TipoDatos` | `pa_Tipo_*` |
| CRUD Personas | `Admin/Personas.aspx` | `PersonaLogica`, `Validar` | `PersonaDatos` | `pa_Persona_*` |
| CRUD Usuarios | `Admin/Usuarios.aspx` | `UsuarioLogica`, `Seguridad` | `UsuarioDatos` | `pa_Usuario_*` |
| Preguntas y respuestas | `Admin/BancoPreguntas.aspx` | `PreguntaLogica` | `PreguntaDatos` | `pa_Pregunta_*`, `pa_Respuesta_ListarPorPregunta` |
| Examen | `Preguntas.aspx` | `ExamenLogica` | `IntentoDatos` | `pa_Intento_*` |
| Resultado | `Notafinal.aspx` | `ExamenLogica.ObtenerResultado` | `IntentoDatos` | `pa_Intento_ObtenerResultado`, `_ObtenerDetalle` |
| Historial | `MisIntentos.aspx`, `Admin/Intentos.aspx` | `ExamenLogica.Historial*` | `IntentoDatos` | `pa_Intento_Listar*` |

### Las partes más importantes del código

1. `CapaLogica/ExamenLogica.cs` → método **`Calcular`**: el cálculo de la nota.
2. `CapaPresentacion/Preguntas.aspx.cs` → métodos **`GuardarSeleccionActual`** y **`Mostrar`**: guardar la
   respuesta y crear las opciones dinámicamente.
3. `CapaPresentacion/PaginaBase.cs` → método **`OnInit`**: la protección de páginas.
4. `CapaLogica/Seguridad.cs` → **`CrearHash`** y **`Verificar`**: las contraseñas.
5. `CapaDatos/AccesoDatos.cs` → cómo se ejecuta un procedimiento con parámetros.

### Cambios pequeños que puede hacer en la defensa

| Le piden… | Dónde y cómo |
|---|---|
| Cambiar la nota mínima a 60 | `Banco/Web.config` → `<add key="NotaAprobacion" value="60" />`. No hay que recompilar. |
| Que una pregunta nueva empiece con 3 opciones | `Admin/BancoPreguntas.aspx.cs` → `private const int OpcionesIniciales = 3;` |
| Pedir contraseñas de 10 caracteres | `CapaLogica/Seguridad.cs` → en `ValidarClaveNueva`, cambiar `clave.Length < 8` por `< 10` (y el mensaje). |
| Mostrar el teléfono en la lista de usuarios | Agregar `p.Telefono` en `pa_Usuario_Listar`, la propiedad `Telefono` en `Entidades/Usuario.cs`, leerla en `UsuarioDatos.Mapear` y agregar `<asp:BoundField DataField="Telefono" HeaderText="Teléfono" />` en `Usuarios.aspx`. Es un buen ejemplo de las 4 capas. |
| Cambiar el color principal | `css/estilos.css` → variable `--primario`. |
| Agregar un tipo de persona | Desde la aplicación: **Tipos → Nuevo tipo**. Así se muestra el CRUD funcionando. |
| Mostrar que un estudiante no entra a administración | Iniciar sesión como Ana y escribir `/CapaPresentacion/Admin/Usuarios.aspx` en la barra de direcciones → **Acceso denegado**. |
