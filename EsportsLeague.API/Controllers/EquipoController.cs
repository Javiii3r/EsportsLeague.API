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
    public async Task<ActionResult<IEnumerable<Equipo>>> ObtenerTodos(
        [FromQuery] bool? activo,
        [FromQuery] decimal? presupuestoMin,
        [FromQuery] string? nombre,
        [FromQuery] string? ordenarPor,
        [FromQuery] string? orden = "asc")
    {
        var equipos = await _repository.GetAllAsync();
        IEnumerable<Equipo> query = equipos;

        if (activo.HasValue)
            query = query.Where(e => e.Activo == activo.Value);

        if (presupuestoMin.HasValue)
            query = query.Where(e => e.Presupuesto >= presupuestoMin.Value);

        if (!string.IsNullOrWhiteSpace(nombre))
            query = query.Where(e => e.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase));

        bool desc = string.Equals(orden, "desc", StringComparison.OrdinalIgnoreCase);
        query = ordenarPor?.ToLowerInvariant() switch
        {
            "nombre" => desc ? query.OrderByDescending(e => e.Nombre) : query.OrderBy(e => e.Nombre),
            "presupuesto" => desc ? query.OrderByDescending(e => e.Presupuesto) : query.OrderBy(e => e.Presupuesto),
            "fechacreacion" => desc ? query.OrderByDescending(e => e.FechaCreacion) : query.OrderBy(e => e.FechaCreacion),
            _ => desc ? query.OrderByDescending(e => e.Id) : query.OrderBy(e => e.Id)
        };

        return Ok(query.ToList());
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

    [HttpGet("estadisticas")]
    public async Task<ActionResult<object>> ObtenerEstadisticas()
    {
        var equipos = await _repository.GetAllAsync();

        if (equipos.Count == 0)
        {
            return Ok(new
            {
                TotalEquipos = 0,
                EquiposActivos = 0,
                EquiposInactivos = 0,
                PresupuestoTotal = 0m,
                PresupuestoPromedio = 0m,
                PresupuestoMaximo = 0m,
                PresupuestoMinimo = 0m
            });
        }

        return Ok(new
        {
            TotalEquipos = equipos.Count,
            EquiposActivos = equipos.Count(e => e.Activo),
            EquiposInactivos = equipos.Count(e => !e.Activo),
            PresupuestoTotal = equipos.Sum(e => e.Presupuesto),
            PresupuestoPromedio = Math.Round(equipos.Average(e => e.Presupuesto), 2),
            PresupuestoMaximo = equipos.Max(e => e.Presupuesto),
            PresupuestoMinimo = equipos.Min(e => e.Presupuesto)
        });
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