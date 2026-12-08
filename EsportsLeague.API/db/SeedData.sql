USE [EsportsLeagueDb];
GO

INSERT INTO dbo.Videojuegos (Nombre, Tematica, AnoLanzamiento, EsMultijugador, EsCompetitivo)
VALUES 
    ('League of Legends', 'MOBA', 2009, 1, 1),
    ('Valorant', 'Shooter Táctico', 2020, 1, 1);
GO

INSERT INTO dbo.Equipos (Nombre, FechaCreacion, Presupuesto, PosicionClasificacion, Activo)
VALUES 
    ('KOI Esports', '2021-12-15', 250000.00, '1º', 1),
    ('Team Heretics', '2016-08-24', 300000.00, '2º', 1),
    ('GIANTX', '2008-05-10', 180000.00, '3º', 1);
GO

INSERT INTO dbo.Jugadores (Nombre, Nick, Edad, Rol, Salario, EsTitular, EquipoId)
VALUES 
    ('Javier Prades', 'Elyoya', 24, 'Jungla', 8500.00, 1, 1),
    ('Álvaro Fernández', 'Alvaro', 21, 'Support', 5200.00, 1, 1),
    ('Victor Lirola', 'Flakked', 23, 'ADC', 7800.00, 1, 2),
    ('Marc Robert', 'CaedrelSub', 25, 'Mid', 4000.00, 0, 2),
    ('Antonio Espinosa', 'Th3Antonio', 25, 'Top', 6000.00, 1, 3);
GO

INSERT INTO dbo.Torneos (Nombre, Localizacion, FechaInicio, FechaFin, Premio, EsPresencial, VideojuegoId)
VALUES 
    ('Superliga Primavera 2026', 'Madrid', '2026-01-20', '2026-04-15', 50000.00, 1, 1),
    ('Valorant Challengers Spain', 'Barcelona', '2026-02-10', '2026-05-01', 35000.00, 1, 2);
GO

INSERT INTO dbo.Partidas (Nombre, Presencial, FechaInicio, FechaFin, NumeroJugadores, NumeroRondas, PuntosLocal, PuntosVisitante, Finalizada, TorneoId, EquipoLocalId, EquipoVisitanteId)
VALUES 
    ('Jornada 1 - KOI vs Heretics', 1, '2026-01-20 18:00:00', '2026-01-20 19:30:00', 10, 3, 2, 1, 1, 1, 1, 2),
    ('Jornada 2 - Heretics vs GIANTX', 0, '2026-01-27 20:00:00', '2026-01-27 21:15:00', 10, 3, 0, 0, 0, 1, 2, 3);
GO