namespace Models;

public class Videojuego : EntityBase
{
    public string Nombre { get; set; } = string.Empty;
    public string Tematica { get; set; } = string.Empty;
    public int AnoLanzamiento { get; set; }
    public bool EsMultijugador { get; set; }
    public bool EsCompetitivo { get; set; } = true;
}