namespace Models;

public class Partida : EntityBase
{
    public string Nombre { get; set; } = string.Empty;
    public bool Presencial { get; set; }
    public DateTime FechaInicio { get; set; } = DateTime.Now;
    public DateTime FechaFin { get; set; } = DateTime.Now;
    public int NumeroJugadores { get; set; }
    public int NumeroRondas { get; set; }
    public int PuntosLocal { get; set; }
    public int PuntosVisitante { get; set; }
    public bool Finalizada { get; set; } = false;
    public int TorneoId { get; set; }
    public int EquipoLocalId { get; set; }
    public int EquipoVisitanteId { get; set; }
}