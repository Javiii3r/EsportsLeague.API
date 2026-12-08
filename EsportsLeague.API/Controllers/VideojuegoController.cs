using Microsoft.AspNetCore.Mvc;
using Models;
using Repositories;

namespace EsportsLeague.API.Controllers;

[ApiController]
[Route("api/videojuegos")]
public class VideojuegoController : ControllerBase
{
    private readonly IVideojuegoRepository _repository;

    public VideojuegoController(IVideojuegoRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Videojuego>>> ObtenerTodos(
        [FromQuery] string? tematica,
        [FromQuery] bool? esCompetitivo,
        [FromQuery] int? anoMin,
        [FromQuery] string? ordenarPor,
        [FromQuery] string? orden = "asc")
    {
        var videojuegos = await _repository.GetAllAsync();
        IEnumerable<Videojuego> query = videojuegos;

        if (!string.IsNullOrWhiteSpace(tematica))
            query = query.Where(v => v.Tematica.Contains(tematica, StringComparison.OrdinalIgnoreCase));

        if (esCompetitivo.HasValue)
            query = query.Where(v => v.EsCompetitivo == esCompetitivo.Value);

        if (anoMin.HasValue)
            query = query.Where(v => v.AnoLanzamiento >= anoMin.Value);

        bool desc = string.Equals(orden, "desc", StringComparison.OrdinalIgnoreCase);
        query = ordenarPor?.ToLowerInvariant() switch
        {
            "nombre" => desc ? query.OrderByDescending(v => v.Nombre) : query.OrderBy(v => v.Nombre),
            "anolanzamiento" => desc ? query.OrderByDescending(v => v.AnoLanzamiento) : query.OrderBy(v => v.AnoLanzamiento),
            "tematica" => desc ? query.OrderByDescending(v => v.Tematica) : query.OrderBy(v => v.Tematica),
            _ => desc ? query.OrderByDescending(v => v.Id) : query.OrderBy(v => v.Id)
        };

        return Ok(query.ToList());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Videojuego>> ObtenerPorId(int id)
    {
        var videojuego = await _repository.GetByIdAsync(id);

        if (videojuego is null)
            return NotFound();

        return Ok(videojuego);
    }

    [HttpGet("competitivos")]
    public async Task<ActionResult<IEnumerable<Videojuego>>> ObtenerCompetitivos()
    {
        var videojuegos = await _repository.GetAllAsync();
        var competitivos = videojuegos.Where(v => v.EsCompetitivo).ToList();
        return Ok(competitivos);
    }

    [HttpPost]
    public async Task<ActionResult<Videojuego>> Crear([FromBody] Videojuego nuevoVideojuego)
    {
        if (string.IsNullOrWhiteSpace(nuevoVideojuego.Nombre) || nuevoVideojuego.AnoLanzamiento <= 1970)
            return BadRequest("El nombre es obligatorio y el año de lanzamiento debe ser mayor que 1970.");

        await _repository.AddAsync(nuevoVideojuego);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = nuevoVideojuego.Id }, nuevoVideojuego);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> Actualizar(int id, [FromBody] Videojuego datos)
    {
        if (string.IsNullOrWhiteSpace(datos.Nombre) || datos.AnoLanzamiento <= 1970)
            return BadRequest("El nombre es obligatorio y el año de lanzamiento debe ser mayor que 1970.");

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
