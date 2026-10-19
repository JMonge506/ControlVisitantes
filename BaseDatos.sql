
CREATE DATABASE ControlVisitantes;
GO

USE ControlVisitantes;
GO

CREATE TABLE dbo.Ingresos (
    IdIngreso INT IDENTITY(1,1) PRIMARY KEY,
    FechaIngreso DATETIME NOT NULL DEFAULT GETDATE(),
    TipoVisitante VARCHAR(20) NOT NULL,
    CantidadPersonas INT NOT NULL,
    TarifaPorPersona DECIMAL(10,2) NOT NULL,
    MontoTotal DECIMAL(10,2) NOT NULL,
    MetodoPago VARCHAR(20) NOT NULL
);
GO
