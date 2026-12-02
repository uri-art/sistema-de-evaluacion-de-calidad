-- SIGEC v0.3.0 | Identity y bitácora | Ejecutar después de 01-inicial.sql
USE SIGEC_DB;
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;
IF DB_NAME() <> N'SIGEC_DB' THROW 51000, N'Base de datos incorrecta.', 1;
IF OBJECT_ID(N'dbo.Empresas', N'U') IS NULL THROW 51001, N'Ejecuta 01-inicial.sql primero.', 1;
BEGIN TRY
    BEGIN TRANSACTION;
    IF OBJECT_ID(N'dbo.SigecSchemaHistory', N'U') IS NULL
        CREATE TABLE dbo.SigecSchemaHistory (
            VersionScript NVARCHAR(80) NOT NULL PRIMARY KEY,
            AplicadoUtc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
        );
    IF NOT EXISTS (SELECT 1 FROM dbo.SigecSchemaHistory WHERE VersionScript = N'02-seguridad')
    BEGIN
        IF EXISTS (SELECT 1 FROM sys.tables WHERE schema_id = SCHEMA_ID(N'dbo') AND name IN
            (N'AspNetUsers',N'AspNetRoles',N'AspNetUserRoles',N'AspNetUserClaims',N'AspNetRoleClaims',N'AspNetUserLogins',N'AspNetUserTokens',N'Bitacora'))
            THROW 51002, N'Existe un esquema parcial. Revisa antes de ejecutar; no se eliminaron datos.', 1;

        CREATE TABLE dbo.AspNetUsers (
            Id NVARCHAR(128) NOT NULL PRIMARY KEY,
            UserName NVARCHAR(256) NULL,
            NormalizedUserName NVARCHAR(256) NULL,
            Email NVARCHAR(256) NULL,
            NormalizedEmail NVARCHAR(256) NULL,
            EmailConfirmed BIT NOT NULL,
            PasswordHash NVARCHAR(MAX) NULL,
            SecurityStamp NVARCHAR(MAX) NULL,
            ConcurrencyStamp NVARCHAR(MAX) NULL,
            PhoneNumber NVARCHAR(MAX) NULL,
            PhoneNumberConfirmed BIT NOT NULL,
            TwoFactorEnabled BIT NOT NULL,
            LockoutEnd DATETIMEOFFSET NULL,
            LockoutEnabled BIT NOT NULL,
            AccessFailedCount INT NOT NULL,
            Nombre NVARCHAR(150) NOT NULL,
            Activo BIT NOT NULL
        );
        CREATE UNIQUE INDEX UserNameIndex ON dbo.AspNetUsers(NormalizedUserName) WHERE NormalizedUserName IS NOT NULL;
        CREATE INDEX EmailIndex ON dbo.AspNetUsers(NormalizedEmail);
        CREATE TABLE dbo.AspNetRoles (
            Id NVARCHAR(128) NOT NULL PRIMARY KEY,
            Name NVARCHAR(256) NULL,
            NormalizedName NVARCHAR(256) NULL,
            ConcurrencyStamp NVARCHAR(MAX) NULL
        );
        CREATE UNIQUE INDEX RoleNameIndex ON dbo.AspNetRoles(NormalizedName) WHERE NormalizedName IS NOT NULL;
        CREATE TABLE dbo.AspNetUserRoles (
            UserId NVARCHAR(128) NOT NULL REFERENCES dbo.AspNetUsers(Id) ON DELETE CASCADE,
            RoleId NVARCHAR(128) NOT NULL REFERENCES dbo.AspNetRoles(Id) ON DELETE CASCADE,
            PRIMARY KEY(UserId, RoleId)
        );
        CREATE INDEX IX_AspNetUserRoles_RoleId ON dbo.AspNetUserRoles(RoleId);
        CREATE TABLE dbo.AspNetUserClaims (
            Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
            UserId NVARCHAR(128) NOT NULL REFERENCES dbo.AspNetUsers(Id) ON DELETE CASCADE,
            ClaimType NVARCHAR(MAX) NULL, ClaimValue NVARCHAR(MAX) NULL
        );
        CREATE INDEX IX_AspNetUserClaims_UserId ON dbo.AspNetUserClaims(UserId);
        CREATE TABLE dbo.AspNetRoleClaims (
            Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
            RoleId NVARCHAR(128) NOT NULL REFERENCES dbo.AspNetRoles(Id) ON DELETE CASCADE,
            ClaimType NVARCHAR(MAX) NULL, ClaimValue NVARCHAR(MAX) NULL
        );
        CREATE INDEX IX_AspNetRoleClaims_RoleId ON dbo.AspNetRoleClaims(RoleId);
        CREATE TABLE dbo.AspNetUserLogins (
            LoginProvider NVARCHAR(128) NOT NULL,
            ProviderKey NVARCHAR(128) NOT NULL,
            ProviderDisplayName NVARCHAR(MAX) NULL,
            UserId NVARCHAR(128) NOT NULL REFERENCES dbo.AspNetUsers(Id) ON DELETE CASCADE,
            PRIMARY KEY(LoginProvider, ProviderKey)
        );
        CREATE INDEX IX_AspNetUserLogins_UserId ON dbo.AspNetUserLogins(UserId);
        CREATE TABLE dbo.AspNetUserTokens (
            UserId NVARCHAR(128) NOT NULL REFERENCES dbo.AspNetUsers(Id) ON DELETE CASCADE,
            LoginProvider NVARCHAR(128) NOT NULL,
            Name NVARCHAR(128) NOT NULL,
            Value NVARCHAR(MAX) NULL,
            PRIMARY KEY(UserId, LoginProvider, Name)
        );
        CREATE TABLE dbo.Bitacora (
            Id BIGINT IDENTITY(1,1) NOT NULL PRIMARY KEY,
            FechaUtc DATETIME2 NOT NULL,
            Accion NVARCHAR(80) NOT NULL,
            UsuarioId NVARCHAR(128) NULL,
            ObjetivoId NVARCHAR(128) NULL,
            Resultado NVARCHAR(40) NOT NULL
        );
        CREATE INDEX IX_Bitacora_FechaUtc ON dbo.Bitacora(FechaUtc);
        INSERT dbo.AspNetRoles(Id, Name, NormalizedName, ConcurrencyStamp)
        VALUES (CONVERT(NVARCHAR(128), NEWID()), N'Administrador', N'ADMINISTRADOR', CONVERT(NVARCHAR(36), NEWID())),
               (CONVERT(NVARCHAR(128), NEWID()), N'Auditor', N'AUDITOR', CONVERT(NVARCHAR(36), NEWID())),
               (CONVERT(NVARCHAR(128), NEWID()), N'ResponsableEmpresarial', N'RESPONSABLEEMPRESARIAL', CONVERT(NVARCHAR(36), NEWID()));
        INSERT dbo.SigecSchemaHistory(VersionScript) VALUES (N'02-seguridad');
    END;
    COMMIT;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    THROW;
END CATCH;
SELECT VersionScript, AplicadoUtc FROM dbo.SigecSchemaHistory;
SELECT Name AS Rol FROM dbo.AspNetRoles ORDER BY Name;
GO
