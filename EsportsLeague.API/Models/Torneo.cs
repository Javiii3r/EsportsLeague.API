namespace Models;

public class Torneo : EntityBase
{
    public string Nombre { get; set; } = string.Empty;
    public string Localizacion { get; set; } = string.Empty;
    public DateTime FechaInicio { get; set; } = DateTime.Now;
    public DateTime FechaFin { get; set; } = DateTime.Now;
    public decimal Premio { get; set; }
    public bool EsPresencial { get; set; } = true;
    public int VideojuegoId { get; set; }
}