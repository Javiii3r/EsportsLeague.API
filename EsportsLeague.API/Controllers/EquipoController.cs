using Microsoft.AspNetCore.Mvc;
using Models;
using Repositories;

namespace EsportsLeague.API.Controllers;

[ApiController]
[Route("api/equipos")]
public class EquipoController : ControllerBase
{
    private readonly IEquipoRepository _repository;

    public EquipoController(IEquipoRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Equipo>>> ObtenerTodos()
    {
        var equipos = await _repository.GetAllAsync();
        return Ok(equipos);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Equipo>> ObtenerPorId(int id)
    {
        var equipo = await _repository.GetByIdAsync(id);

        if (equipo is null)
            return NotFound();

        return Ok(equipo);
    }

    [HttpGet("activos")]
    public async Task<ActionResult<IEnumerable<Equipo>>> ObtenerActivos()
    {
        var equipos = await _repository.GetAllAsync();
        var activos = equipos.Where(e => e.Activo).ToList();
        return Ok(activos);
    }

    [HttpPost]
    public async Task<ActionResult<Equipo>> Crear([FromBody] Equipo nuevoEquipo)
    {
        if (string.IsNullOrWhiteSpace(nuevoEquipo.Nombre) || nuevoEquipo.Presupuesto <= 0)
            return BadRequest("El nombre es obligatorio y el presupuesto debe ser mayor que 0.");

        await _repository.AddAsync(nuevoEquipo);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = nuevoEquipo.Id }, nuevoEquipo);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> Actualizar(int id, [FromBody] Equipo datos)
    {
        if (string.IsNullOrWhiteSpace(datos.Nombre) || datos.Presupuesto <= 0)
            return BadRequest("El nombre es obligatorio y el presupuesto debe ser mayor que 0.");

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