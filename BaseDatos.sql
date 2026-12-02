/*
    SISTEMA: ControlVisitantes
    INSTALACION DESDE CERO

    IMPORTANTE:
    - Este script ELIMINA completamente la base de datos ControlVisitantes
      si ya existe y la vuelve a crear.
    - Se perderan todos los datos que existan actualmente en esa base de datos.
    - Cierre la aplicacion antes de ejecutar este script.
    - Ejecute el script completo desde SQL Server Management Studio (SSMS).
    - Las cuentas de usuario se crearan posteriormente desde la aplicacion.
      No se almacenan contrasenas en texto plano ni se crean cuentas predeterminadas.
*/

USE master;
GO

IF DB_ID(N'ControlVisitantes') IS NOT NULL
BEGIN
    ALTER DATABASE ControlVisitantes
    SET SINGLE_USER WITH ROLLBACK IMMEDIATE;

    DROP DATABASE ControlVisitantes;
END;
GO

CREATE DATABASE ControlVisitantes;
GO

USE ControlVisitantes;
GO

/* ============================================================
   1. ROLES
   ============================================================ */
CREATE TABLE dbo.Roles
(
    IdRol INT IDENTITY(1,1) NOT NULL,
    NombreRol NVARCHAR(50) NOT NULL,
    Descripcion NVARCHAR(150) NULL,
    CONSTRAINT PK_Roles PRIMARY KEY (IdRol),
    CONSTRAINT UQ_Roles_NombreRol UNIQUE (NombreRol)
);
GO

INSERT INTO dbo.Roles (NombreRol, Descripcion)
VALUES (N'Encargado', N'Puede registrar, consultar, modificar y anular ingresos, consultar reportes y administrar usuarios.');
GO

/* ============================================================
   2. USUARIOS
   Las contrasenas se guardaran como hash y salt desde C#.
   HashContrasena: PBKDF2-HMAC-SHA256, 32 bytes.
   Salt: 16 bytes aleatorios.
   Iteraciones: cantidad usada para derivar el hash.
   ============================================================ */
CREATE TABLE dbo.Usuarios
(
    IdUsuario INT IDENTITY(1,1) NOT NULL,
    NombreCompleto NVARCHAR(100) NOT NULL,
    NombreUsuario NVARCHAR(50) NOT NULL,
    HashContrasena VARBINARY(32) NOT NULL,
    Salt VARBINARY(16) NOT NULL,
    Iteraciones INT NOT NULL,
    IdRol INT NOT NULL,
    Activo BIT NOT NULL CONSTRAINT DF_Usuarios_Activo DEFAULT (1),
    FechaCreacion DATETIME2(0) NOT NULL CONSTRAINT DF_Usuarios_FechaCreacion DEFAULT (SYSDATETIME()),
    UltimoAcceso DATETIME2(0) NULL,

    CONSTRAINT PK_Usuarios PRIMARY KEY (IdUsuario),
    CONSTRAINT UQ_Usuarios_NombreUsuario UNIQUE (NombreUsuario),
    CONSTRAINT CK_Usuarios_Iteraciones CHECK (Iteraciones > 0),
    CONSTRAINT FK_Usuarios_Roles FOREIGN KEY (IdRol)
        REFERENCES dbo.Roles (IdRol)
);
GO

/* ============================================================
   3. TIPOS DE VISITANTE
   La tarifa se administra aqui. Ingresos guarda tambien una
   copia de la tarifa aplicada para conservar el dato historico.
   ============================================================ */
CREATE TABLE dbo.TiposVisitante
(
    IdTipoVisitante INT IDENTITY(1,1) NOT NULL,
    Nombre NVARCHAR(30) NOT NULL,
    Tarifa DECIMAL(10,2) NOT NULL,
    Activo BIT NOT NULL CONSTRAINT DF_TiposVisitante_Activo DEFAULT (1),

    CONSTRAINT PK_TiposVisitante PRIMARY KEY (IdTipoVisitante),
    CONSTRAINT UQ_TiposVisitante_Nombre UNIQUE (Nombre),
    CONSTRAINT CK_TiposVisitante_Tarifa CHECK (Tarifa > 0)
);
GO

INSERT INTO dbo.TiposVisitante (Nombre, Tarifa)
VALUES
    (N'Nacional', 1500.00),
    (N'Extranjero', 3000.00);
GO

/* ============================================================
   4. METODOS DE PAGO
   ============================================================ */
CREATE TABLE dbo.MetodosPago
(
    IdMetodoPago INT IDENTITY(1,1) NOT NULL,
    Nombre NVARCHAR(40) NOT NULL,
    Activo BIT NOT NULL CONSTRAINT DF_MetodosPago_Activo DEFAULT (1),

    CONSTRAINT PK_MetodosPago PRIMARY KEY (IdMetodoPago),
    CONSTRAINT UQ_MetodosPago_Nombre UNIQUE (Nombre)
);
GO

INSERT INTO dbo.MetodosPago (Nombre)
VALUES
    (N'Efectivo'),
    (N'SINPE Móvil');
GO

/* ============================================================
   5. INGRESOS
   MontoTotal es calculado por SQL Server a partir de la cantidad
   y la tarifa aplicada. No se debe enviar en un INSERT.
   IdUsuarioRegistro identifica quien creo el ingreso.
   Las anulaciones son logicas: no se elimina el registro.
   ============================================================ */
CREATE TABLE dbo.Ingresos
(
    IdIngreso INT IDENTITY(1,1) NOT NULL,
    FechaIngreso DATETIME2(0) NOT NULL CONSTRAINT DF_Ingresos_FechaIngreso DEFAULT (SYSDATETIME()),
    IdTipoVisitante INT NOT NULL,
    CantidadPersonas INT NOT NULL,
    TarifaPorPersona DECIMAL(10,2) NOT NULL,
    MontoTotal AS (CONVERT(DECIMAL(12,2), CantidadPersonas * TarifaPorPersona)) PERSISTED,
    IdMetodoPago INT NOT NULL,
    IdUsuarioRegistro INT NOT NULL,
    Estado NVARCHAR(15) NOT NULL CONSTRAINT DF_Ingresos_Estado DEFAULT (N'Activo'),
    FechaAnulacion DATETIME2(0) NULL,
    IdUsuarioAnulacion INT NULL,

    CONSTRAINT PK_Ingresos PRIMARY KEY (IdIngreso),
    CONSTRAINT CK_Ingresos_Cantidad CHECK (CantidadPersonas > 0),
    CONSTRAINT CK_Ingresos_Tarifa CHECK (TarifaPorPersona > 0),
    CONSTRAINT CK_Ingresos_Estado CHECK (Estado IN (N'Activo', N'Anulado')),
    CONSTRAINT CK_Ingresos_Anulacion CHECK
    (
        (Estado = N'Activo' AND FechaAnulacion IS NULL AND IdUsuarioAnulacion IS NULL)
        OR
        (Estado = N'Anulado' AND FechaAnulacion IS NOT NULL AND IdUsuarioAnulacion IS NOT NULL)
    ),
    CONSTRAINT FK_Ingresos_TiposVisitante FOREIGN KEY (IdTipoVisitante)
        REFERENCES dbo.TiposVisitante (IdTipoVisitante),
    CONSTRAINT FK_Ingresos_MetodosPago FOREIGN KEY (IdMetodoPago)
        REFERENCES dbo.MetodosPago (IdMetodoPago),
    CONSTRAINT FK_Ingresos_UsuarioRegistro FOREIGN KEY (IdUsuarioRegistro)
        REFERENCES dbo.Usuarios (IdUsuario),
    CONSTRAINT FK_Ingresos_UsuarioAnulacion FOREIGN KEY (IdUsuarioAnulacion)
        REFERENCES dbo.Usuarios (IdUsuario)
);
GO

/* ============================================================
   6. BITACORA DEL SISTEMA
   Registra acciones realizadas desde la aplicacion.
   IdUsuario puede ser NULL para intentos de acceso fallidos
   cuando el usuario no ha sido autenticado.
   ============================================================ */
CREATE TABLE dbo.BitacoraSistema
(
    IdBitacora BIGINT IDENTITY(1,1) NOT NULL,
    IdUsuario INT NULL,
    UsuarioIngresado NVARCHAR(50) NULL,
    FechaHora DATETIME2(0) NOT NULL CONSTRAINT DF_Bitacora_FechaHora DEFAULT (SYSDATETIME()),
    Accion NVARCHAR(40) NOT NULL,
    TablaAfectada NVARCHAR(50) NULL,
    IdRegistroAfectado INT NULL,
    Resultado NVARCHAR(15) NOT NULL CONSTRAINT DF_Bitacora_Resultado DEFAULT (N'Exitoso'),
    Descripcion NVARCHAR(500) NULL,

    CONSTRAINT PK_BitacoraSistema PRIMARY KEY (IdBitacora),
    CONSTRAINT CK_Bitacora_Resultado CHECK (Resultado IN (N'Exitoso', N'Fallido')),
    CONSTRAINT FK_Bitacora_Usuarios FOREIGN KEY (IdUsuario)
        REFERENCES dbo.Usuarios (IdUsuario)
);
GO

/* ============================================================
   7. INDICES PARA CONSULTAS Y REPORTES
   ============================================================ */
CREATE INDEX IX_Ingresos_FechaIngreso
    ON dbo.Ingresos (FechaIngreso);
GO

CREATE INDEX IX_Ingresos_IdUsuarioRegistro
    ON dbo.Ingresos (IdUsuarioRegistro);
GO

CREATE INDEX IX_Ingresos_Estado
    ON dbo.Ingresos (Estado);
GO

CREATE INDEX IX_BitacoraSistema_FechaHora
    ON dbo.BitacoraSistema (FechaHora);
GO

CREATE INDEX IX_BitacoraSistema_IdUsuario
    ON dbo.BitacoraSistema (IdUsuario);
GO

/* ============================================================
   8. VISTA PARA CONSULTAR INGRESOS CON SUS DESCRIPCIONES
   ============================================================ */
CREATE VIEW dbo.vw_IngresosDetalle
AS
SELECT
    i.IdIngreso,
    i.FechaIngreso,
    tv.Nombre AS TipoVisitante,
    i.CantidadPersonas,
    i.TarifaPorPersona,
    i.MontoTotal,
    mp.Nombre AS MetodoPago,
    i.Estado,
    i.IdUsuarioRegistro,
    ur.NombreCompleto AS NombreUsuarioRegistro,
    ur.NombreUsuario AS UsuarioRegistro,
    i.FechaAnulacion,
    i.IdUsuarioAnulacion,
    ua.NombreCompleto AS NombreUsuarioAnulacion
FROM dbo.Ingresos AS i
INNER JOIN dbo.TiposVisitante AS tv
    ON i.IdTipoVisitante = tv.IdTipoVisitante
INNER JOIN dbo.MetodosPago AS mp
    ON i.IdMetodoPago = mp.IdMetodoPago
INNER JOIN dbo.Usuarios AS ur
    ON i.IdUsuarioRegistro = ur.IdUsuario
LEFT JOIN dbo.Usuarios AS ua
    ON i.IdUsuarioAnulacion = ua.IdUsuario;
GO

/* ============================================================
   9. VERIFICACION DE LA INSTALACION
   ============================================================ */
SELECT
    t.name AS NombreTabla,
    SUM(p.rows) AS CantidadRegistros
FROM sys.tables AS t
LEFT JOIN sys.partitions AS p
    ON t.object_id = p.object_id
    AND p.index_id IN (0, 1)
GROUP BY t.name
ORDER BY t.name;
GO

SELECT IdRol, NombreRol, Descripcion
FROM dbo.Roles;
GO

SELECT IdTipoVisitante, Nombre, Tarifa, Activo
FROM dbo.TiposVisitante;
GO

SELECT IdMetodoPago, Nombre, Activo
FROM dbo.MetodosPago;
GO

PRINT N'La base de datos ControlVisitantes fue creada correctamente.';
GO
