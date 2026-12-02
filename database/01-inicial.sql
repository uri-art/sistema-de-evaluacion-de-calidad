-- SIGEC: esquema inicial de desarrollo, sin datos reales.
USE master;
GO
IF DB_ID(N'SIGEC_DB') IS NULL
    CREATE DATABASE SIGEC_DB;
GO
USE SIGEC_DB;
GO
IF OBJECT_ID(N'dbo.Empresas', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Empresas (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Empresas PRIMARY KEY,
        Nombre NVARCHAR(200) NOT NULL,
        Sector NVARCHAR(100) NOT NULL,
        Actividad NVARCHAR(500) NOT NULL,
        FechaRegistroUtc DATETIME2 NOT NULL CONSTRAINT DF_Empresas_Fecha DEFAULT SYSUTCDATETIME()
    );
END;
GO
SELECT DB_NAME() AS BaseDeDatos, OBJECT_ID(N'dbo.Empresas', N'U') AS TablaEmpresas;
GO
