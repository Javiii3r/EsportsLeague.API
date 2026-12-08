using Microsoft.AspNetCore.Mvc;
using Models;
using Repositories;

namespace EsportsLeague.API.Controllers;

[ApiController]
[Route("api/partidas")]
public class PartidaController : ControllerBase
{
    private readonly IPartidaRepository _repository;

    public PartidaController(IPartidaRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Partida>>> ObtenerTodos(
        [FromQuery] bool? presencial,
        [FromQuery] bool? finalizada,
        [FromQuery] int? numeroRondasMin,
        [FromQuery] string? ordenarPor,
        [FromQuery] string? orden = "asc")
    {
        var partidas = await _repository.GetAllAsync();
        IEnumerable<Partida> query = partidas;

        if (presencial.HasValue)
            query = query.Where(p => p.Presencial == presencial.Value);

        if (finalizada.HasValue)
            query = query.Where(p => p.Finalizada == finalizada.Value);

        if (numeroRondasMin.HasValue)
            query = query.Where(p => p.NumeroRondas >= numeroRondasMin.Value);

        bool desc = string.Equals(orden, "desc", StringComparison.OrdinalIgnoreCase);
        query = ordenarPor?.ToLowerInvariant() switch
        {
            "nombre" => desc ? query.OrderByDescending(p => p.Nombre) : query.OrderBy(p => p.Nombre),
            "fechainicio" => desc ? query.OrderByDescending(p => p.FechaInicio) : query.OrderBy(p => p.FechaInicio),
            "numerorondas" => desc ? query.OrderByDescending(p => p.NumeroRondas) : query.OrderBy(p => p.NumeroRondas),
            _ => desc ? query.OrderByDescending(p => p.Id) : query.OrderBy(p => p.Id)
        };

        return Ok(query.ToList());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Partida>> ObtenerPorId(int id)
    {
        var partida = await _repository.GetByIdAsync(id);

        if (partida is null)
            return NotFound();

        return Ok(partida);
    }

    [HttpGet("torneo/{torneoId:int}")]
    public async Task<ActionResult<IEnumerable<Partida>>> ObtenerPorTorneo(int torneoId)
    {
        var partidas = await _repository.GetAllAsync();
        var porTorneo = partidas.Where(p => p.TorneoId == torneoId).ToList();
        return Ok(porTorneo);
    }

    [HttpPost]
    public async Task<ActionResult<Partida>> Crear([FromBody] Partida nuevaPartida)
    {
        if (string.IsNullOrWhiteSpace(nuevaPartida.Nombre)
            || nuevaPartida.EquipoLocalId == nuevaPartida.EquipoVisitanteId
            || nuevaPartida.NumeroJugadores <= 0
            || nuevaPartida.NumeroRondas <= 0)
        {
            return BadRequest("El nombre es obligatorio, los equipos local y visitante deben ser distintos, y el número de jugadores y rondas deben ser mayores que 0.");
        }

        await _repository.AddAsync(nuevaPartida);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = nuevaPartida.Id }, nuevaPartida);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> Actualizar(int id, [FromBody] Partida datos)
    {
        if (string.IsNullOrWhiteSpace(datos.Nombre)
            || datos.EquipoLocalId == datos.EquipoVisitanteId
            || datos.NumeroJugadores <= 0
            || datos.NumeroRondas <= 0)
        {
            return BadRequest("El nombre es obligatorio, los equipos local y visitante deben ser distintos, y el número de jugadores y rondas deben ser mayores que 0.");
        }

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
