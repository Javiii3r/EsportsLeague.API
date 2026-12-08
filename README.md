# EsportsLeague.API

API REST desarrollada en **.NET 8** con **ADO.NET (`Microsoft.Data.SqlClient`)** y **SQL Server** para la gestión integral de una liga de eSports: equipos, jugadores, videojuegos, torneos y partidas.

---

## Propósito de la aplicación

`EsportsLeague.API` permite administrar las entidades principales de una competición de deportes electrónicos mediante operaciones CRUD completas, consultas relacionales entre entidades, filtrado y ordenación dinámica, cálculos estadísticos agregados y manejo centralizado de errores.

---

## Estructura del proyecto

```text
EsportsLeague.API/
├── docker-compose.yml
├── Dockerfile
├── .env                                # Variables de entorno (excluido en .gitignore)
├── README.md
└── EsportsLeague.API/
    ├── Controllers/
    │   ├── EquipoController.cs
    │   ├── JugadorController.cs
    │   ├── VideojuegoController.cs
    │   ├── TorneoController.cs
    │   └── PartidaController.cs
    ├── Middleware/
    │   └── ExceptionHandlingMiddleware.cs
    ├── Models/
    │   ├── EntityBase.cs
    │   ├── Equipo.cs
    │   ├── Jugador.cs
    │   ├── Videojuego.cs
    │   ├── Torneo.cs
    │   └── Partida.cs
    ├── Repositories/
    │   ├── Equipos/ (IEquipoRepository.cs, EquipoRepository.cs)
    │   ├── Jugadores/ (IJugadorRepository.cs, JugadorRepository.cs)
    │   ├── Videojuegos/ (IVideojuegoRepository.cs, VideojuegoRepository.cs)
    │   ├── Torneos/ (ITorneoRepository.cs, TorneoRepository.cs)
    │   └── Partidas/ (IPartidaRepository.cs, PartidaRepository.cs)
    ├── db/
    │   ├── CreateSchema.sql
    │   └── SeedData.sql
    ├── Program.cs
    ├── appsettings.json
    └── appsettings.Development.json
```

---

## Modelo de datos y validaciones

Todas las entidades heredan de `EntityBase` (`Id`):

- **Equipo**: `Nombre` (obligatorio), `FechaCreacion`, `Presupuesto` (`> 0`), `PosicionClasificacion`, `Activo`.
- **Jugador**: `Nombre`, `Nick` (obligatorio), `Edad` (`>= 16` en BD), `Rol`, `Salario` (`> 0`), `EsTitular`, `EquipoId` (FK a `Equipos`).
- **Videojuego**: `Nombre` (obligatorio), `Tematica`, `AnoLanzamiento` (`> 1970`), `EsMultijugador`, `EsCompetitivo`.
- **Torneo**: `Nombre` (obligatorio), `Localizacion`, `FechaInicio`, `FechaFin` (`>= FechaInicio`), `Premio` (`>= 0`), `EsPresencial`, `VideojuegoId` (FK a `Videojuegos`).
- **Partida**: `Nombre` (obligatorio), `Presencial`, `FechaInicio`, `FechaFin`, `NumeroJugadores` (`> 0`), `NumeroRondas` (`> 0`), `PuntosLocal`, `PuntosVisitante`, `Finalizada`, `TorneoId` (FK a `Torneos`), `EquipoLocalId` y `EquipoVisitanteId` (FK a `Equipos`, distintos entre sí).

### Tratamiento de errores
`ExceptionHandlingMiddleware` intercepta excepciones no controladas en todo el pipeline:
- `SqlException` con código `547` (clave foránea o `CHECK`) o `2627`/`2601` (duplicados) → **409 Conflict** con mensaje descriptivo.
- Otros errores de SQL Server o excepciones internas → **500 Internal Server Error** con respuesta JSON estructurada.
- Validaciones de entrada en controladores → **400 Bad Request**.
- Recursos inexistentes → **404 Not Found**.

---

## Endpoints disponibles

### Equipos (`/api/equipos`)
- `GET /api/equipos` — Lista de equipos. Filtros: `activo`, `presupuestoMin`, `nombre`. Ordenación: `ordenarPor` (`nombre`, `presupuesto`, `fechaCreacion`), `orden` (`asc`/`desc`).
- `GET /api/equipos/{id}` — Obtener equipo por ID.
- `GET /api/equipos/activos` — Equipos activos.
- `GET /api/equipos/estadisticas` — Total, activos/inactivos y presupuesto total, promedio, máximo y mínimo.
- `POST /api/equipos`, `PUT /api/equipos/{id}`, `DELETE /api/equipos/{id}`

### Jugadores (`/api/jugadores`)
- `GET /api/jugadores` — Lista de jugadores. Filtros: `rol`, `esTitular`, `salarioMin`. Ordenación: `ordenarPor` (`nick`, `nombre`, `salario`, `edad`), `orden` (`asc`/`desc`).
- `GET /api/jugadores/{id}` — Obtener jugador por ID.
- `GET /api/jugadores/equipo/{id}` — Jugadores pertenecientes a un equipo.
- `GET /api/jugadores/estadisticas` — Total, titulares/suplentes, masa salarial total, salario promedio/máximo/mínimo y edad promedio.
- `POST /api/jugadores`, `PUT /api/jugadores/{id}`, `DELETE /api/jugadores/{id}`

### Videojuegos (`/api/videojuegos`)
- `GET /api/videojuegos` — Lista de videojuegos. Filtros: `tematica`, `esCompetitivo`, `anoMin`. Ordenación: `ordenarPor` (`nombre`, `anoLanzamiento`, `tematica`), `orden` (`asc`/`desc`).
- `GET /api/videojuegos/{id}` — Obtener videojuego por ID.
- `GET /api/videojuegos/competitivos` — Videojuegos competitivos.
- `POST /api/videojuegos`, `PUT /api/videojuegos/{id}`, `DELETE /api/videojuegos/{id}`

### Torneos (`/api/torneos`)
- `GET /api/torneos` — Lista de torneos. Filtros: `esPresencial`, `premioMin`, `localizacion`. Ordenación: `ordenarPor` (`nombre`, `premio`, `fechaInicio`), `orden` (`asc`/`desc`).
- `GET /api/torneos/{id}` — Obtener torneo por ID.
- `GET /api/torneos/videojuego/{videojuegoId}` — Torneos de un videojuego.
- `POST /api/torneos`, `PUT /api/torneos/{id}`, `DELETE /api/torneos/{id}`

### Partidas (`/api/partidas`)
- `GET /api/partidas` — Lista de partidas. Filtros: `presencial`, `finalizada`, `numeroRondasMin`. Ordenación: `ordenarPor` (`nombre`, `fechaInicio`, `numeroRondas`), `orden` (`asc`/`desc`).
- `GET /api/partidas/{id}` — Obtener partida por ID.
- `GET /api/partidas/torneo/{torneoId}` — Partidas de un torneo.
- `POST /api/partidas`, `PUT /api/partidas/{id}`, `DELETE /api/partidas/{id}`

---

## Instrucciones de ejecución

### 1. Con Docker Compose (recomendado)
Asegúrate de tener el archivo `.env` en la raíz con:
```env
MSSQL_SA_PASSWORD=EsportsLeague2026!
MSSQL_PORT=1009
API_PORT=9001
```
Levanta los servicios (`sqlserver` y `api`):
```bash
docker compose up -d --build
```
- **API / Swagger:** `http://localhost:9001/swagger`
- **SQL Server:** `localhost,1009`

Ejecuta los scripts `EsportsLeague.API/db/CreateSchema.sql` y `EsportsLeague.API/db/SeedData.sql` contra la instancia de SQL Server para crear la base de datos `EsportsLeagueDb` y cargar los datos iniciales.

### 2. En local con .NET CLI
Con el contenedor de SQL Server levantado en el puerto `1009`:
```bash
dotnet run --project EsportsLeague.API/EsportsLeague.API.csproj
```

### 3. Descargar y ejecutar la imagen desde Docker Hub
Una vez publicada la imagen en Docker Hub, puedes descargarla y levantar el contenedor directamente con:
```bash
docker pull <tu-usuario-dockerhub>/esportsleague-api:latest
docker run -d --name esportsleague-api -p 9001:8080 -e ASPNETCORE_ENVIRONMENT=Development -e ConnectionStrings__DefaultConnection="Server=host.docker.internal,1009;Database=EsportsLeagueDb;User Id=sa;Password=EsportsLeague2026!;TrustServerCertificate=True;" <tu-usuario-dockerhub>/esportsleague-api:latest
```
