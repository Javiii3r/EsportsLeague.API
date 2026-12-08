<div align="center">

# 🏆 EsportsLeague.API

### Plataforma RESTful para la Gestión Integral de Ligas, Equipos, Jugadores y Torneos de eSports

![.NET 8.0](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C# 12](https://img.shields.io/badge/C%23-12-239120?style=for-the-badge&logo=csharp&logoColor=white)
![SQL Server 2022](https://img.shields.io/badge/SQL%20Server-2022-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![Docker Compose](https://img.shields.io/badge/Docker%20Compose-2496ED?style=for-the-badge&logo=docker&logoColor=white)
![Docker Hub](https://img.shields.io/badge/Docker%20Hub-javiilooppez-0db7ed?style=for-the-badge&logo=docker&logoColor=white)
![Swagger / OpenAPI](https://img.shields.io/badge/Swagger-OpenAPI-85EA2D?style=for-the-badge&logo=swagger&logoColor=black)
![License MIT](https://img.shields.io/badge/License-MIT-yellow?style=for-the-badge)

<p>
  Web API RESTful desarrollada con <strong>.NET 8</strong> y <strong>ADO.NET (Microsoft.Data.SqlClient)</strong> sobre <strong>SQL Server 2022</strong> en contenedores Docker. Diseñada bajo arquitectura por capas, consultas SQL parametrizadas, manejo global de excepciones, filtrado/ordenación dinámica y endpoints estadísticos agregados.
</p>

[🐳 Imagen en Docker Hub](https://hub.docker.com/r/javiilooppez/esportsleague-api) • [💻 Repositorio GitHub](https://github.com/Javiii3r)

</div>

---

## 📑 Índice

- [🎯 Sobre el Proyecto y Modelo de Datos](#-sobre-el-proyecto-y-modelo-de-datos)
- [⚙️ Características Técnicas y Endpoints de la API](#️-características-técnicas-y-endpoints-de-la-api)
- [🛠️ Stack Tecnológico](#️-stack-tecnológico)
- [🐳 Despliegue con Docker y Docker Hub](#-despliegue-con-docker-y-docker-hub)
- [🏗️ Arquitectura del Sistema y Estructura del Directorio](#️-arquitectura-del-sistema-y-estructura-del-directorio)
- [📸 Evidencias de Pruebas y Despliegue](#-evidencias-de-pruebas-y-despliegue)
- [📄 Licencia y Autor](#-licencia-y-autor)

---

## 🎯 Sobre el Proyecto y Modelo de Datos

**EsportsLeague.API** modela la operativa completa de una liga profesional de deportes electrónicos, gestionando cinco entidades relacionales persistidas en la base de datos `EsportsLeagueDb`:

- **Equipo (`dbo.Equipos`)**: Clubes participantes con presupuesto, posición en la clasificación, fecha de creación y estado activo/inactivo.
- **Jugador (`dbo.Jugadores`)**: Integrantes asignados a un equipo (`EquipoId`), con nick competitivo, edad mínima (`>= 16`), rol, salario y condición de titular o suplente.
- **Videojuego (`dbo.Videojuegos`)**: Títulos oficiales de la liga con temática, año de lanzamiento, modo multijugador y carácter competitivo.
- **Torneo (`dbo.Torneos`)**: Competiciones asociadas a un videojuego (`VideojuegoId`), con localización, rango de fechas, premio económico y modalidad presencial/online.
- **Partida (`dbo.Partidas`)**: Enfrentamientos dentro de un torneo (`TorneoId`) entre un equipo local (`EquipoLocalId`) y un equipo visitante (`EquipoVisitanteId`), con control de rondas, jugadores y marcador.

### Diagrama Entidad-Relación

```mermaid
erDiagram
    EQUIPOS ||--o{ JUGADORES : "tiene (EquipoId)"
    VIDEOJUEGOS ||--o{ TORNEOS : "aloja (VideojuegoId)"
    TORNEOS ||--o{ PARTIDAS : "incluye (TorneoId)"
    EQUIPOS ||--o{ PARTIDAS : "juega como local (EquipoLocalId)"
    EQUIPOS ||--o{ PARTIDAS : "juega como visitante (EquipoVisitanteId)"

    EQUIPOS {
        int Id PK
        nvarchar Nombre
        datetime2 FechaCreacion
        decimal Presupuesto
        nvarchar PosicionClasificacion
        bit Activo
    }

    JUGADORES {
        int Id PK
        nvarchar Nombre
        nvarchar Nick
        int Edad
        nvarchar Rol
        decimal Salario
        bit EsTitular
        int EquipoId FK
    }

    VIDEOJUEGOS {
        int Id PK
        nvarchar Nombre
        nvarchar Tematica
        int AnoLanzamiento
        bit EsMultijugador
        bit EsCompetitivo
    }

    TORNEOS {
        int Id PK
        nvarchar Nombre
        nvarchar Localizacion
        datetime2 FechaInicio
        datetime2 FechaFin
        decimal Premio
        bit EsPresencial
        int VideojuegoId FK
    }

    PARTIDAS {
        int Id PK
        nvarchar Nombre
        bit Presencial
        datetime2 FechaInicio
        datetime2 FechaFin
        int NumeroJugadores
        int NumeroRondas
        int PuntosLocal
        int PuntosVisitante
        bit Finalizada
        int TorneoId FK
        int EquipoLocalId FK
        int EquipoVisitanteId FK
    }
```

---

## ⚙️ Características Técnicas y Endpoints de la API

### Arquitectura y Control de Errores
- **Separación de responsabilidades**: Los controladores (`Controllers/`) delegan el acceso a datos en repositorios asíncronos (`Repositories/`) inyectados mediante `AddScoped` en `Program.cs`.
- **ADO.NET puro y seguro**: Todos los repositorios utilizan `SqlConnection`, `SqlCommand` con parámetros SQL (`@Id`, `@Nombre`, etc.) y lectura posicional con `SqlDataReader`.
- **Middleware global de excepciones (`ExceptionHandlingMiddleware`)**:
  - `400 Bad Request`: Validaciones de entrada en controladores (campos obligatorios, rangos numéricos, fechas coherentes, equipos distintos en una partida).
  - `404 Not Found`: Recurso inexistente al consultar, actualizar o eliminar por `Id`.
  - `409 Conflict`: Captura de `SqlException` por violación de clave foránea o restricción `CHECK` (código `547`) y claves únicas duplicadas (`2627` / `2601`).
  - `500 Internal Server Error`: Respuesta JSON uniforme para errores de conexión SQL o excepciones inesperadas.

### Endpoints por Controlador

#### 1. Equipos (`/api/equipos`)
| Método | Ruta | Descripción | Parámetros `[FromQuery]` |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/equipos` | Lista todos los equipos con filtrado y ordenación | `activo`, `presupuestoMin`, `nombre`, `ordenarPor` (`nombre`, `presupuesto`, `fechaCreacion`), `orden` (`asc`/`desc`) |
| `GET` | `/api/equipos/{id}` | Obtiene un equipo por su ID | — |
| `GET` | `/api/equipos/activos` | Devuelve los equipos con `Activo == true` | — |
| `GET` | `/api/equipos/estadisticas` | Estadísticas: total, activos/inactivos, presupuesto total, promedio, máximo y mínimo | — |
| `POST` | `/api/equipos` | Crea un nuevo equipo (`Nombre` obligatorio, `Presupuesto > 0`) | — |
| `PUT` | `/api/equipos/{id}` | Actualiza un equipo existente | — |
| `DELETE` | `/api/equipos/{id}` | Elimina un equipo por su ID | — |

#### 2. Jugadores (`/api/jugadores`)
| Método | Ruta | Descripción | Parámetros `[FromQuery]` |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/jugadores` | Lista todos los jugadores con filtrado y ordenación | `rol`, `esTitular`, `salarioMin`, `ordenarPor` (`nick`, `nombre`, `salario`, `edad`), `orden` (`asc`/`desc`) |
| `GET` | `/api/jugadores/{id}` | Obtiene un jugador por su ID | — |
| `GET` | `/api/jugadores/equipo/{id}` | Lista los jugadores pertenecientes a un equipo | — |
| `GET` | `/api/jugadores/estadisticas` | Estadísticas: total, titulares/suplentes, masa salarial, salario promedio/máximo/mínimo y edad promedio | — |
| `POST` | `/api/jugadores` | Crea un nuevo jugador (`Nick` obligatorio, `Salario > 0`) | — |
| `PUT` | `/api/jugadores/{id}` | Actualiza un jugador existente | — |
| `DELETE` | `/api/jugadores/{id}` | Elimina un jugador por su ID | — |

#### 3. Videojuegos (`/api/videojuegos`)
| Método | Ruta | Descripción | Parámetros `[FromQuery]` |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/videojuegos` | Lista todos los videojuegos con filtrado y ordenación | `tematica`, `esCompetitivo`, `anoMin`, `ordenarPor` (`nombre`, `anoLanzamiento`, `tematica`), `orden` (`asc`/`desc`) |
| `GET` | `/api/videojuegos/{id}` | Obtiene un videojuego por su ID | — |
| `GET` | `/api/videojuegos/competitivos` | Devuelve los videojuegos con `EsCompetitivo == true` | — |
| `POST` | `/api/videojuegos` | Crea un videojuego (`Nombre` obligatorio, `AnoLanzamiento > 1970`) | — |
| `PUT` | `/api/videojuegos/{id}` | Actualiza un videojuego existente | — |
| `DELETE` | `/api/videojuegos/{id}` | Elimina un videojuego por su ID | — |

#### 4. Torneos (`/api/torneos`)
| Método | Ruta | Descripción | Parámetros `[FromQuery]` |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/torneos` | Lista todos los torneos con filtrado y ordenación | `esPresencial`, `premioMin`, `localizacion`, `ordenarPor` (`nombre`, `premio`, `fechaInicio`), `orden` (`asc`/`desc`) |
| `GET` | `/api/torneos/{id}` | Obtiene un torneo por su ID | — |
| `GET` | `/api/torneos/videojuego/{videojuegoId}` | Filtra los torneos asociados a un videojuego | — |
| `POST` | `/api/torneos` | Crea un torneo (`Nombre` obligatorio, `Premio >= 0`, `FechaFin >= FechaInicio`) | — |
| `PUT` | `/api/torneos/{id}` | Actualiza un torneo existente | — |
| `DELETE` | `/api/torneos/{id}` | Elimina un torneo por su ID | — |

#### 5. Partidas (`/api/partidas`)
| Método | Ruta | Descripción | Parámetros `[FromQuery]` |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/partidas` | Lista todas las partidas con filtrado y ordenación | `presencial`, `finalizada`, `numeroRondasMin`, `ordenarPor` (`nombre`, `fechaInicio`, `numeroRondas`), `orden` (`asc`/`desc`) |
| `GET` | `/api/partidas/{id}` | Obtiene una partida por su ID | — |
| `GET` | `/api/partidas/torneo/{torneoId}` | Filtra las partidas pertenecientes a un torneo | — |
| `POST` | `/api/partidas` | Crea una partida (`Nombre` obligatorio, equipos distintos, `NumeroJugadores > 0`, `NumeroRondas > 0`) | — |
| `PUT` | `/api/partidas/{id}` | Actualiza una partida existente | — |
| `DELETE` | `/api/partidas/{id}` | Elimina una partida por su ID | — |

---

## 🛠️ Stack Tecnológico

| Capa | Tecnología | Propósito |
| :--- | :--- | :--- |
| **Framework Backend** | .NET 8.0 / ASP.NET Core Web API | Exposición de endpoints RESTful, enrutamiento, inyección de dependencias y middleware |
| **Lenguaje** | C# 12 | Tipado estricto, nullable reference types y programación asíncrona (`async`/`await`) |
| **Acceso a Datos** | ADO.NET (`Microsoft.Data.SqlClient`) | Consultas SQL parametrizadas y lectura directa con `SqlDataReader` |
| **Base de Datos** | Microsoft SQL Server 2022 | Motor relacional con integridad referencial (`FK`) y restricciones `CHECK` |
| **Contenerización** | Docker & Docker Compose | Orquestación aislada de `api` (imagen en Docker Hub) y `sqlserver` con volumen persistente |
| **Documentación API** | Swagger / OpenAPI (`Swashbuckle.AspNetCore`) | Interfaz interactiva de pruebas y especificación de contratos HTTP |

---

## 🐳 Despliegue con Docker y Docker Hub

### Requisitos previos
- **Docker Desktop** (Windows/macOS) o **Docker Engine + Docker Compose** (Linux).

### 1. Clonar el repositorio y configurar variables de entorno
```bash
git clone https://github.com/Javiii3r/EsportsLeague.API.git
cd EsportsLeague.API
cp .env.example .env
```

Asegúrate de que `.env` contenga las variables requeridas:
```env
MSSQL_SA_PASSWORD=EsportsLeague2026!
MSSQL_PORT=1009
API_PORT=9001
```

### 2. Levantar los contenedores desde Docker Hub
El archivo `docker-compose.yml` descarga directamente la imagen pública `javiilooppez/esportsleague-api:latest` y la conecta con `sqlserver` mediante la red interna de Compose (`Server=sqlserver,1433`):

```bash
docker compose pull
docker compose up -d
```

### 3. Inicializar la base de datos (`EsportsLeagueDb`)
Ejecuta los scripts de esquema y datos semilla dentro del contenedor de SQL Server (o desde SSMS / Azure Data Studio apuntando a `localhost,1009`):

```bash
docker compose cp EsportsLeague.API/db/CreateSchema.sql sqlserver:/tmp/CreateSchema.sql
docker compose cp EsportsLeague.API/db/SeedData.sql sqlserver:/tmp/SeedData.sql

docker compose exec sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "EsportsLeague2026!" -C -i /tmp/CreateSchema.sql
docker compose exec sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "EsportsLeague2026!" -C -i /tmp/SeedData.sql
```

### 4. Accesos del entorno
- **Swagger UI / API**: `http://localhost:9001/swagger`
- **SQL Server**: `localhost,1009` (Base de datos: `EsportsLeagueDb`, Usuario: `sa`)

---

## 🏗️ Arquitectura del Sistema y Estructura del Directorio

### Flujo de Peticiones

```mermaid
flowchart LR
    A["Cliente HTTP / Swagger (:9001)"] --> B["ExceptionHandlingMiddleware"]
    B --> C["Controllers (api/*)"]
    C --> D["Repositories (ADO.NET / SqlClient)"]
    D --> E[("SQL Server 2022 Container (:1433 / :1009)")]
```

### Estructura del Repositorio

```text
EsportsLeague.API/
├── .env.example                          # Plantilla de variables de entorno
├── .gitignore                            # Exclusión de bin/, obj/ y .env
├── docker-compose.yml                    # Orquestación de sqlserver y api (Docker Hub)
├── Dockerfile                            # Build multi-stage .NET 8 (puerto 8080)
├── LICENSE                               # Licencia MIT
├── README.md                             # Documentación técnica del proyecto
└── EsportsLeague.API/
    ├── Controllers/
    │   ├── EquipoController.cs
    │   ├── JugadorController.cs
    │   ├── PartidaController.cs
    │   ├── TorneoController.cs
    │   └── VideojuegoController.cs
    ├── Middleware/
    │   └── ExceptionHandlingMiddleware.cs
    ├── Models/
    │   ├── EntityBase.cs
    │   ├── Equipo.cs
    │   ├── Jugador.cs
    │   ├── Partida.cs
    │   ├── Torneo.cs
    │   └── Videojuego.cs
    ├── Repositories/
    │   ├── Equipos/ (IEquipoRepository.cs, EquipoRepository.cs)
    │   ├── Jugadores/ (IJugadorRepository.cs, JugadorRepository.cs)
    │   ├── Partidas/ (IPartidaRepository.cs, PartidaRepository.cs)
    │   ├── Torneos/ (ITorneoRepository.cs, TorneoRepository.cs)
    │   └── Videojuegos/ (IVideojuegoRepository.cs, VideojuegoRepository.cs)
    ├── db/
    │   ├── CreateSchema.sql
    │   └── SeedData.sql
    ├── Evidencias/                       # Capturas de pruebas, Docker y Gitflow
    ├── appsettings.json
    ├── appsettings.Development.json
    ├── EsportsLeague.API.csproj
    └── Program.cs
```

---

## 📸 Evidencias de Pruebas y Despliegue

Las capturas completas de validación (CRUD completo, filtros y ordenaciones, consultas relacionales, estadísticas, errores `404`/`409`, Docker Compose, Docker Hub y Gitflow) se encuentran en `EsportsLeague.API/Evidencias/`:

<div align="center">

### Publicación y descarga en Docker Hub
![Push y Pull en Docker Hub](EsportsLeague.API/Evidencias/dockerhub_push_pull.png)

### Orquestación con Docker Compose
![Docker Compose Up y PS](EsportsLeague.API/Evidencias/docker_compose_up_ps.png)

### Pruebas de Endpoints en Swagger (`GET /api/equipos`)
![Swagger GET Equipos 200](EsportsLeague.API/Evidencias/Equipo_get_entidades_200.png)

</div>

---

## 📄 Licencia y Autor

Este proyecto está distribuido bajo la licencia **MIT**. Consulta el archivo [LICENSE](LICENSE) para más información.

<div align="center">

| Autor | Perfil GitHub | Rol |
| :---: | :---: | :---: |
| <img src="https://avatars.githubusercontent.com/u/232877625?v=4" width="80" style="border-radius: 50%;" /><br>**Javier López** | [@Javiii3r](https://github.com/Javiii3r) | Backend & Full Stack Developer |

</div>
