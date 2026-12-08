using Microsoft.AspNetCore.Mvc;
using Models;
using Repositories;

namespace EsportsLeague.API.Controllers;

[ApiController]
[Route("api/jugadores")]
public class JugadorController : ControllerBase
{
    private readonly IJugadorRepository _repository;

    public JugadorController(IJugadorRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Jugador>>> ObtenerTodos(
        [FromQuery] string? rol,
        [FromQuery] bool? esTitular,
        [FromQuery] decimal? salarioMin,
        [FromQuery] string? ordenarPor,
        [FromQuery] string? orden = "asc")
    {
        var jugadores = await _repository.GetAllAsync();
        IEnumerable<Jugador> query = jugadores;

        if (!string.IsNullOrWhiteSpace(rol))
            query = query.Where(j => j.Rol.Contains(rol, StringComparison.OrdinalIgnoreCase));

        if (esTitular.HasValue)
            query = query.Where(j => j.EsTitular == esTitular.Value);

        if (salarioMin.HasValue)
            query = query.Where(j => j.Salario >= salarioMin.Value);

        bool desc = string.Equals(orden, "desc", StringComparison.OrdinalIgnoreCase);
        query = ordenarPor?.ToLowerInvariant() switch
        {
            "nick" => desc ? query.OrderByDescending(j => j.Nick) : query.OrderBy(j => j.Nick),
            "nombre" => desc ? query.OrderByDescending(j => j.Nombre) : query.OrderBy(j => j.Nombre),
            "salario" => desc ? query.OrderByDescending(j => j.Salario) : query.OrderBy(j => j.Salario),
            "edad" => desc ? query.OrderByDescending(j => j.Edad) : query.OrderBy(j => j.Edad),
            _ => desc ? query.OrderByDescending(j => j.Id) : query.OrderBy(j => j.Id)
        };

        return Ok(query.ToList());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Jugador>> ObtenerPorId(int id)
    {
        var jugador = await _repository.GetByIdAsync(id);

        if (jugador is null)
            return NotFound();

        return Ok(jugador);
    }

    [HttpGet("equipo/{id:int}")]
    public async Task<ActionResult<IEnumerable<Jugador>>> ObtenerPorEquipo(int id)
    {
        var jugadores = await _repository.GetAllAsync();
        var deEquipo = jugadores.Where(j => j.EquipoId == id).ToList();
        return Ok(deEquipo);
    }

    [HttpGet("estadisticas")]
    public async Task<ActionResult<object>> ObtenerEstadisticas()
    {
        var jugadores = await _repository.GetAllAsync();

        if (jugadores.Count == 0)
        {
            return Ok(new
            {
                TotalJugadores = 0,
                JugadoresTitulares = 0,
                JugadoresSuplentes = 0,
                MasaSalarialTotal = 0m,
                SalarioPromedio = 0m,
                SalarioMaximo = 0m,
                SalarioMinimo = 0m,
                EdadPromedio = 0.0
            });
        }

        return Ok(new
        {
            TotalJugadores = jugadores.Count,
            JugadoresTitulares = jugadores.Count(j => j.EsTitular),
            JugadoresSuplentes = jugadores.Count(j => !j.EsTitular),
            MasaSalarialTotal = jugadores.Sum(j => j.Salario),
            SalarioPromedio = Math.Round(jugadores.Average(j => j.Salario), 2),
            SalarioMaximo = jugadores.Max(j => j.Salario),
            SalarioMinimo = jugadores.Min(j => j.Salario),
            EdadPromedio = Math.Round(jugadores.Average(j => j.Edad), 1)
        });
    }

    [HttpPost]
    public async Task<ActionResult<Jugador>> Crear([FromBody] Jugador nuevoJugador)
    {
        if (string.IsNullOrWhiteSpace(nuevoJugador.Nick) || nuevoJugador.Salario <= 0)
            return BadRequest("El nick es obligatorio y el salario debe ser mayor que 0.");

        await _repository.AddAsync(nuevoJugador);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = nuevoJugador.Id }, nuevoJugador);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> Actualizar(int id, [FromBody] Jugador datos)
    {
        if (string.IsNullOrWhiteSpace(datos.Nick) || datos.Salario <= 0)
            return BadRequest("El nick es obligatorio y el salario debe ser mayor que 0.");

        datos.Id = id;
        bool actualizado = await _repository.UpdateAsync(datos);

        if (!actualizado)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Eliminar(int id)
    {
        bool eliminado = await _repository.DeleteAsync(id);

        if (!eliminado)
            return NotFound();

        return NoContent();
    }
}