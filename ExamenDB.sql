SET NOCOUNT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF DB_ID(N'ExamenDB') IS NULL
    CREATE DATABASE ExamenDB;
GO

USE ExamenDB;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID(N'dbo.Rol', N'U') IS NULL
CREATE TABLE dbo.Rol
(
    IdRol        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Rol PRIMARY KEY,
    Nombre       NVARCHAR(50)  NOT NULL CONSTRAINT UQ_Rol_Nombre UNIQUE,
    Descripcion  NVARCHAR(200) NULL,
    EsSistema    BIT NOT NULL CONSTRAINT DF_Rol_EsSistema DEFAULT (0)
);
GO

IF OBJECT_ID(N'dbo.Tipo', N'U') IS NULL
CREATE TABLE dbo.Tipo
(
    IdTipo       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Tipo PRIMARY KEY,
    Nombre       NVARCHAR(50)  NOT NULL CONSTRAINT UQ_Tipo_Nombre UNIQUE,
    Descripcion  NVARCHAR(200) NULL
);
GO

IF OBJECT_ID(N'dbo.Persona', N'U') IS NULL
CREATE TABLE dbo.Persona
(
    IdPersona      INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Persona PRIMARY KEY,
    Nombres        NVARCHAR(80)  NOT NULL,
    Apellidos      NVARCHAR(80)  NOT NULL,
    Correo         NVARCHAR(120) NOT NULL CONSTRAINT UQ_Persona_Correo UNIQUE,
    Telefono       NVARCHAR(20)  NULL,
    IdTipo         INT NOT NULL CONSTRAINT FK_Persona_Tipo REFERENCES dbo.Tipo(IdTipo),
    FechaRegistro  DATETIME2(0) NOT NULL CONSTRAINT DF_Persona_Fecha DEFAULT (SYSDATETIME())
);
GO

IF OBJECT_ID(N'dbo.Usuario', N'U') IS NULL
CREATE TABLE dbo.Usuario
(
    IdUsuario      INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Usuario PRIMARY KEY,
    IdPersona      INT NOT NULL CONSTRAINT FK_Usuario_Persona REFERENCES dbo.Persona(IdPersona)
                                CONSTRAINT UQ_Usuario_Persona UNIQUE,
    IdRol          INT NOT NULL CONSTRAINT FK_Usuario_Rol REFERENCES dbo.Rol(IdRol),
    ClaveHash      VARBINARY(32) NOT NULL,
    ClaveSal       VARBINARY(16) NOT NULL,
    Iteraciones    INT NOT NULL,
    Activo         BIT NOT NULL CONSTRAINT DF_Usuario_Activo DEFAULT (1),
    FechaCreacion  DATETIME2(0) NOT NULL CONSTRAINT DF_Usuario_Fecha DEFAULT (SYSDATETIME())
);
GO

IF OBJECT_ID(N'dbo.Pregunta', N'U') IS NULL
CREATE TABLE dbo.Pregunta
(
    IdPregunta     INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Pregunta PRIMARY KEY,
    Descripcion    NVARCHAR(500) NOT NULL,
    Activa         BIT NOT NULL CONSTRAINT DF_Pregunta_Activa DEFAULT (1),
    FechaCreacion  DATETIME2(0) NOT NULL CONSTRAINT DF_Pregunta_Fecha DEFAULT (SYSDATETIME())
);
GO

IF OBJECT_ID(N'dbo.Respuesta', N'U') IS NULL
CREATE TABLE dbo.Respuesta
(
    IdRespuesta  INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Respuesta PRIMARY KEY,
    IdPregunta   INT NOT NULL CONSTRAINT FK_Respuesta_Pregunta REFERENCES dbo.Pregunta(IdPregunta),
    Descripcion  NVARCHAR(300) NOT NULL,
    EsCorrecta   BIT NOT NULL CONSTRAINT DF_Respuesta_EsCorrecta DEFAULT (0),

    CONSTRAINT UQ_Respuesta_Pregunta_Respuesta UNIQUE (IdPregunta, IdRespuesta)
);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Respuesta_UnaCorrecta')
    CREATE UNIQUE INDEX UX_Respuesta_UnaCorrecta
        ON dbo.Respuesta(IdPregunta) WHERE EsCorrecta = 1;
GO

IF OBJECT_ID(N'dbo.Intento', N'U') IS NULL
CREATE TABLE dbo.Intento
(
    IdIntento       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Intento PRIMARY KEY,
    IdUsuario       INT NOT NULL CONSTRAINT FK_Intento_Usuario REFERENCES dbo.Usuario(IdUsuario),
    FechaInicio     DATETIME2(0) NOT NULL CONSTRAINT DF_Intento_Inicio DEFAULT (SYSDATETIME()),
    FechaFin        DATETIME2(0) NULL,
    TotalPreguntas  INT NOT NULL,
    Correctas       INT NULL,
    Nota            DECIMAL(5,2) NULL CONSTRAINT CK_Intento_Nota CHECK (Nota BETWEEN 0 AND 100),
    Aprobado        BIT NULL,
    Estado          VARCHAR(15) NOT NULL CONSTRAINT DF_Intento_Estado DEFAULT ('EnCurso')
                    CONSTRAINT CK_Intento_Estado CHECK (Estado IN ('EnCurso', 'Finalizado'))
);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Intento_UnoEnCurso')
    CREATE UNIQUE INDEX UX_Intento_UnoEnCurso
        ON dbo.Intento(IdUsuario) WHERE Estado = 'EnCurso';
GO

IF OBJECT_ID(N'dbo.IntentoDetalle', N'U') IS NULL
CREATE TABLE dbo.IntentoDetalle
(
    IdIntento            INT NOT NULL CONSTRAINT FK_Detalle_Intento REFERENCES dbo.Intento(IdIntento),
    IdPregunta           INT NOT NULL CONSTRAINT FK_Detalle_Pregunta REFERENCES dbo.Pregunta(IdPregunta),
    Orden                INT NOT NULL,
    IdRespuesta          INT NULL,
    IdRespuestaCorrecta  INT NULL,
    EsCorrecta           BIT NULL,
    FechaRespuesta       DATETIME2(0) NULL,
    CONSTRAINT PK_IntentoDetalle PRIMARY KEY (IdIntento, IdPregunta),
    CONSTRAINT FK_Detalle_RespuestaElegida  FOREIGN KEY (IdPregunta, IdRespuesta)
        REFERENCES dbo.Respuesta (IdPregunta, IdRespuesta),
    CONSTRAINT FK_Detalle_RespuestaCorrecta FOREIGN KEY (IdPregunta, IdRespuestaCorrecta)
        REFERENCES dbo.Respuesta (IdPregunta, IdRespuesta)
);
GO

IF TYPE_ID(N'dbo.ListaRespuestas') IS NULL
    CREATE TYPE dbo.ListaRespuestas AS TABLE
    (
        IdRespuesta  INT NULL,
        Descripcion  NVARCHAR(300) NOT NULL,
        EsCorrecta   BIT NOT NULL
    );
GO

IF OBJECT_ID(N'dbo.pa_Rol_Listar', N'P') IS NOT NULL
    DROP PROCEDURE dbo.pa_Rol_Listar;
GO

CREATE PROCEDURE dbo.pa_Rol_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT r.IdRol, r.Nombre, r.Descripcion, r.EsSistema,
           (SELECT COUNT(*) FROM dbo.Usuario u WHERE u.IdRol = r.IdRol) AS CantidadUsuarios
    FROM dbo.Rol r
    ORDER BY r.Nombre;
END
GO

IF OBJECT_ID(N'dbo.pa_Rol_Obtener', N'P') IS NOT NULL
    DROP PROCEDURE dbo.pa_Rol_Obtener;
GO

CREATE PROCEDURE dbo.pa_Rol_Obtener
    @IdRol INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdRol, Nombre, Descripcion, EsSistema FROM dbo.Rol WHERE IdRol = @IdRol;
END
GO

IF OBJECT_ID(N'dbo.pa_Rol_Insertar', N'P') IS NOT NULL
    DROP PROCEDURE dbo.pa_Rol_Insertar;
GO

CREATE PROCEDURE dbo.pa_Rol_Insertar
    @Nombre      NVARCHAR(50),
    @Descripcion NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @Nombre = LTRIM(RTRIM(@Nombre));
    IF ISNULL(@Nombre, N'') = N''
        THROW 50001, N'El nombre del rol es obligatorio.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Rol WHERE Nombre = @Nombre)
        THROW 50002, N'Ya existe un rol con ese nombre.', 1;

    INSERT INTO dbo.Rol (Nombre, Descripcion) VALUES (@Nombre, @Descripcion);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS IdRol;
END
GO

IF OBJECT_ID(N'dbo.pa_Rol_Actualizar', N'P') IS NOT NULL
    DROP PROCEDURE dbo.pa_Rol_Actualizar;
GO

CREATE PROCEDURE dbo.pa_Rol_Actualizar
    @IdRol       INT,
    @Nombre      NVARCHAR(50),
    @Descripcion NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @Nombre = LTRIM(RTRIM(@Nombre));
    IF ISNULL(@Nombre, N'') = N''
        THROW 50001, N'El nombre del rol es obligatorio.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.Rol WHERE IdRol = @IdRol)
        THROW 50003, N'El rol no existe.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Rol WHERE IdRol = @IdRol AND EsSistema = 1 AND Nombre <> @Nombre)
        THROW 50004, N'Este rol lo usa el sistema: se puede cambiar la descripción, pero no el nombre.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Rol WHERE Nombre = @Nombre AND IdRol <> @IdRol)
        THROW 50002, N'Ya existe un rol con ese nombre.', 1;

    UPDATE dbo.Rol SET Nombre = @Nombre, Descripcion = @Descripcion WHERE IdRol = @IdRol;
END
GO

IF OBJECT_ID(N'dbo.pa_Rol_Eliminar', N'P') IS NOT NULL
    DROP PROCEDURE dbo.pa_Rol_Eliminar;
GO

CREATE PROCEDURE dbo.pa_Rol_Eliminar
    @IdRol INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Rol WHERE IdRol = @IdRol)
        THROW 50003, N'El rol no existe.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Rol WHERE IdRol = @IdRol AND EsSistema = 1)
        THROW 50005, N'Este rol lo usa el sistema y no se puede eliminar.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Usuario WHERE IdRol = @IdRol)
        THROW 50006, N'No se puede eliminar: hay usuarios con este rol.', 1;

    DELETE FROM dbo.Rol WHERE IdRol = @IdRol;
END
GO

IF OBJECT_ID(N'dbo.pa_Tipo_Listar', N'P') IS NOT NULL
    DROP PROCEDURE dbo.pa_Tipo_Listar;
GO

CREATE PROCEDURE dbo.pa_Tipo_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT t.IdTipo, t.Nombre, t.Descripcion,
           (SELECT COUNT(*) FROM dbo.Persona p WHERE p.IdTipo = t.IdTipo) AS CantidadPersonas
    FROM dbo.Tipo t
    ORDER BY t.Nombre;
END
GO

IF OBJECT_ID(N'dbo.pa_Tipo_Obtener', N'P') IS NOT NULL
    DROP PROCEDURE dbo.pa_Tipo_Obtener;
GO

CREATE PROCEDURE dbo.pa_Tipo_Obtener
    @IdTipo INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdTipo, Nombre, Descripcion FROM dbo.Tipo WHERE IdTipo = @IdTipo;
END
GO

IF OBJECT_ID(N'dbo.pa_Tipo_Insertar', N'P') IS NOT NULL
    DROP PROCEDURE dbo.pa_Tipo_Insertar;
GO

CREATE PROCEDURE dbo.pa_Tipo_Insertar
    @Nombre      NVARCHAR(50),
    @Descripcion NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @Nombre = LTRIM(RTRIM(@Nombre));
    IF ISNULL(@Nombre, N'') = N''
        THROW 50011, N'El nombre del tipo es obligatorio.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Tipo WHERE Nombre = @Nombre)
        THROW 50012, N'Ya existe un tipo con ese nombre.', 1;

    INSERT INTO dbo.Tipo (Nombre, Descripcion) VALUES (@Nombre, @Descripcion);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS IdTipo;
END
GO

IF OBJECT_ID(N'dbo.pa_Tipo_Actualizar', N'P') IS NOT NULL
    DROP PROCEDURE dbo.pa_Tipo_Actualizar;
GO

CREATE PROCEDURE dbo.pa_Tipo_Actualizar
    @IdTipo      INT,
    @Nombre      NVARCHAR(50),
    @Descripcion NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @Nombre = LTRIM(RTRIM(@Nombre));
    IF ISNULL(@Nombre, N'') = N''
        THROW 50011, N'El nombre del tipo es obligatorio.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.Tipo WHERE IdTipo = @IdTipo)
        THROW 50013, N'El tipo no existe.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Tipo WHERE Nombre = @Nombre AND IdTipo <> @IdTipo)
        THROW 50012, N'Ya existe un tipo con ese nombre.', 1;

    UPDATE dbo.Tipo SET Nombre = @Nombre, Descripcion = @Descripcion WHERE IdTipo = @IdTipo;
END
GO

IF OBJECT_ID(N'dbo.pa_Tipo_Eliminar', N'P') IS NOT NULL
    DROP PROCEDURE dbo.pa_Tipo_Eliminar;
GO

CREATE PROCEDURE dbo.pa_Tipo_Eliminar
    @IdTipo INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Tipo WHERE IdTipo = @IdTipo)
        THROW 50013, N'El tipo no existe.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Persona WHERE IdTipo = @IdTipo)
        THROW 50014, N'No se puede eliminar: hay personas registradas con este tipo.', 1;

    DELETE FROM dbo.Tipo WHERE IdTipo = @IdTipo;
END
GO

IF OBJECT_ID(N'dbo.pa_Persona_Listar', N'P') IS NOT NULL
    DROP PROCEDURE dbo.pa_Persona_Listar;
GO

CREATE PROCEDURE dbo.pa_Persona_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT p.IdPersona, p.Nombres, p.Apellidos, p.Correo, p.Telefono,
           p.IdTipo, t.Nombre AS NombreTipo, p.FechaRegistro,
           CAST(CASE WHEN u.IdUsuario IS NULL THEN 0 ELSE 1 END AS BIT) AS TieneUsuario
    FROM dbo.Persona p
    INNER JOIN dbo.Tipo t ON t.IdTipo = p.IdTipo
    LEFT  JOIN dbo.Usuario u ON u.IdPersona = p.IdPersona
    ORDER BY p.Apellidos, p.Nombres;
END
GO

IF OBJECT_ID(N'dbo.pa_Persona_ListarSinUsuario', N'P') IS NOT NULL
    DROP PROCEDURE dbo.pa_Persona_ListarSinUsuario;
GO

CREATE PROCEDURE dbo.pa_Persona_ListarSinUsuario
AS
BEGIN
    SET NOCOUNT ON;
    SELECT p.IdPersona, p.Nombres, p.Apellidos, p.Correo, p.Telefono,
           p.IdTipo, t.Nombre AS NombreTipo, p.FechaRegistro,
           CAST(0 AS BIT) AS TieneUsuario
    FROM dbo.Persona p
    INNER JOIN dbo.Tipo t ON t.IdTipo = p.IdTipo
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Usuario u WHERE u.IdPersona = p.IdPersona)
    ORDER BY p.Apellidos, p.Nombres;
END
GO

IF OBJECT_ID(N'dbo.pa_Persona_Obtener', N'P') IS NOT NULL
    DROP PROCEDURE dbo.pa_Persona_Obtener;
GO

CREATE PROCEDURE dbo.pa_Persona_Obtener
    @IdPersona INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT p.IdPersona, p.Nombres, p.Apellidos, p.Correo, p.Telefono,
           p.IdTipo, t.Nombre AS NombreTipo, p.FechaRegistro,
           CAST(CASE WHEN u.IdUsuario IS NULL THEN 0 ELSE 1 END AS BIT) AS TieneUsuario
    FROM dbo.Persona p
    INNER JOIN dbo.Tipo t ON t.IdTipo = p.IdTipo
    LEFT  JOIN dbo.Usuario u ON u.IdPersona = p.IdPersona
    WHERE p.IdPersona = @IdPersona;
END
GO

IF OBJECT_ID(N'dbo.pa_Persona_Insertar', N'P') IS NOT NULL
    DROP PROCEDURE dbo.pa_Persona_Insertar;
GO

CREATE PROCEDURE dbo.pa_Persona_Insertar
    @Nombres   NVARCHAR(80),
    @Apellidos NVARCHAR(80),
    @Correo    NVARCHAR(120),
    @Telefono  NVARCHAR(20) = NULL,
    @IdTipo    INT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Nombres   = LTRIM(RTRIM(@Nombres));
    SET @Apellidos = LTRIM(RTRIM(@Apellidos));
    SET @Correo    = LOWER(LTRIM(RTRIM(@Correo)));

    IF ISNULL(@Nombres, N'') = N'' OR ISNULL(@Apellidos, N'') = N'' OR ISNULL(@Correo, N'') = N''
        THROW 50021, N'Nombres, apellidos y correo son obligatorios.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.Tipo WHERE IdTipo = @IdTipo)
        THROW 50013, N'El tipo no existe.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Persona WHERE Correo = @Correo)
        THROW 50022, N'Ya existe una persona registrada con ese correo electrónico.', 1;

    INSERT INTO dbo.Persona (Nombres, Apellidos, Correo, Telefono, IdTipo)
    VALUES (@Nombres, @Apellidos, @Correo, NULLIF(LTRIM(RTRIM(@Telefono)), N''), @IdTipo);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS IdPersona;
END
GO

IF OBJECT_ID(N'dbo.pa_Persona_Actualizar', N'P') IS NOT NULL
    DROP PROCEDURE dbo.pa_Persona_Actualizar;
GO

CREATE PROCEDURE dbo.pa_Persona_Actualizar
    @IdPersona INT,
    @Nombres   NVARCHAR(80),
    @Apellidos NVARCHAR(80),
    @Correo    NVARCHAR(120),
    @Telefono  NVARCHAR(20) = NULL,
    @IdTipo    INT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Nombres   = LTRIM(RTRIM(@Nombres));
    SET @Apellidos = LTRIM(RTRIM(@Apellidos));
    SET @Correo    = LOWER(LTRIM(RTRIM(@Correo)));

    IF ISNULL(@Nombres, N'') = N'' OR ISNULL(@Apellidos, N'') = N'' OR ISNULL(@Correo, N'') = N''
        THROW 50021, N'Nombres, apellidos y correo son obligatorios.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.Persona WHERE IdPersona = @IdPersona)
        THROW 50023, N'La persona no existe.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.Tipo WHERE IdTipo = @IdTipo)
        THROW 50013, N'El tipo no existe.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Persona WHERE Correo = @Correo AND IdPersona <> @IdPersona)
        THROW 50022, N'Ya existe una persona registrada con ese correo electrónico.', 1;

    UPDATE dbo.Persona
    SET Nombres = @Nombres, Apellidos = @Apellidos, Correo = @Correo,
        Telefono = NULLIF(LTRIM(RTRIM(@Telefono)), N''), IdTipo = @IdTipo
    WHERE IdPersona = @IdPersona;
END
GO

IF OBJECT_ID(N'dbo.pa_Persona_Eliminar', N'P') IS NOT NULL
    DROP PROCEDURE dbo.pa_Persona_Eliminar;
GO

CREATE PROCEDURE dbo.pa_Persona_Eliminar
    @IdPersona INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Persona WHERE IdPersona = @IdPersona)
        THROW 50023, N'La persona no existe.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Usuario WHERE IdPersona = @IdPersona)
        THROW 50024, N'No se puede eliminar: la persona tiene un usuario. Elimine primero el usuario.', 1;

    DELETE FROM dbo.Persona WHERE IdPersona = @IdPersona;
END
GO

IF OBJECT_ID(N'dbo.pa_Usuario_Listar', N'P') IS NOT NULL
    DROP PROCEDURE dbo.pa_Usuario_Listar;
GO

CREATE PROCEDURE dbo.pa_Usuario_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.IdUsuario, u.IdPersona, p.Nombres + N' ' + p.Apellidos AS NombreCompleto,
           p.Correo, u.IdRol, r.Nombre AS NombreRol, u.Activo, u.FechaCreacion
    FROM dbo.Usuario u
    INNER JOIN dbo.Persona p ON p.IdPersona = u.IdPersona
    INNER JOIN dbo.Rol r     ON r.IdRol = u.IdRol
    ORDER BY p.Apellidos, p.Nombres;
END
GO

IF OBJECT_ID(N'dbo.pa_Usuario_Obtener', N'P') IS NOT NULL
    DROP PROCEDURE dbo.pa_Usuario_Obtener;
GO

CREATE PROCEDURE dbo.pa_Usuario_Obtener
    @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.IdUsuario, u.IdPersona, p.Nombres + N' ' + p.Apellidos AS NombreCompleto,
           p.Correo, u.IdRol, r.Nombre AS NombreRol, u.Activo, u.FechaCreacion
    FROM dbo.Usuario u
    INNER JOIN dbo.Persona p ON p.IdPersona = u.IdPersona
    INNER JOIN dbo.Rol r     ON r.IdRol = u.IdRol
    WHERE u.IdUsuario = @IdUsuario;
END
GO

IF OBJECT_ID(N'dbo.pa_Usuario_ObtenerParaLogin', N'P') IS NOT NULL
    DROP PROCEDURE dbo.pa_Usuario_ObtenerParaLogin;
GO

CREATE PROCEDURE dbo.pa_Usuario_ObtenerParaLogin
    @Correo NVARCHAR(120)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.IdUsuario, p.Nombres + N' ' + p.Apellidos AS NombreCompleto, p.Correo,
           r.Nombre AS NombreRol, u.ClaveHash, u.ClaveSal, u.Iteraciones, u.Activo
    FROM dbo.Usuario u
    INNER JOIN dbo.Persona p ON p.IdPersona = u.IdPersona
    INNER JOIN dbo.Rol r     ON r.IdRol = u.IdRol
    WHERE p.Correo = LOWER(LTRIM(RTRIM(@Correo)));
END
GO

IF OBJECT_ID(N'dbo.pa_Usuario_Insertar', N'P') IS NOT NULL
    DROP PROCEDURE dbo.pa_Usuario_Insertar;
GO

CREATE PROCEDURE dbo.pa_Usuario_Insertar
    @IdPersona   INT,
    @IdRol       INT,
    @ClaveHash   VARBINARY(32),
    @ClaveSal    VARBINARY(16),
    @Iteraciones INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Persona WHERE IdPersona = @IdPersona)
        THROW 50023, N'La persona no existe.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.Rol WHERE IdRol = @IdRol)
        THROW 50003, N'El rol no existe.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Usuario WHERE IdPersona = @IdPersona)
        THROW 50031, N'Esa persona ya tiene un usuario.', 1;
    IF @ClaveHash IS NULL OR @ClaveSal IS NULL OR ISNULL(@Iteraciones, 0) <= 0
        THROW 50032, N'La contraseña es obligatoria.', 1;

    INSERT INTO dbo.Usuario (IdPersona, IdRol, ClaveHash, ClaveSal, Iteraciones)
    VALUES (@IdPersona, @IdRol, @ClaveHash, @ClaveSal, @Iteraciones);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS IdUsuario;
END
GO

IF OBJECT_ID(N'dbo.pa_Usuario_Actualizar', N'P') IS NOT NULL
    DROP PROCEDURE dbo.pa_Usuario_Actualizar;
GO

CREATE PROCEDURE dbo.pa_Usuario_Actualizar
    @IdUsuario INT,
    @IdRol     INT,
    @Activo    BIT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Usuario WHERE IdUsuario = @IdUsuario)
        THROW 50033, N'El usuario no existe.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.Rol WHERE IdRol = @IdRol)
        THROW 50003, N'El rol no existe.', 1;

    IF NOT EXISTS (
        SELECT 1 FROM dbo.Usuario u INNER JOIN dbo.Rol r ON r.IdRol = u.IdRol
        WHERE r.Nombre = N'Administrador' AND u.Activo = 1 AND u.IdUsuario <> @IdUsuario)
       AND (@Activo = 0 OR NOT EXISTS (SELECT 1 FROM dbo.Rol WHERE IdRol = @IdRol AND Nombre = N'Administrador'))
        THROW 50034, N'Debe quedar al menos un administrador activo.', 1;

    UPDATE dbo.Usuario SET IdRol = @IdRol, Activo = @Activo WHERE IdUsuario = @IdUsuario;
END
GO

IF OBJECT_ID(N'dbo.pa_Usuario_CambiarClave', N'P') IS NOT NULL
    DROP PROCEDURE dbo.pa_Usuario_CambiarClave;
GO

CREATE PROCEDURE dbo.pa_Usuario_CambiarClave
    @IdUsuario   INT,
    @ClaveHash   VARBINARY(32),
    @ClaveSal    VARBINARY(16),
    @Iteraciones INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Usuario WHERE IdUsuario = @IdUsuario)
        THROW 50033, N'El usuario no existe.', 1;
    IF @ClaveHash IS NULL OR @ClaveSal IS NULL OR ISNULL(@Iteraciones, 0) <= 0
        THROW 50032, N'La contraseña es obligatoria.', 1;

    UPDATE dbo.Usuario
    SET ClaveHash = @ClaveHash, ClaveSal = @ClaveSal, Iteraciones = @Iteraciones
    WHERE IdUsuario = @IdUsuario;
END
GO

IF OBJECT_ID(N'dbo.pa_Usuario_Eliminar', N'P') IS NOT NULL
    DROP PROCEDURE dbo.pa_Usuario_Eliminar;
GO

CREATE PROCEDURE dbo.pa_Usuario_Eliminar
    @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Usuario WHERE IdUsuario = @IdUsuario)
        THROW 50033, N'El usuario no existe.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Intento WHERE IdUsuario = @IdUsuario)
        THROW 50035, N'No se puede eliminar: el usuario tiene intentos de examen guardados. Puede desactivarlo.', 1;
    IF NOT EXISTS (
        SELECT 1 FROM dbo.Usuario u INNER JOIN dbo.Rol r ON r.IdRol = u.IdRol
        WHERE r.Nombre = N'Administrador' AND u.Activo = 1 AND u.IdUsuario <> @IdUsuario)
       AND EXISTS (
        SELECT 1 FROM dbo.Usuario u INNER JOIN dbo.Rol r ON r.IdRol = u.IdRol
        WHERE r.Nombre = N'Administrador' AND u.Activo = 1 AND u.IdUsuario = @IdUsuario)
        THROW 50034, N'Debe quedar al menos un administrador activo.', 1;

    DELETE FROM dbo.Usuario WHERE IdUsuario = @IdUsuario;
END
GO

IF OBJECT_ID(N'dbo.pa_Pregunta_Listar', N'P') IS NOT NULL
    DROP PROCEDURE dbo.pa_Pregunta_Listar;
GO

CREATE PROCEDURE dbo.pa_Pregunta_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT p.IdPregunta, p.Descripcion, p.Activa, p.FechaCreacion,
           (SELECT COUNT(*) FROM dbo.Respuesta r WHERE r.IdPregunta = p.IdPregunta) AS CantidadOpciones,
           CAST(CASE WHEN EXISTS (SELECT 1 FROM dbo.IntentoDetalle d WHERE d.IdPregunta = p.IdPregunta)
                     THEN 1 ELSE 0 END AS BIT) AS EnUso
    FROM dbo.Pregunta p
    ORDER BY p.IdPregunta;
END
GO

IF OBJECT_ID(N'dbo.pa_Pregunta_Obtener', N'P') IS NOT NULL
    DROP PROCEDURE dbo.pa_Pregunta_Obtener;
GO

CREATE PROCEDURE dbo.pa_Pregunta_Obtener
    @IdPregunta INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT p.IdPregunta, p.Descripcion, p.Activa, p.FechaCreacion,
           (SELECT COUNT(*) FROM dbo.Respuesta r WHERE r.IdPregunta = p.IdPregunta) AS CantidadOpciones,
           CAST(CASE WHEN EXISTS (SELECT 1 FROM dbo.IntentoDetalle d WHERE d.IdPregunta = p.IdPregunta)
                     THEN 1 ELSE 0 END AS BIT) AS EnUso
    FROM dbo.Pregunta p
    WHERE p.IdPregunta = @IdPregunta;
END
GO

IF OBJECT_ID(N'dbo.pa_Respuesta_ListarPorPregunta', N'P') IS NOT NULL
    DROP PROCEDURE dbo.pa_Respuesta_ListarPorPregunta;
GO

CREATE PROCEDURE dbo.pa_Respuesta_ListarPorPregunta
    @IdPregunta INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT r.IdRespuesta, r.IdPregunta, r.Descripcion, r.EsCorrecta,
           CAST(CASE WHEN EXISTS (SELECT 1 FROM dbo.IntentoDetalle d
                                  WHERE d.IdRespuesta = r.IdRespuesta OR d.IdRespuestaCorrecta = r.IdRespuesta)
                     THEN 1 ELSE 0 END AS BIT) AS EnUso
    FROM dbo.Respuesta r
    WHERE r.IdPregunta = @IdPregunta
    ORDER BY r.IdRespuesta;
END
GO

IF OBJECT_ID(N'dbo.pa_Pregunta_Guardar', N'P') IS NOT NULL
    DROP PROCEDURE dbo.pa_Pregunta_Guardar;
GO

CREATE PROCEDURE dbo.pa_Pregunta_Guardar
    @IdPregunta  INT,
    @Descripcion NVARCHAR(500),
    @Activa      BIT,
    @Respuestas  dbo.ListaRespuestas READONLY
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    SET @Descripcion = LTRIM(RTRIM(@Descripcion));

    IF ISNULL(@Descripcion, N'') = N''
        THROW 50041, N'El texto de la pregunta es obligatorio.', 1;
    IF (SELECT COUNT(*) FROM @Respuestas) < 2
        THROW 50042, N'La pregunta debe tener al menos 2 opciones.', 1;
    IF EXISTS (SELECT 1 FROM @Respuestas WHERE LTRIM(RTRIM(Descripcion)) = N'')
        THROW 50043, N'Todas las opciones deben tener texto.', 1;
    IF (SELECT COUNT(*) FROM @Respuestas WHERE EsCorrecta = 1) <> 1
        THROW 50044, N'Debe marcar exactamente una respuesta correcta.', 1;
    IF @IdPregunta > 0 AND NOT EXISTS (SELECT 1 FROM dbo.Pregunta WHERE IdPregunta = @IdPregunta)
        THROW 50045, N'La pregunta no existe.', 1;
    IF EXISTS (SELECT 1 FROM @Respuestas x
               WHERE ISNULL(x.IdRespuesta, 0) > 0
                 AND NOT EXISTS (SELECT 1 FROM dbo.Respuesta r
                                 WHERE r.IdRespuesta = x.IdRespuesta AND r.IdPregunta = @IdPregunta))
        THROW 50046, N'Una de las opciones no pertenece a esta pregunta.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Respuesta r
               WHERE r.IdPregunta = @IdPregunta
                 AND NOT EXISTS (SELECT 1 FROM @Respuestas x WHERE x.IdRespuesta = r.IdRespuesta)
                 AND EXISTS (SELECT 1 FROM dbo.IntentoDetalle d
                             WHERE d.IdRespuesta = r.IdRespuesta OR d.IdRespuestaCorrecta = r.IdRespuesta))
        THROW 50047, N'No se puede quitar una opción que ya fue usada en exámenes. Puede editar su texto o desactivar la pregunta.', 1;

    BEGIN TRANSACTION;

        IF ISNULL(@IdPregunta, 0) = 0
        BEGIN
            INSERT INTO dbo.Pregunta (Descripcion, Activa) VALUES (@Descripcion, @Activa);
            SET @IdPregunta = CAST(SCOPE_IDENTITY() AS INT);
        END
        ELSE
        BEGIN
            UPDATE dbo.Pregunta SET Descripcion = @Descripcion, Activa = @Activa
            WHERE IdPregunta = @IdPregunta;

            DELETE r FROM dbo.Respuesta r
            WHERE r.IdPregunta = @IdPregunta
              AND NOT EXISTS (SELECT 1 FROM @Respuestas x WHERE x.IdRespuesta = r.IdRespuesta);

            UPDATE dbo.Respuesta SET EsCorrecta = 0 WHERE IdPregunta = @IdPregunta;

            UPDATE r SET r.Descripcion = LTRIM(RTRIM(x.Descripcion)), r.EsCorrecta = x.EsCorrecta
            FROM dbo.Respuesta r
            INNER JOIN @Respuestas x ON x.IdRespuesta = r.IdRespuesta
            WHERE r.IdPregunta = @IdPregunta;
        END

        INSERT INTO dbo.Respuesta (IdPregunta, Descripcion, EsCorrecta)
        SELECT @IdPregunta, LTRIM(RTRIM(x.Descripcion)), x.EsCorrecta
        FROM @Respuestas x
        WHERE ISNULL(x.IdRespuesta, 0) = 0;

    COMMIT TRANSACTION;

    SELECT @IdPregunta AS IdPregunta;
END
GO

IF OBJECT_ID(N'dbo.pa_Pregunta_Eliminar', N'P') IS NOT NULL
    DROP PROCEDURE dbo.pa_Pregunta_Eliminar;
GO

CREATE PROCEDURE dbo.pa_Pregunta_Eliminar
    @IdPregunta INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Pregunta WHERE IdPregunta = @IdPregunta)
        THROW 50045, N'La pregunta no existe.', 1;
    IF EXISTS (SELECT 1 FROM dbo.IntentoDetalle WHERE IdPregunta = @IdPregunta)
        THROW 50048, N'No se puede eliminar: la pregunta ya aparece en exámenes realizados. Puede desactivarla.', 1;

    BEGIN TRANSACTION;
        DELETE FROM dbo.Respuesta WHERE IdPregunta = @IdPregunta;
        DELETE FROM dbo.Pregunta  WHERE IdPregunta = @IdPregunta;
    COMMIT TRANSACTION;
END
GO

IF OBJECT_ID(N'dbo.pa_Respuesta_Eliminar', N'P') IS NOT NULL
    DROP PROCEDURE dbo.pa_Respuesta_Eliminar;
GO

IF OBJECT_ID(N'dbo.pa_Intento_Iniciar', N'P') IS NOT NULL
    DROP PROCEDURE dbo.pa_Intento_Iniciar;
GO

CREATE PROCEDURE dbo.pa_Intento_Iniciar
    @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Usuario WHERE IdUsuario = @IdUsuario AND Activo = 1)
        THROW 50061, N'El usuario no existe o está inactivo.', 1;

    DECLARE @IdIntento INT;

    BEGIN TRANSACTION;

        SELECT @IdIntento = IdIntento
        FROM dbo.Intento WITH (UPDLOCK, HOLDLOCK)
        WHERE IdUsuario = @IdUsuario AND Estado = 'EnCurso';

        IF @IdIntento IS NULL
        BEGIN
            DECLARE @Validas TABLE (IdPregunta INT PRIMARY KEY);
            INSERT INTO @Validas (IdPregunta)
            SELECT p.IdPregunta
            FROM dbo.Pregunta p
            WHERE p.Activa = 1
              AND (SELECT COUNT(*) FROM dbo.Respuesta r WHERE r.IdPregunta = p.IdPregunta) >= 2
              AND (SELECT COUNT(*) FROM dbo.Respuesta r WHERE r.IdPregunta = p.IdPregunta AND r.EsCorrecta = 1) = 1;

            IF NOT EXISTS (SELECT 1 FROM @Validas)
                THROW 50062, N'No hay preguntas disponibles para el examen. Avise al administrador.', 1;

            INSERT INTO dbo.Intento (IdUsuario, TotalPreguntas, Estado)
            VALUES (@IdUsuario, (SELECT COUNT(*) FROM @Validas), 'EnCurso');
            SET @IdIntento = CAST(SCOPE_IDENTITY() AS INT);

            INSERT INTO dbo.IntentoDetalle (IdIntento, IdPregunta, Orden)
            SELECT @IdIntento, v.IdPregunta, ROW_NUMBER() OVER (ORDER BY v.IdPregunta)
            FROM @Validas v;
        END

    COMMIT TRANSACTION;

    SELECT @IdIntento AS IdIntento;
END
GO

IF OBJECT_ID(N'dbo.pa_Intento_ObtenerPreguntas', N'P') IS NOT NULL
    DROP PROCEDURE dbo.pa_Intento_ObtenerPreguntas;
GO

CREATE PROCEDURE dbo.pa_Intento_ObtenerPreguntas
    @IdIntento INT,
    @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT d.Orden, p.IdPregunta, p.Descripcion, d.IdRespuesta AS IdRespuestaSeleccionada
    FROM dbo.IntentoDetalle d
    INNER JOIN dbo.Intento  i ON i.IdIntento = d.IdIntento
    INNER JOIN dbo.Pregunta p ON p.IdPregunta = d.IdPregunta
    WHERE d.IdIntento = @IdIntento AND i.IdUsuario = @IdUsuario AND i.Estado = 'EnCurso'
    ORDER BY d.Orden;
END
GO

IF OBJECT_ID(N'dbo.pa_Intento_ObtenerOpciones', N'P') IS NOT NULL
    DROP PROCEDURE dbo.pa_Intento_ObtenerOpciones;
GO

CREATE PROCEDURE dbo.pa_Intento_ObtenerOpciones
    @IdIntento INT,
    @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT r.IdPregunta, r.IdRespuesta, r.Descripcion
    FROM dbo.Respuesta r
    INNER JOIN dbo.IntentoDetalle d ON d.IdPregunta = r.IdPregunta
    INNER JOIN dbo.Intento i        ON i.IdIntento = d.IdIntento
    WHERE d.IdIntento = @IdIntento AND i.IdUsuario = @IdUsuario AND i.Estado = 'EnCurso'
    ORDER BY d.Orden, r.IdRespuesta;
END
GO

IF OBJECT_ID(N'dbo.pa_Intento_GuardarRespuesta', N'P') IS NOT NULL
    DROP PROCEDURE dbo.pa_Intento_GuardarRespuesta;
GO

CREATE PROCEDURE dbo.pa_Intento_GuardarRespuesta
    @IdIntento   INT,
    @IdUsuario   INT,
    @IdPregunta  INT,
    @IdRespuesta INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Intento
                   WHERE IdIntento = @IdIntento AND IdUsuario = @IdUsuario AND Estado = 'EnCurso')
        THROW 50063, N'El intento no existe, no es suyo o ya fue finalizado.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.IntentoDetalle WHERE IdIntento = @IdIntento AND IdPregunta = @IdPregunta)
        THROW 50064, N'La pregunta no pertenece a este examen.', 1;
    IF @IdRespuesta IS NOT NULL
       AND NOT EXISTS (SELECT 1 FROM dbo.Respuesta WHERE IdRespuesta = @IdRespuesta AND IdPregunta = @IdPregunta)
        THROW 50065, N'La respuesta no pertenece a la pregunta.', 1;

    UPDATE dbo.IntentoDetalle
    SET IdRespuesta = @IdRespuesta, FechaRespuesta = SYSDATETIME()
    WHERE IdIntento = @IdIntento AND IdPregunta = @IdPregunta;
END
GO

IF OBJECT_ID(N'dbo.pa_Intento_ObtenerClaveCalificacion', N'P') IS NOT NULL
    DROP PROCEDURE dbo.pa_Intento_ObtenerClaveCalificacion;
GO

CREATE PROCEDURE dbo.pa_Intento_ObtenerClaveCalificacion
    @IdIntento INT,
    @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT d.IdPregunta, d.IdRespuesta AS IdRespuestaSeleccionada,
           rc.IdRespuesta AS IdRespuestaCorrecta
    FROM dbo.IntentoDetalle d
    INNER JOIN dbo.Intento i ON i.IdIntento = d.IdIntento
    LEFT  JOIN dbo.Respuesta rc ON rc.IdPregunta = d.IdPregunta AND rc.EsCorrecta = 1
    WHERE d.IdIntento = @IdIntento AND i.IdUsuario = @IdUsuario AND i.Estado = 'EnCurso'
    ORDER BY d.Orden;
END
GO

IF OBJECT_ID(N'dbo.pa_Intento_Finalizar', N'P') IS NOT NULL
    DROP PROCEDURE dbo.pa_Intento_Finalizar;
GO

CREATE PROCEDURE dbo.pa_Intento_Finalizar
    @IdIntento INT,
    @IdUsuario INT,
    @Correctas INT,
    @Nota      DECIMAL(5,2),
    @Aprobado  BIT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Intento WHERE IdIntento = @IdIntento AND IdUsuario = @IdUsuario)
        THROW 50063, N'El intento no existe, no es suyo o ya fue finalizado.', 1;

    BEGIN TRANSACTION;

        UPDATE dbo.Intento
        SET Estado = 'Finalizado', FechaFin = SYSDATETIME(),
            Correctas = @Correctas, Nota = @Nota, Aprobado = @Aprobado
        WHERE IdIntento = @IdIntento AND IdUsuario = @IdUsuario AND Estado = 'EnCurso';

        IF @@ROWCOUNT = 0
        BEGIN

            COMMIT TRANSACTION;
            RETURN;
        END

        UPDATE d
        SET d.IdRespuestaCorrecta = rc.IdRespuesta,
            d.EsCorrecta = CASE WHEN d.IdRespuesta IS NOT NULL AND d.IdRespuesta = rc.IdRespuesta
                                THEN 1 ELSE 0 END
        FROM dbo.IntentoDetalle d
        LEFT JOIN dbo.Respuesta rc ON rc.IdPregunta = d.IdPregunta AND rc.EsCorrecta = 1
        WHERE d.IdIntento = @IdIntento;

        IF (SELECT COUNT(*) FROM dbo.IntentoDetalle WHERE IdIntento = @IdIntento AND EsCorrecta = 1) <> @Correctas
            THROW 50066, N'Las respuestas correctas cambiaron mientras se calificaba. Intente finalizar de nuevo.', 1;

    COMMIT TRANSACTION;
END
GO

IF OBJECT_ID(N'dbo.pa_Intento_ListarPorUsuario', N'P') IS NOT NULL
    DROP PROCEDURE dbo.pa_Intento_ListarPorUsuario;
GO

CREATE PROCEDURE dbo.pa_Intento_ListarPorUsuario
    @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT i.IdIntento, i.IdUsuario, p.Nombres + N' ' + p.Apellidos AS NombreEstudiante, p.Correo,
           i.FechaInicio, i.FechaFin, i.TotalPreguntas, i.Correctas, i.Nota, i.Aprobado, i.Estado
    FROM dbo.Intento i
    INNER JOIN dbo.Usuario u ON u.IdUsuario = i.IdUsuario
    INNER JOIN dbo.Persona p ON p.IdPersona = u.IdPersona
    WHERE i.IdUsuario = @IdUsuario
    ORDER BY i.FechaInicio DESC;
END
GO

IF OBJECT_ID(N'dbo.pa_Intento_ListarTodos', N'P') IS NOT NULL
    DROP PROCEDURE dbo.pa_Intento_ListarTodos;
GO

CREATE PROCEDURE dbo.pa_Intento_ListarTodos
    @Busqueda NVARCHAR(120) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @Busqueda = NULLIF(LTRIM(RTRIM(@Busqueda)), N'');
    SELECT i.IdIntento, i.IdUsuario, p.Nombres + N' ' + p.Apellidos AS NombreEstudiante, p.Correo,
           i.FechaInicio, i.FechaFin, i.TotalPreguntas, i.Correctas, i.Nota, i.Aprobado, i.Estado
    FROM dbo.Intento i
    INNER JOIN dbo.Usuario u ON u.IdUsuario = i.IdUsuario
    INNER JOIN dbo.Persona p ON p.IdPersona = u.IdPersona
    WHERE @Busqueda IS NULL
       OR p.Correo LIKE N'%' + @Busqueda + N'%'
       OR (p.Nombres + N' ' + p.Apellidos) LIKE N'%' + @Busqueda + N'%'
    ORDER BY i.FechaInicio DESC;
END
GO

IF OBJECT_ID(N'dbo.pa_Intento_ObtenerResultado', N'P') IS NOT NULL
    DROP PROCEDURE dbo.pa_Intento_ObtenerResultado;
GO

CREATE PROCEDURE dbo.pa_Intento_ObtenerResultado
    @IdIntento       INT,
    @IdUsuario       INT,
    @EsAdministrador BIT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT i.IdIntento, i.IdUsuario, p.Nombres + N' ' + p.Apellidos AS NombreEstudiante, p.Correo,
           i.FechaInicio, i.FechaFin, i.TotalPreguntas, i.Correctas, i.Nota, i.Aprobado, i.Estado
    FROM dbo.Intento i
    INNER JOIN dbo.Usuario u ON u.IdUsuario = i.IdUsuario
    INNER JOIN dbo.Persona p ON p.IdPersona = u.IdPersona
    WHERE i.IdIntento = @IdIntento
      AND i.Estado = 'Finalizado'
      AND (@EsAdministrador = 1 OR i.IdUsuario = @IdUsuario);
END
GO

IF OBJECT_ID(N'dbo.pa_Intento_ObtenerDetalle', N'P') IS NOT NULL
    DROP PROCEDURE dbo.pa_Intento_ObtenerDetalle;
GO

CREATE PROCEDURE dbo.pa_Intento_ObtenerDetalle
    @IdIntento       INT,
    @IdUsuario       INT,
    @EsAdministrador BIT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT d.Orden, d.IdPregunta, p.Descripcion AS Pregunta,
           rs.Descripcion AS RespuestaSeleccionada,
           rc.Descripcion AS RespuestaCorrecta,
           ISNULL(d.EsCorrecta, 0) AS EsCorrecta
    FROM dbo.IntentoDetalle d
    INNER JOIN dbo.Intento  i  ON i.IdIntento = d.IdIntento
    INNER JOIN dbo.Pregunta p  ON p.IdPregunta = d.IdPregunta
    LEFT  JOIN dbo.Respuesta rs ON rs.IdRespuesta = d.IdRespuesta
    LEFT  JOIN dbo.Respuesta rc ON rc.IdRespuesta = d.IdRespuestaCorrecta
    WHERE d.IdIntento = @IdIntento
      AND i.Estado = 'Finalizado'
      AND (@EsAdministrador = 1 OR i.IdUsuario = @IdUsuario)
    ORDER BY d.Orden;
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Rol WHERE Nombre = N'Administrador')
    INSERT INTO dbo.Rol (Nombre, Descripcion, EsSistema)
    VALUES (N'Administrador', N'Administra catálogos, preguntas, usuarios e intentos', 1);
IF NOT EXISTS (SELECT 1 FROM dbo.Rol WHERE Nombre = N'Estudiante')
    INSERT INTO dbo.Rol (Nombre, Descripcion, EsSistema)
    VALUES (N'Estudiante', N'Realiza exámenes y consulta su historial', 1);

IF NOT EXISTS (SELECT 1 FROM dbo.Tipo WHERE Nombre = N'Estudiante')
    INSERT INTO dbo.Tipo (Nombre, Descripcion) VALUES (N'Estudiante', N'Alumno inscrito');
IF NOT EXISTS (SELECT 1 FROM dbo.Tipo WHERE Nombre = N'Docente')
    INSERT INTO dbo.Tipo (Nombre, Descripcion) VALUES (N'Docente', N'Catedrático');
IF NOT EXISTS (SELECT 1 FROM dbo.Tipo WHERE Nombre = N'Administrativo')
    INSERT INTO dbo.Tipo (Nombre, Descripcion) VALUES (N'Administrativo', N'Personal administrativo');
GO

DECLARE @TipoEst INT = (SELECT IdTipo FROM dbo.Tipo WHERE Nombre = N'Estudiante');
DECLARE @TipoAdm INT = (SELECT IdTipo FROM dbo.Tipo WHERE Nombre = N'Administrativo');
DECLARE @RolAdm  INT = (SELECT IdRol FROM dbo.Rol WHERE Nombre = N'Administrador');
DECLARE @RolEst  INT = (SELECT IdRol FROM dbo.Rol WHERE Nombre = N'Estudiante');

IF NOT EXISTS (SELECT 1 FROM dbo.Persona WHERE Correo = N'admin@examenuh.edu')
    INSERT INTO dbo.Persona (Nombres, Apellidos, Correo, Telefono, IdTipo)
    VALUES (N'Administrador', N'General', N'admin@examenuh.edu', NULL, @TipoAdm);
IF NOT EXISTS (SELECT 1 FROM dbo.Persona WHERE Correo = N'ana.lopez@examenuh.edu')
    INSERT INTO dbo.Persona (Nombres, Apellidos, Correo, Telefono, IdTipo)
    VALUES (N'Ana', N'López', N'ana.lopez@examenuh.edu', N'5555-0001', @TipoEst);
IF NOT EXISTS (SELECT 1 FROM dbo.Persona WHERE Correo = N'carlos.perez@examenuh.edu')
    INSERT INTO dbo.Persona (Nombres, Apellidos, Correo, Telefono, IdTipo)
    VALUES (N'Carlos', N'Pérez', N'carlos.perez@examenuh.edu', N'5555-0002', @TipoEst);

INSERT INTO dbo.Usuario (IdPersona, IdRol, ClaveHash, ClaveSal, Iteraciones)
SELECT p.IdPersona, v.IdRol, v.Hash, v.Sal, 100000
FROM (VALUES
    (N'admin@examenuh.edu',        @RolAdm,
     0xE73B9E2D68B1E86A43A13EF6C94A09551FB8AFE7A6A79C53D58EED07BC4E4C97, 0x2A04F57B6E0C1FA274457752F127D49B),
    (N'ana.lopez@examenuh.edu',    @RolEst,
     0xD12021C8802E08B39A6B255CACB5A61B8B7A1E15C5AB778B962DF804E6347F16, 0x1BB33D3B2214175FD710F9DF8373C0CD),
    (N'carlos.perez@examenuh.edu', @RolEst,
     0xE1007DCB2A0912D0B666354FD9E75BA5BE1879B0D314D4A267BFCCB8BB9F276B, 0x91FD56F05D89F87D9705BC97B2EF5C59)
) AS v (Correo, IdRol, Hash, Sal)
INNER JOIN dbo.Persona p ON p.Correo = v.Correo
WHERE NOT EXISTS (SELECT 1 FROM dbo.Usuario u WHERE u.IdPersona = p.IdPersona);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Pregunta)
BEGIN
    DECLARE @P INT;

    INSERT INTO dbo.Pregunta (Descripcion) VALUES (N'¿Qué significa la sigla SQL?');
    SET @P = SCOPE_IDENTITY();
    INSERT INTO dbo.Respuesta (IdPregunta, Descripcion, EsCorrecta) VALUES
        (@P, N'Structured Query Language', 1),
        (@P, N'Simple Question List', 0),
        (@P, N'System Quality Level', 0),
        (@P, N'Sequential Query Logic', 0);

    INSERT INTO dbo.Pregunta (Descripcion) VALUES (N'En C#, ¿qué palabra clave se usa para heredar de una clase?');
    SET @P = SCOPE_IDENTITY();
    INSERT INTO dbo.Respuesta (IdPregunta, Descripcion, EsCorrecta) VALUES
        (@P, N'extends', 0),
        (@P, N'Los dos puntos ( : )', 1),
        (@P, N'inherits', 0);

    INSERT INTO dbo.Pregunta (Descripcion) VALUES (N'Una clave primaria puede contener valores NULL.');
    SET @P = SCOPE_IDENTITY();
    INSERT INTO dbo.Respuesta (IdPregunta, Descripcion, EsCorrecta) VALUES
        (@P, N'Verdadero', 0),
        (@P, N'Falso', 1);

    INSERT INTO dbo.Pregunta (Descripcion) VALUES (N'¿Qué instrucción SQL se usa para modificar registros existentes?');
    SET @P = SCOPE_IDENTITY();
    INSERT INTO dbo.Respuesta (IdPregunta, Descripcion, EsCorrecta) VALUES
        (@P, N'INSERT', 0),
        (@P, N'UPDATE', 1),
        (@P, N'ALTER', 0),
        (@P, N'SELECT', 0),
        (@P, N'CREATE', 0);

    INSERT INTO dbo.Pregunta (Descripcion) VALUES (N'En ASP.NET Web Forms, ¿qué objeto guarda datos de un usuario entre páginas?');
    SET @P = SCOPE_IDENTITY();
    INSERT INTO dbo.Respuesta (IdPregunta, Descripcion, EsCorrecta) VALUES
        (@P, N'Session', 1),
        (@P, N'Una variable static', 0),
        (@P, N'Un Label', 0);

    INSERT INTO dbo.Pregunta (Descripcion) VALUES (N'¿Cuál de estas opciones ayuda a prevenir la inyección SQL?');
    SET @P = SCOPE_IDENTITY();
    INSERT INTO dbo.Respuesta (IdPregunta, Descripcion, EsCorrecta) VALUES
        (@P, N'Concatenar el texto del usuario en la consulta', 0),
        (@P, N'Usar parámetros en procedimientos almacenados', 1),
        (@P, N'Usar SELECT *', 0),
        (@P, N'Ocultar los botones', 0);

    INSERT INTO dbo.Pregunta (Descripcion) VALUES (N'¿Qué tipo de relación crea una llave foránea?');
    SET @P = SCOPE_IDENTITY();
    INSERT INTO dbo.Respuesta (IdPregunta, Descripcion, EsCorrecta) VALUES
        (@P, N'Una relación entre dos tablas', 1),
        (@P, N'Un índice de texto completo', 0),
        (@P, N'Una copia de seguridad', 0);

    INSERT INTO dbo.Pregunta (Descripcion) VALUES (N'En una arquitectura en capas, ¿qué capa ejecuta los procedimientos almacenados?');
    SET @P = SCOPE_IDENTITY();
    INSERT INTO dbo.Respuesta (IdPregunta, Descripcion, EsCorrecta) VALUES
        (@P, N'Capa de presentación', 0),
        (@P, N'Capa lógica', 0),
        (@P, N'Capa de datos', 1),
        (@P, N'Entidades', 0);

    INSERT INTO dbo.Pregunta (Descripcion) VALUES (N'¿Por qué no se deben guardar contraseñas en texto plano?');
    SET @P = SCOPE_IDENTITY();
    INSERT INTO dbo.Respuesta (IdPregunta, Descripcion, EsCorrecta) VALUES
        (@P, N'Porque ocupan mucho espacio', 0),
        (@P, N'Porque si alguien lee la tabla, obtiene todas las contraseñas', 1);

    INSERT INTO dbo.Pregunta (Descripcion) VALUES (N'¿Qué método de ADO.NET se usa para leer filas de una consulta?');
    SET @P = SCOPE_IDENTITY();
    INSERT INTO dbo.Respuesta (IdPregunta, Descripcion, EsCorrecta) VALUES
        (@P, N'ExecuteNonQuery', 0),
        (@P, N'ExecuteReader', 1),
        (@P, N'ExecuteScalar', 0),
        (@P, N'ExecuteXml', 0);
END
GO

PRINT N'ExamenDB creada correctamente.';
GO
