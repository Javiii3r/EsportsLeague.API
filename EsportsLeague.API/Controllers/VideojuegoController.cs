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
    public async Task<ActionResult<IEnumerable<Videojuego>>> ObtenerTodos()
    {
        var videojuegos = await _repository.GetAllAsync();
        return Ok(videojuegos);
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
