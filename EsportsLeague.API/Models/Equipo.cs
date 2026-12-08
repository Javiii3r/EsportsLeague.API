namespace Models;

public class Equipo : EntityBase
{
    public string Nombre { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; } = DateTime.Now;
    public decimal Presupuesto { get; set; }
    public string PosicionClasificacion { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
}