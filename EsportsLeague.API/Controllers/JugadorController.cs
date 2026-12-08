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
    public async Task<ActionResult<IEnumerable<Jugador>>> ObtenerTodos()
    {
        var jugadores = await _repository.GetAllAsync();
        return Ok(jugadores);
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