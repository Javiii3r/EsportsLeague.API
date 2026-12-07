IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'EsportsLeagueDb')
BEGIN
    CREATE DATABASE [EsportsLeagueDb];
END
GO

USE [EsportsLeagueDb];

ALTER DATABASE SCOPED CONFIGURATION SET IDENTITY_CACHE = OFF;

GO

DROP TABLE IF EXISTS dbo.Partidas;
DROP TABLE IF EXISTS dbo.Torneos;
DROP TABLE IF EXISTS dbo.Jugadores;
DROP TABLE IF EXISTS dbo.Equipos;
DROP TABLE IF EXISTS dbo.Videojuegos;
GO

CREATE TABLE dbo.Videojuegos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Tematica NVARCHAR(80) NOT NULL,
    AnoLanzamiento INT NOT NULL,
    EsMultijugador BIT NOT NULL DEFAULT 1,
    EsCompetitivo BIT NOT NULL DEFAULT 1
);
GO

CREATE TABLE dbo.Equipos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    FechaCreacion DATETIME2 NOT NULL DEFAULT GETDATE(),
    Presupuesto DECIMAL(12,2) NOT NULL CHECK (Presupuesto >= 0),
    PosicionClasificacion NVARCHAR(50) NOT NULL,
    Activo BIT NOT NULL DEFAULT 1
);
GO

CREATE TABLE dbo.Jugadores (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Nick NVARCHAR(50) NOT NULL,
    Edad INT NOT NULL CHECK (Edad >= 16),
    Rol NVARCHAR(50) NOT NULL,
    Salario DECIMAL(10,2) NOT NULL CHECK (Salario >= 0),
    EsTitular BIT NOT NULL DEFAULT 0,
    EquipoId INT NOT NULL,
    CONSTRAINT FK_Jugadores_Equipos FOREIGN KEY (EquipoId) REFERENCES dbo.Equipos(Id) ON DELETE CASCADE
);
GO

CREATE TABLE dbo.Torneos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(120) NOT NULL,
    Localizacion NVARCHAR(100) NOT NULL,
    FechaInicio DATETIME2 NOT NULL,
    FechaFin DATETIME2 NOT NULL,
    Premio DECIMAL(12,2) NOT NULL CHECK (Premio >= 0),
    EsPresencial BIT NOT NULL DEFAULT 1,
    VideojuegoId INT NOT NULL,
    CONSTRAINT FK_Torneos_Videojuegos FOREIGN KEY (VideojuegoId) REFERENCES dbo.Videojuegos(Id)
);
GO

CREATE TABLE dbo.Partidas (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(120) NOT NULL,
    Presencial BIT NOT NULL DEFAULT 0,
    FechaInicio DATETIME2 NOT NULL,
    FechaFin DATETIME2 NOT NULL,
    NumeroJugadores INT NOT NULL,
    NumeroRondas INT NOT NULL,
    PuntosLocal INT NOT NULL DEFAULT 0,
    PuntosVisitante INT NOT NULL DEFAULT 0,
    Finalizada BIT NOT NULL DEFAULT 0,
    TorneoId INT NOT NULL,
    EquipoLocalId INT NOT NULL,
    EquipoVisitanteId INT NOT NULL,
    CONSTRAINT FK_Partidas_Torneos FOREIGN KEY (TorneoId) REFERENCES dbo.Torneos(Id),
    CONSTRAINT FK_Partidas_EquipoLocal FOREIGN KEY (EquipoLocalId) REFERENCES dbo.Equipos(Id),
    CONSTRAINT FK_Partidas_EquipoVisitante FOREIGN KEY (EquipoVisitanteId) REFERENCES dbo.Equipos(Id)
);
GO