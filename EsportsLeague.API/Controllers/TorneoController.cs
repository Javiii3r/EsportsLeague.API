using Microsoft.AspNetCore.Mvc;
using Models;
using Repositories;

namespace EsportsLeague.API.Controllers;

[ApiController]
[Route("api/torneos")]
public class TorneoController : ControllerBase
{
    private readonly ITorneoRepository _repository;

    public TorneoController(ITorneoRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Torneo>>> ObtenerTodos()
    {
        var torneos = await _repository.GetAllAsync();
        return Ok(torneos);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Torneo>> ObtenerPorId(int id)
    {
        var torneo = await _repository.GetByIdAsync(id);

        if (torneo is null)
            return NotFound();

        return Ok(torneo);
    }

    [HttpGet("videojuego/{videojuegoId:int}")]
    public async Task<ActionResult<IEnumerable<Torneo>>> ObtenerPorVideojuego(int videojuegoId)
    {
        var torneos = await _repository.GetAllAsync();
        var porVideojuego = torneos.Where(t => t.VideojuegoId == videojuegoId).ToList();
        return Ok(porVideojuego);
    }

    [HttpPost]
    public async Task<ActionResult<Torneo>> Crear([FromBody] Torneo nuevoTorneo)
    {
        if (string.IsNullOrWhiteSpace(nuevoTorneo.Nombre) || nuevoTorneo.Premio < 0 || nuevoTorneo.FechaFin < nuevoTorneo.FechaInicio)
            return BadRequest("El nombre es obligatorio, el premio no puede ser negativo y la fecha de fin debe ser posterior o igual a la de inicio.");

        await _repository.AddAsync(nuevoTorneo);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = nuevoTorneo.Id }, nuevoTorneo);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> Actualizar(int id, [FromBody] Torneo datos)
    {
        if (string.IsNullOrWhiteSpace(datos.Nombre) || datos.Premio < 0 || datos.FechaFin < datos.FechaInicio)
            return BadRequest("El nombre es obligatorio, el premio no puede ser negativo y la fecha de fin debe ser posterior o igual a la de inicio.");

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
